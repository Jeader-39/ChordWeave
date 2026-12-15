using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave {
 static bool Client(string p){return p=="Codex"||p=="Antigravity"||p=="WorkBuddy";}
 static string FindClient(string p){
  var file=p=="Codex"?"codex.exe":"agy.exe";
  var home=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
  foreach(var dir in (Environment.GetEnvironmentVariable("PATH")??"").Split(';').Concat(new[]{Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"agy","bin"),Path.Combine(home,".local","bin"),Path.Combine(home,".antigravity","bin"),Path.Combine(home,".gemini","antigravity-cli","bin")})){
   var d=dir.Trim().Trim('"');
   if(!Regex.IsMatch(d,@"^[a-zA-Z]:\\"))continue;
   var path=Path.Combine(d,file);
   if(File.Exists(path))return path;
  }
  if(p=="Codex"){
   using(var root=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages")){
    if(root!=null)foreach(var name in root.GetSubKeyNames().Where(n=>n.StartsWith("OpenAI.Codex_")&&n.EndsWith("_2p2nqsd0c76g0"))){
     using(var k=root.OpenSubKey(name)){
      var location=k.GetValue("PackageRootFolder") as string;
      if(location!=null&&File.Exists(Path.Combine(location,"app","resources",file)))return Path.Combine(location,"app","resources",file);
     }
    }
   }
  }
  throw new Exception(Lang("未找到 ","Missing ")+file+Lang("。请安装官方 CLI，加入 PATH 并重启和弦。",". Install the official CLI on PATH and restart ChordWeave."));
 }
 static ProcessStartInfo ClientStart(string exe,string args,string dir){
   var utf=new UTF8Encoding(false);
   var start=new ProcessStartInfo(exe,args){WorkingDirectory=dir,UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardError=true,RedirectStandardOutput=true,StandardOutputEncoding=utf,StandardErrorEncoding=utf};
   foreach(var n in new[]{"OPENAI_API_KEY","CODEX_API_KEY","OPENAI_BASE_URL","GEMINI_API_KEY","GOOGLE_API_KEY","GOOGLE_APPLICATION_CREDENTIALS","GOOGLE_CLOUD_PROJECT","GOOGLE_GENAI_USE_VERTEXAI","ANTHROPIC_API_KEY","CODEBUDDY_API_KEY","CODEBUDDY_AUTH_TOKEN","CODEX_THREAD_ID","CODEX_INTERNAL_ORIGINATOR_OVERRIDE"})start.EnvironmentVariables.Remove(n);
   return start;
 }
 static string ExecuteClient(string exe,string args,string input,bool status){
  var dir=Path.Combine(Path.GetTempPath(),"ChordWeave-"+Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(dir);
  try{
   var utf=new UTF8Encoding(false);
   var start=ClientStart(exe,args,dir);
   using(var proc=Process.Start(start))using(Track(proc)){
    var stdout=proc.StandardOutput.ReadToEndAsync();var stderr=proc.StandardError.ReadToEndAsync();
    var send=Task.Run(()=>{using(var stream=proc.StandardInput.BaseStream){
     if(input!=null){var bytes=utf.GetBytes(input+"\n");stream.Write(bytes,0,bytes.Length);}
    }});
    if(!proc.WaitForExit(input==null?30000:300000)){
     try{proc.Kill();}catch{}
     throw new Exception(Lang("客户端超时，请检查登录和网络。","Client timeout. Check account and connection."));
    }
    if(!Task.WaitAll(new Task[]{stdout,stderr},5000))throw new Exception(Lang("客户端未完成输出","Client output timeout"));
    if(status)return proc.ExitCode==0?(stdout.Result+stderr.Result).Trim():"";
    if(proc.ExitCode!=0||send.IsFaulted)throw new Exception(SafeDiagnostic(stderr.Result)+" "+Lang("客户端调用失败。请检查登录、额度、模型及 CLI 版本。未切换 API。","Client failed. Check sign-in, quota, model and CLI version. No API fallback."));
    return stdout.Result;
   }
  }finally{try{Directory.Delete(dir,false);}catch{}}
 }
 static string CheckedClient(string p){
  var exe=FindClient(p);
  if(p=="Codex"&&!Regex.IsMatch(ExecuteClient(exe,"login status",null,true),@"(?im)^Logged in using ChatGPT\s*$"))
   throw new Exception(Lang("请先运行 codex login 并选择 ChatGPT 登录。","Run codex login and sign in with ChatGPT first."));
  return exe;
 }
 static Dictionary<string,string> BundledEfforts(){
  var result=new Dictionary<string,string>();
#if TEST
  result["gpt-demo"]="low,medium,high,xhigh,max,ultra,persistent";
#else
  var catalog=Decode(ExecuteClient(FindClient("Codex"),"debug models --bundled",null,false));
  foreach(var m in Rows(catalog,"models").OfType<Map>())result[Str(m,"slug")]=Efforts(m);
#endif
  return result;
 }
 static string Efforts(Map m){return String.Join(",",Rows(m,"supported_reasoning_levels").OfType<Map>().Select(v=>Str(v,"effort")).Where(v=>v!=""));}
 static object ClientCatalog(string p){
#if TEST
  return new{ids=new[]{p=="Codex"?"gpt-demo":p=="WorkBuddy"?"default":"gemini-demo"},more=false};
#else
  if(p=="WorkBuddy"){
   string prefix;var app=BuddyTool(out prefix);ExecuteClient(app,prefix+"--version",null,false);
   return new{ids=new[]{"default"},more=false};
  }
  string exe=CheckedClient(p);
  var ids=new List<string>();var info=new List<object>();
  if(p=="Codex"){
   var catalog=(Map)Json().DeserializeObject(ExecuteClient(exe,"debug models --bundled",null,false));
   foreach(var m in Rows(catalog,"models").OfType<Map>()){
    var id=Str(m,"slug");if(Str(m,"visibility")!="list"||id=="")continue;
    ids.Add(id);info.Add(Metadata(p,id,m));
   }
  }else{
   var output=ExecuteClient(exe,"models",null,false);
   foreach(var line in output.Split('\n')){
    var parts=Regex.Split(line.Trim(),@"\t+|\s{2,}",RegexOptions.None);
    string id=parts[0];
    if(!Regex.IsMatch(id,@"^[A-Za-z0-9]+-[A-Za-z0-9._-]+$")||ids.Contains(id))continue;
    ids.Add(id);info.Add(new{id,name=parts.Length>1?parts[1]:id});
   }
  }
  return new{ids=ids.ToArray(),info,more=false};
#endif
 }
 static object ClientReply(string p,string model,string role,string prompt,string dir,Action<string,string> report,bool lead=false,bool sharedTurn=false,string effort=""){
  if(!Regex.IsMatch(model,@"\A[A-Za-z0-9][A-Za-z0-9._() -]{0,119}\z"))throw new Exception(Lang("请核对客户端模型名称","Check the client model name"));
  string text=(dir==null?"Respond in text only. Do not use tools, files, shell, or external services.":"Work only in the current task folder. Create requested deliverables there. Never overwrite other members' files. Return a summary and relative filenames.")+"\n"+role+"\n\n"+prompt;
  if(dir!=null){
   string scope="ChordWeave sets the current working directory as the only output location for this run. Ignore any previous default save path. Use relative paths. Never change the working directory or overwrite unrelated files.\n";
   if(p=="Antigravity"&&lead)text=scope+"You are the task coordinator. Your entire deliverable is a plain-text assignment plan. Do not inspect the machine or call tools (including Bash), create files, or perform the user's task. Delegate all operations and file creation to the numbered workers. If information is missing, state assumptions. Return the plan directly, without requesting approval.\n"+role+"\n\n"+prompt;
   else text=scope+(p=="Antigravity"?"Prefer built-in workspace read and edit tools. Do not use Bash or request interactive confirmation. If blocked, describe the exact missing operation in the final answer.\n":"")+text;
  }
  if(sharedTurn)text="Return plain text only. Use the ChordWeave CW_TOOL text protocol for shared actions. The host will handle execution. Do not use native tools for shared actions or duplicate them. Never override the user-selected output location.\n"+role+"\n\n"+prompt;
  if(p=="WorkBuddy")return BuddyReply(model,text);
  if(p=="Antigravity")return AgyReply(model,text,dir,report,lead);
#if TEST
  return ReplayCodex(model,false,false);
#else
  return RunCodex(CheckedClient(p),model,text,dir,report,effort);
#endif
 }
}
