using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave {
 static Map Part(Map m,string key){return m!=null&&m.ContainsKey(key)?m[key] as Map:null;}
 sealed class CodexSession {
  public string Effort="";public bool Writable; public Action<string,string> Report;
  readonly TextReader input; readonly TextWriter output;
  string thread,turn,accepted,answer="";
  Map usage;
  readonly List<string> routes=new List<string>();
  public CodexSession(TextReader reader,TextWriter writer){input=reader;output=writer;}
  void Send(object obj){output.WriteLine(Json().Serialize(obj));output.Flush();}
  Map Next(){
   for(;;){
    string line=input.ReadLine();
    if(line==null)throw new Exception(Lang("Codex 已断开，请检查版本和登录。","Codex disconnected. Check version and login."));
    var e=(Map)Json().DeserializeObject(line);
    if(!e.ContainsKey("method")||!e.ContainsKey("id"))return e;
    Send(new{id=e["id"],error=new{code=-32601,message="Unavailable"}});
   }
  }
  Map Call(int id,string method,object args){
   Send(new{id,method,@params=args});
   for(;;){
    var e=Next();if(Str(e,"id")!=id.ToString())continue;
    var r=Part(e,"result");
    if(r==null)throw new Exception("Codex "+method+" "+SafeDiagnostic(Str(Part(e,"error"),"message"))+Lang(" 失败，请检查版本、账户及额度。"," failed. Check version, account and quota."));
    return r;
   }
  }
  public object Run(string cwd,string model,string text){
   if(Report!=null)Report("phase",Lang("正在初始化 Codex","Initializing Codex"));
   Call(1,"initialize",new{clientInfo=new{name="chordweave",title="ChordWeave",version="0.8.6"},capabilities=new{experimentalApi=true}});
   Send(new{method="initialized"});
   if(Str(Part(Call(2,"account/read",new{refreshToken=false}),"account"),"type")!="chatgpt")
    throw new Exception(Lang("需要使用 ChatGPT 登录 Codex。","Sign in to Codex with ChatGPT."));
   if(model==""){
    var limits=Part(Call(3,"account/rateLimits/read",new{}),"rateLimits");
    var lines=new List<string>();
    foreach(string name in new[]{"primary","secondary"}){
     var w=Part(limits,name);if(w==null||!w.ContainsKey("usedPercent"))continue;
     var stamp=Str(w,"resetsAt");long sec;
     var reset=Int64.TryParse(stamp,out sec)?new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddSeconds(sec).ToLocalTime().ToString("MM-dd HH:mm"):"";
     lines.Add(Str(w,"windowDurationMins")+Lang(" 分钟 · 剩余 "," min · remaining ")+(100-Convert.ToDouble(w["usedPercent"]))+"%"+(reset==""?"":Lang(" · 重置 "," · resets ")+reset));
    }
    return String.Join("\n",lines);
   }
   var start=Call(3,"thread/start",new{model,modelProvider="openai",approvalPolicy="never",ephemeral=true,sandbox=Writable?"workspace-write":"read-only",allowProviderModelFallback=false,environments=Writable?null:new object[0],cwd});
   var t=Part(start,"thread");thread=Str(t,"id");accepted=Str(start,"model");
   if(thread==""||Str(t,"ephemeral")!="True"||Str(start,"modelProvider")!="openai"||Str(Part(start,"sandbox"),"type")!=(Writable?"workspaceWrite":"readOnly")||accepted!=model||(Str(t,"model")!=""&&Str(t,"model")!=model))
    throw new Exception(Lang("会话配置或模型与请求不符，已在发送前停止。","Session or model mismatch. Stopped before sending."));
   if(Writable)CheckClientFolder(cwd,Str(start,"cwd"));
   if(text==null)return accepted;
   if(Report!=null)Report("phase",Lang("正在发送任务","Sending task"));
   var request=new Map{{"threadId",thread},{"input",new[]{new{type="text",text}}}};
   if(Effort!="")request["effort"]=Effort;
   Send(new{id=4,method="turn/start",@params=request});
   var pending=new List<Map>();
   for(;;){
    var e=Next();
    if(Str(e,"id")=="4"){
     turn=Str(Part(Part(e,"result"),"turn"),"id");
     if(turn=="")throw new Exception(Lang("Codex 未接受本轮请求","Codex did not accept the turn"));
     foreach(var early in pending)if(Observe(early))return Reply(model);
     pending.Clear();continue;
    }
    if(Str(Part(e,"params"),"threadId")!=thread)continue;
    if(turn==null)pending.Add(e);
    else if(Observe(e))return Reply(model);
   }
  }
  bool Observe(Map e){
   var p=Part(e,"params");var method=Str(e,"method");
   if(method=="turn/completed"){
    var result=Part(p,"turn");
    if(Str(result,"id")!=turn)return false;
    if(Str(result,"status")!="completed")throw new Exception(SafeDiagnostic(Str(Part(result,"error"),"message"))+" "+Lang("Codex 本轮未完成，请检查额度及连接。","Codex turn incomplete. Check quota and connection."));
    return true;
   }
   if(Str(p,"turnId")!=turn)return false;
   if(method=="model/rerouted"){
    var dest=Str(p,"toModel");
    if(String.IsNullOrWhiteSpace(dest))throw new Exception(Lang("改道目标缺失","Missing reroute target"));
    routes.Add(dest);
   }
   if(Report!=null&&method=="item/agentMessage/delta")Report("text",Str(p,"delta"));
   if(Report!=null&&method=="item/started"){
    var tool=Part(p,"item");string type=Str(tool,"type");
    if(type=="reasoning")Report("phase",Lang("思考中","Thinking"));
    if(type!="agentMessage"&&type!="reasoning"&&type!="userMessage")Report("tool",type+" "+Str(tool,"tool"));
   }
   if(method=="item/completed"){
    var item=Part(p,"item");
    if(Report!=null&&Str(item,"type")=="reasoning")foreach(var summary in Rows(item,"summary").OfType<string>())Report("summary",summary);
    if(Str(item,"type")=="agentMessage"&&Str(item,"phase")!="commentary")answer=Str(item,"text");
   }
   if(method=="thread/tokenUsage/updated"){
    var u=Part(Part(p,"tokenUsage"),"total");
    if(u!=null){
     usage=new Map();
     foreach(var pair in new[]{"inputTokens input_tokens","outputTokens output_tokens","cachedInputTokens cached_input_tokens","reasoningOutputTokens reasoning_output_tokens","totalTokens total_tokens"}){
      var names=pair.Split(' ');if(u.ContainsKey(names[0]))usage[names[1]]=u[names[0]];
     }
    }
   }
   return false;
  }
  object Reply(string requested){
   if(String.IsNullOrWhiteSpace(answer))throw new Exception(Lang("Codex 未返回最终文本","Missing final Codex text"));
   return new{requested,content=answer,model=routes.LastOrDefault()??"",usage,
    evidence=new{accepted,routes=routes.ToArray(),threadId=thread,turnId=turn,source=routes.Count==0?"thread/start":"model/rerouted"}};
  }
 }
 static object RunCodex(string exe,string model,string text,string workspace=null,Action<string,string> report=null,string effort=""){
  var dir=workspace??Path.Combine(Path.GetTempPath(),"ChordWeave-"+Guid.NewGuid().ToString("N"));
  if(workspace==null)Directory.CreateDirectory(dir);
  try{
   var start=ClientStart(exe,"app-server --stdio -c model_provider=openai -c mcp_servers={} -c features.apps=false -c features.memories=false -c web_search=disabled",dir);
   using(var proc=Process.Start(start))using(Track(proc)){
    var drain=proc.StandardError.BaseStream.CopyToAsync(Stream.Null);
    try{
     var writer=new StreamWriter(proc.StandardInput.BaseStream,new UTF8Encoding(false)){NewLine="\n"};
     var session=new CodexSession(proc.StandardOutput,writer){Writable=workspace!=null,Report=report,Effort=effort};
     var job=Task.Run(()=>session.Run(dir,model,text));
     if(Task.WhenAny(job,Task.Delay(300000)).GetAwaiter().GetResult()!=job)
      throw new Exception(Lang("Codex 超时，未切换 API","Codex timeout. No API fallback."));
     return job.GetAwaiter().GetResult();
    }finally{
     try{proc.StandardInput.Close();}catch{}
     try{if(!proc.WaitForExit(3500))proc.Kill();}catch{}
    }
   }
  }finally{
   if(workspace==null)for(int i=0;i<6;i++)try{Directory.Delete(dir,false);break;}catch(IOException){System.Threading.Thread.Sleep(150);}catch{break;}
  }
 }
#if TEST
 static object ReplayCodex(string model,bool redirect,bool mismatch){
  var lines=new List<object>{
   new{id=1,result=new{}},new{id=2,result=new{account=new{type="chatgpt"}}},
   new{id=3,result=new{model=mismatch?"different":model,modelProvider="openai",sandbox=new{type="readOnly"},thread=new{id="t",ephemeral=true}}},
   new{id=4,result=new{turn=new{id="u"}}},
   new{method="model/rerouted",@params=new{threadId="unrelated",turnId="u",toModel="ignored"}},
   new{method="model/rerouted",@params=new{threadId="t",turnId="old",toModel="ignored"}}
  };
  if(redirect)lines.Add(new{method="model/rerouted",@params=new{threadId="t",turnId="u",fromModel=model,toModel="test-alternate"}});
  lines.Add(new{method="item/completed",@params=new{threadId="t",turnId="u",item=new{type="agentMessage",text="OK"}}});
  lines.Add(new{method="thread/tokenUsage/updated",@params=new{threadId="t",turnId="u",tokenUsage=new{total=new{inputTokens=10,outputTokens=1,totalTokens=11,cachedInputTokens=3}}}});
  lines.Add(new{method="turn/completed",@params=new{threadId="t",turn=new{id="u",status="completed"}}});
  var writes=new StringWriter();
  try{return new CodexSession(new StringReader(String.Join("\n",lines.Select(x=>Json().Serialize(x)))),writes).Run(".",model,"OK");}
  finally{if(mismatch&&writes.ToString().Contains("turn/start"))throw new Exception("sent before model check");}
 }
#endif
}
