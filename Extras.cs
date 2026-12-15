using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave {
 static string TaskDir(string id){
  Guid guid;if(!Guid.TryParseExact(id,"D",out guid))throw new Exception("Invalid task");
  string root=Path.Combine(Path.GetDirectoryName(db),"tasks");
  CheckDir(root);string dir=Path.Combine(root,guid.ToString());CheckDir(dir);return dir;
 }
 static void CheckDir(string path){
  if(Directory.Exists(path)&&(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException("Unsafe task directory");
 }
 static string Prepare(Map q){
  if(Str(q,"probe")=="True"||Str(q,"provider")=="WorkBuddy"||!Client(Str(q,"provider")))return null;
  return RunFor(q).Dir;
 }
 static object FilesFor(string dir){
  var result=new List<object>();if(!Directory.Exists(dir))return result;
  var queue=new Queue<string>();queue.Enqueue(dir);int count=0;
  while(queue.Count>0&&count++<120){
   var sub=queue.Dequeue();CheckDir(sub);
   foreach(var f in new DirectoryInfo(sub).EnumerateFileSystemInfos().Take(300)){
    if((f.Attributes&(FileAttributes.Hidden|FileAttributes.ReparsePoint))!=0||f.Name.StartsWith("."))continue;
    if(f is DirectoryInfo){if(f.Name!="node_modules"&&queue.Count<120)queue.Enqueue(f.FullName);continue;}
    var fi=(FileInfo)f;
    var name=fi.FullName.Substring(dir.Length+1);
    var image=Regex.IsMatch(name,@"(?i)\.(png|jpe?g|webp|gif)$")&&fi.Length<4000000;
    result.Add(new{name,size=fi.Length,image});
    if(result.Count>=150)return result;
   }
  }
  return result;
 }
 static string ImageData(string dir,string name){
  if(Path.IsPathRooted(name)||name.Contains(":")||name.Split('\\','/').Any(s=>s==""||s.TrimEnd(' ','.')=="")||!Regex.IsMatch(name,@"(?i)\.(png|jpe?g|webp|gif)$"))throw new IOException();
  foreach(var s in name.Split('\\','/')){
   dir=Path.Combine(dir,s);
   if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)throw new IOException();
  }
  using(var stream=File.OpenRead(dir)){
   if(stream.Length>=4000000)throw new IOException();
   return "data:image/"+Path.GetExtension(dir).Substring(1).ToLowerInvariant().Replace("jpg","jpeg")+";base64,"+Convert.ToBase64String(new BinaryReader(stream).ReadBytes((int)stream.Length));
  }
 }
 static void SaveAnswer(Map q,string content){
  if(Str(q,"review")!="True"||Str(q,"probe")=="True")return;
  var run=RunFor(q);var dir=run.Dir;
  var path=Path.Combine(dir,"Review-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,8)+".md");
  using(var fs=new FileStream(path,FileMode.CreateNew,FileAccess.Write))
  using(var sw=new StreamWriter(fs,new UTF8Encoding(true)))sw.Write(content);
  run.Mark(path);
 }
 void Progress(int id,string kind,string text){
  if(IsDisposed||!IsHandleCreated)return;
  try{BeginInvoke((Action)(()=>{if(!IsDisposed&&!view.IsDisposed)view.CoreWebView2.PostWebMessageAsJson(Json().Serialize(new{id,progress=new{kind,text}}));}));}catch(InvalidOperationException){}
 }
 static void CheckClientFolder(string expected,string actual){
  if(String.IsNullOrWhiteSpace(actual)||!Path.IsPathRooted(actual)||
   !String.Equals(Path.GetFullPath(expected).TrimEnd('\\','/'),Path.GetFullPath(actual).TrimEnd('\\','/'),StringComparison.OrdinalIgnoreCase))
    throw new IOException(Lang("客户端工作目录与和弦产出位置不一致，任务未发送。","Client folder differs from ChordWeave output. Task not sent.")+"\n"+expected+"  ≠  "+actual);
 }
 static string AgyProblem(string status,string detail,string tool){
  var reason=(status+" "+detail).ToLowerInvariant();
  if(Regex.IsMatch(reason,"confirmation|permission denied|denied tool|approval|soft-deny|rejected|not allowed|approval_required"))
   return Lang("Antigravity 工具需要授权或已被拒绝。请优先使用工作区内置文件工具。","Antigravity tool requires approval or was denied. Use workspace file tools.");
  if(Regex.IsMatch(reason,"quota|resource_exhausted|rate limit|429"))return Lang("Antigravity 额度或频率受限。","Antigravity quota or rate limit reached.");
  if(Regex.IsMatch(reason,"authentication required|unauthenticated|not logged|invalid_grant"))return Lang("请在 agy 中重新登录。","Sign in again using agy.");
  if(Regex.IsMatch(reason,"invalid model|unknown model|model selection"))return Lang("请重新获取 agy 模型列表。","Refresh the agy model list.");
  if(Regex.IsMatch(reason,"timeout|deadline exceeded|network|connection reset"))return Lang("Antigravity 网络连接失败或超时。","Antigravity connection failed or timed out.");
  var suffix=Regex.IsMatch(status,@"^[a-zA-Z_0-9-]{1,40}$")?" · "+status:"";
  if(!String.IsNullOrEmpty(tool))return Lang("Antigravity 中断，最后请求的工具可能需要交互授权。","Antigravity interrupted. The last tool may require interactive approval.")+" · "+tool+suffix;
  return Lang("Antigravity 未返回完整结果。请检查 agy 的权限和连接。","Antigravity did not complete. Check permissions and connection.")+suffix;
 }
 static void AgyStream(string exe,string args,string input,string workspace,string model,Action<Map> emit){
  var dir=workspace??Path.Combine(Path.GetTempPath(),"ChordWeave-"+Guid.NewGuid().ToString("N"));
  if(workspace==null)Directory.CreateDirectory(dir);
  try{
   var start=ClientStart(exe,args,dir);
   start.EnvironmentVariables["PWD"]=dir;
   using(var proc=Process.Start(start))using(Track(proc)){
    var errors=Task.Run(()=>{
     string line;var notes=new StringBuilder();
     while((line=proc.StandardError.ReadLine())!=null){
      if(notes.Length<10000)notes.AppendLine(line.Substring(0,Math.Min(600,line.Length)));
     }
     return notes.ToString();
    });
    bool sent=false,finished=false;
    try{
     var read=Task.Run(()=>{
      string line;
      while((line=proc.StandardOutput.ReadLine())!=null){
       if(!line.TrimStart().StartsWith("{"))continue;
       var e=(Map)Json().DeserializeObject(line);
       if(Str(e,"event")=="init"){
        if(sent)throw new IOException(Lang("客户端重复初始化，已停止。","Duplicate client initialization."));
        var init=Part(e,"init");
        CheckClientFolder(dir,Str(init,"cwd"));
        var selected=Attr(init,"model","model_id");
        if(selected!=""&&!String.Equals(model,selected,StringComparison.OrdinalIgnoreCase))throw new IOException(Lang("Antigravity 会话模型不符，任务未发送。","Antigravity model mismatch. Task not sent.")+" "+selected);
        emit(e);
        var data=Encoding.UTF8.GetBytes(input+"\n");sent=true;
        proc.StandardInput.BaseStream.Write(data,0,data.Length);proc.StandardInput.BaseStream.Flush();
        continue;
       }
       emit(e);
       if(Str(e,"event")=="result"){finished=true;break;}
      }
     });
     if(Task.WhenAny(read,Task.Delay(300000)).GetAwaiter().GetResult()!=read)
      throw new TimeoutException(sent?Lang("Antigravity 超时","Antigravity timeout"):Lang("目录确认超时，任务未发送。","Folder check timed out. Task not sent."));
     read.GetAwaiter().GetResult();
     proc.StandardInput.Close();
     if(!proc.WaitForExit(3500))proc.Kill();
     if(!finished){
      string detail=errors.Wait(1200)?errors.Result:"";
      emit(new Map{{"event","interrupted"},{"detail",detail},{"status","exit-"+proc.ExitCode}});
     }
    }finally{try{if(!proc.HasExited)proc.Kill();}catch{}}
   }
  }finally{if(workspace==null)try{Directory.Delete(dir,false);}catch{}}
 }

 static object AgyReply(string model,string text,string dir,Action<string,string> report,bool lead=false){
  string status="",detail="",lastTool="";
  string content="",session="",actual="",conversation="";Map usage=null;bool done=false;
  var seen=new HashSet<string>();
  Action<Map> emit=e=>{
   string kind=Str(e,"event");
   if(kind=="init"){
    report("phase",Lang("会话已初始化","Session initialized"));var init=Part(e,"init");session=Attr(init,"model","model_id");conversation=Str(e,"conversation_id");
   }
   if(kind=="step_update"){
    var s=Part(e,"step_update");var tool=Str(s,"tool_name");
    if(Regex.IsMatch(tool,@"^[a-zA-Z0-9._-]{1,80}$"))lastTool=tool;
    if(tool!=""&&seen.Add(Str(s,"step_index")+"/"+tool))report("tool",tool);
    if(Str(s,"step_type")=="agent_response"&&Str(s,"text_delta")!="")report("text",Str(s,"text_delta"));
    if(Str(s,"step_type")=="reasoning")report("phase",Lang("思考中","Thinking"));var summary=Str(s,"reasoning_summary");if(summary!=""&&Str(s,"state")=="DONE")report("summary",summary);
   }
   if(kind=="interrupted"){detail+=" "+Str(e,"detail");if(status=="")status=Str(e,"status");}
   if(kind=="error"){detail+=" "+Str(e,"message")+" "+Str(e,"error");}
   if(kind=="result"){
    var res=Part(e,"result");status=Str(res,"status");detail+=" "+Str(res,"error")+" "+Str(Part(res,"error"),"message")+" "+Str(res,"message");
    var r=Part(e,"result");done=Str(r,"status")=="SUCCESS";content=Str(r,"response");usage=Part(r,"usage");actual=Attr(r,"model_id","model");
    if(Str(r,"conversation_id")!="")conversation=Str(r,"conversation_id");
   }
  };
#if TEST
  emit(new Map{{"event","init"},{"init",new Map{{"model",model}}}});
  emit(new Map{{"event","step_update"},{"step_update",new Map{{"tool_name","demo-tool"},{"step_index",1}}}});
  emit(new Map{{"event","result"},{"result",new Map{{"status","SUCCESS"},{"response","OK"},{"model","gemini-revision"}}}});
#else
  string args=(dir==null||lead?"--mode plan ":"--mode accept-edits ")+"--sandbox --settings {\\\"allowNonWorkspaceAccess\\\":false} --disable-slash-commands --input-format stream-json --output-format stream-json --model \""+model+"\"";
  AgyStream(CheckedClient("Antigravity"),args,Json().Serialize(new{@event="user",message=new{content=text}}),dir,model,emit);
#endif
  if(!done||String.IsNullOrWhiteSpace(content))return new{failure=AgyProblem(status,detail,lastTool)+(detail.Trim()==""?"":" · "+SafeDiagnostic(detail.Trim())),usage,reason=status};
  return new{requested=model,model=actual,content,usage,evidence=new{provider="Antigravity",accepted=session,conversation,source=actual!=""?"result":session!=""?"init":"requested"}};
 }
 static string BuddyTool(out string prefix){
  prefix="";
  foreach(string d in (Environment.GetEnvironmentVariable("PATH")??"").Split(';').Concat(new[]{Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"npm")})){
   var dir=d.Trim().Trim('"');
   if(!Regex.IsMatch(dir,@"^[A-Za-z]:\\"))continue;
   var exe=Path.Combine(dir,"codebuddy.exe");
   if(File.Exists(exe))return exe;
   string root=Path.Combine(dir,"node_modules","@tencent-ai","codebuddy-code");
   var manifest=Path.Combine(root,"package.json");
   if(!File.Exists(manifest))continue;
   var pkg=(Map)Json().DeserializeObject(File.ReadAllText(manifest));
   if(Str(pkg,"name")!="@tencent-ai/codebuddy-code")continue;
   string bin=Str(Part(pkg,"bin"),"codebuddy");
   if(bin==""&&pkg.ContainsKey("bin")&&pkg["bin"] is string)bin=Str(pkg,"bin");
   var js=Path.GetFullPath(Path.Combine(root,bin));
   if(!js.StartsWith(root+"\\",StringComparison.OrdinalIgnoreCase)||!File.Exists(js))continue;
   if(js.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))return js;
   var node=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"nodejs","node.exe");
   if(File.Exists(node)){prefix="\""+js+"\" ";return node;}
  }
  throw new Exception(Lang("未找到独立的 WorkBuddy Code CLI，请安装官方 codebuddy。","Install the official standalone codebuddy CLI."));
 }
 static object BuddyReply(string model,string text){
#if TEST
  string raw=@"{""type"":""result"",""result"":""OK"",""model"":""test-buddy""}";
#else
  string prefix;var exe=BuddyTool(out prefix);
  var args=prefix+"-p --output-format json --permission-mode plan"+(model=="default"?"":" --model \""+model+"\"");
  var raw=ExecuteClient(exe,args,text,false);
#endif
  var result=(Map)Json().DeserializeObject(raw);
  var answer=Attr(result,"result","response");
  if(answer==""||Str(result,"is_error")=="True")throw new Exception(Lang("WorkBuddy 未返回文本","No WorkBuddy text"));
  return new{requested=model,model=Attr(result,"model","model_id"),content=answer,usage=Part(result,"usage")};
 }
 static object Quota(Map q){
#if TEST
  return "80%";
#else
  var p=Str(q,"provider");
  if(p=="DeepSeek"){
   var data=Fetch(p,Str(q,"key"),"https://api.deepseek.com/user/balance",null);
   return String.Join(" · ",Rows(data,"balance_infos").OfType<Map>().Select(x=>Str(x,"total_balance")+" "+Str(x,"currency")));
  }
  if(p=="Antigravity"){
   var obj=(Map)Json().DeserializeObject(ExecuteClient(CheckedClient(p),"usage --json",null,false));
   return String.Join("\n",Str(obj,"response").Split('\n').Where(x=>x.Contains("%")&&!x.Contains("@")).Take(14));
  }
  if(p=="Codex")return RunCodex(CheckedClient(p),"",null);
  throw new Exception("Unknown provider");
#endif
 }
}
