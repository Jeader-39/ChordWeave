using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Collections.Generic;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave {
 static string AcpNode(){
  foreach(string d in (Environment.GetEnvironmentVariable("PATH")??"").Split(';')){
   var path=Path.Combine(d.Trim().Trim('"'),"node.exe");
   if(System.Text.RegularExpressions.Regex.IsMatch(path,@"^[A-Za-z]:\\")&&File.Exists(path))return path;
  }
  throw new IOException(Lang("Codex ACP 需要 Node.js 24 或更高版本","Install Node.js 24+ for Codex ACP"));
 }
 static ProcessStartInfo AcpStart(string p,string dir){
  if(p=="Antigravity")return ClientStart(CheckedClient(p),"acp --disable-telemetry --sandbox --include-default-customizations=false",dir);
  if(p!="Codex")throw new IOException("ACP provider");
  string adapter=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"codex-acp.mjs");
  using(var hash=System.Security.Cryptography.SHA256.Create()){
   if(!File.Exists(adapter)||BitConverter.ToString(hash.ComputeHash(File.ReadAllBytes(adapter))).Replace("-","")!="FAD029F0229C40D5E471BDC011045FA28DB80AFCD41FF919DBF052A2768CE3CC")
    throw new IOException(Lang("请恢复原版 Codex ACP 适配器","Restore the bundled Codex ACP adapter"));
  }
  var start=ClientStart(AcpNode(),"\""+adapter+"\"",dir);
  start.EnvironmentVariables.Remove("NODE_OPTIONS");
  start.EnvironmentVariables["CODEX_PATH"]=CheckedClient(p);
  return start;
 }
 class AcpWire{
  public TextReader input;
  public TextWriter output;
  public Action<string,string> report;
  readonly Dictionary<string,string> titles=new Dictionary<string,string>();
  int seq;
  string sid="",expected="",level="";
  StringBuilder answer=new StringBuilder();
  public bool cancellable;
  static Map Obj(Map m,string key){return m!=null&&m.ContainsKey(key)?m[key] as Map:null;}
  static Map Config(Map r,string id){return Rows(r,"configOptions").OfType<Map>().FirstOrDefault(o=>Str(o,"id")==id);}
  static string Current(Map r,string id){return Str(Config(r,id),"currentValue");}
  void Send(object frame){output.WriteLine(Encode(frame));}
  Map Call(string method,object args){
   int id=++seq;
   Send(new{jsonrpc="2.0",id,method,@params=args});
   var watch=Stopwatch.StartNew();var idle=Stopwatch.StartNew();
   while(true){
    if((method=="session/prompt"&&cancellable&&haltTools)||(watch.ElapsedMilliseconds>(method=="session/prompt"?1800000:40000)||idle.ElapsedMilliseconds>300000)){if(sid!="")Send(new{jsonrpc="2.0",method="session/cancel",@params=new{sessionId=sid}});throw new IOException("ACP · stopped / timeout");}
    var read=input.ReadLineAsync();
    while(!read.Wait(200)){
     if((method=="session/prompt"&&cancellable&&haltTools)||(watch.ElapsedMilliseconds>(method=="session/prompt"?1800000:40000)||idle.ElapsedMilliseconds>300000)){
      if(sid!="")Send(new{jsonrpc="2.0",method="session/cancel",@params=new{sessionId=sid}});
      throw new IOException("ACP · "+method+Lang(" 已停止或超时"," stopped or timed out"));
     }
    }
    if(read.Result==null||read.Result.Length>4000000)throw new IOException("ACP · "+method+Lang(" 连接中断，请检查客户端及登录状态"," disconnected. Check client and sign-in"));
    var x=Decode(read.Result);
    if(Str(x,"jsonrpc")!="2.0")throw new IOException("ACP JSON-RPC");
    string op=Str(x,"method");
    if(op!=""){
     if(x.ContainsKey("id")){
      if(op=="session/request_permission"){
       Permission(x,method);
      }else Send(new{jsonrpc="2.0",id=x["id"],error=new{code=-32601,message="Unsupported"}});
     }else if(op=="session/update"&&sid!=""&&Str(Obj(x,"params"),"sessionId")==sid){
      idle.Restart();var u=Obj(Obj(x,"params"),"update");
      string kind=Str(u,"sessionUpdate");
      if(kind=="agent_message_chunk"&&method=="session/prompt"&&Str(Obj(u,"content"),"type")=="text"){
       answer.Append(Str(Obj(u,"content"),"text"));report("text",Str(Obj(u,"content"),"text"));
       if(answer.Length>2000000)throw new IOException("ACP response limit");
      }
      if(kind=="tool_call"||kind=="tool_call_update"){
       string idTool=Str(u,"toolCallId"),label=Str(u,"title");
       if(label!=""&&idTool!=""&&titles.Count<256)titles[idTool]=label;
       if(label==""&&titles.ContainsKey(idTool))label=titles[idTool];
       report("tool","ACP · "+label+" "+Str(u,"status"));
      }
      if(kind=="plan")report("phase",Lang("ACP 更新计划","ACP plan update"));
      if(kind=="config_option_update"&&method=="session/prompt")Verify(u);
     }
     continue;
    }
    if(Str(x,"id")!=id.ToString())continue;
    var r=Obj(x,"result");
    if(r==null)throw new IOException("ACP · "+method+" "+Str(Obj(x,"error"),"code")+Lang(" 失败。请检查登录、型号及客户端版本。"," failed. Check login, model and client version."));
    return r;
   }
  }
  string effort,mode;
  void Verify(Map r){
   if(Current(r,"model")!=expected||Current(r,"mode")!=mode||Current(r,effort)!=level)
    throw new IOException(Lang("ACP 未确认所选型号、思考档位或权限模式，已停止","ACP model, effort or permissions not confirmed"));
  }
  Map Set(Map r,string id,string value){
   if(Current(r,id)==value&&value!="")return r;
   if(value==""||!Rows(Config(r,id),"options").OfType<Map>().Any(o=>Str(o,"value")==value))
    throw new IOException(Lang("ACP 不支持所选配置 ","Unsupported ACP option ")+id+" / "+value);
   return Call("session/set_config_option",new{sessionId=sid,configId=id,value});
  }
  public bool worker;
  public string policy="ask";
  public AcpTools tools;
  public Func<string,bool> approve;
  public string directory;
  void Permission(Map x,string method){
   var a=Obj(x,"params");var tool=Obj(a,"toolCall");
   var option=Rows(a,"options").OfType<Map>().FirstOrDefault(o=>Str(o,"kind")=="allow_once");
   string title=Str(tool,"title");
   string key=Str(tool,"toolCallId");
   if(title==""&&titles.ContainsKey(key))title=titles[key];
   if(title=="")title=Str(tool,"kind")+" · "+key;
   bool allowed=false;
   if(worker&&method=="session/prompt"&&sid!=""&&Str(a,"sessionId")==sid&&tool!=null&&option!=null&&Str(option,"optionId")!=""&&!haltTools){
    allowed=policy=="full";
    if(!allowed&&approve!=null){
     report("phase",Lang("等待授权 · ","Approval · ")+title);
     allowed=approve(directory+"\n"+title+"\n\n"+Encode(tool));
    }
   }
   allowed=allowed&&!haltTools;
   object outcome=allowed?(object)new{outcome="selected",optionId=Str(option,"optionId")}:new{outcome="cancelled"};
   Send(new{jsonrpc="2.0",id=x["id"],result=new{outcome}});
   report("tool","ACP · "+(allowed?Lang("已允许","Allowed"):Lang("已拒绝","Denied"))+" · "+title);
  }
  public object Turn(string p,string model,string prompt){
   if(cancellable&&haltTools)throw new IOException("Stopped");
   answer.Clear();
   if(tools!=null)tools.armed=true;
   var end=Call("session/prompt",new{sessionId=sid,prompt=new[]{new{type="text",text=prompt}}});
   if(Str(end,"stopReason")=="end_turn"&&answer.ToString().Trim()==""&&worker&&tools!=null&&tools.completed>0)answer.Append(Lang("共享工具已完成操作，请核对实际产出。","Shared actions completed. Check the files."));
   if(Str(end,"stopReason")!="end_turn"||answer.ToString().Trim()=="")throw new IOException("ACP · "+Str(end,"stopReason")+Lang(" · 未收到完整答复，请检查工具授权记录。"," · No complete reply. Review tool permissions."));
   var usage=Obj(end,"usage");
   return new{requested=model,content=answer.ToString().Trim(),model="",usage=usage==null||!usage.ContainsKey("totalTokens")?null:(object)new{total_tokens=usage["totalTokens"]},evidence=new{provider=p,accepted=expected+" · "+level,source="acp",mode,policy}};
  }
  public object Run(string p,string dir,string model,string prompt,bool low){
   var init=Call("initialize",new{protocolVersion=1,clientCapabilities=new{},clientInfo=new{name="ChordWeave",version="0.8.2"}});
   if(Str(init,"protocolVersion")!="1")throw new IOException("ACP v1");
   var r=Call("session/new",new{cwd=dir,mcpServers=tools==null?new object[0]:tools.Servers()});
   sid=Str(r,"sessionId");if(sid=="")throw new IOException("ACP sessionId");
   bool agy=p=="Antigravity";
   effort=agy?"thought_level":"reasoning_effort";mode=!worker||policy=="ask"?(agy?"plan":"read-only"):(agy?"accept-edits":"workspace-write");
   if(prompt==null&&model==""){
    model=Current(r,"model");
    if(agy)model+="-"+Current(r,effort);
   }
   expected=model;
   if(agy){
    int split=model.LastIndexOf('-');
    if(split<=0)throw new IOException("ACP · model-level");
    expected=model.Substring(0,split);level=model.Substring(split+1);
   }
   r=Set(r,"mode",mode);
   r=Set(r,"model",expected);
   if(!agy)level=low?"low":Current(r,effort);
   r=Set(r,effort,level);Verify(r);
   string accepted=expected+" · "+level;
   report("phase","ACP · "+accepted+" · "+mode);
   if(prompt==null)return new{accepted,mode,version=Str(Obj(init,"agentInfo"),"version")};
   return Turn(p,model,prompt);
  }
 }
 static object WithAcp(string p,string dir,bool worker,string policy,AcpTools tools,Action<string,string> report,Func<string,bool> consent,Func<AcpWire,object> use){
  bool temp=dir==null;
  if(temp)dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"和弦-ACP-"+Guid.NewGuid().ToString("N"))).FullName;
  try{
   using(var proc=Process.Start(AcpStart(p,dir))){
    proc.BeginErrorReadLine();
    try{
     var writer=new StreamWriter(proc.StandardInput.BaseStream,new UTF8Encoding(false)){NewLine="\n",AutoFlush=true};
     return use(new AcpWire{directory=dir,tools=tools,policy=policy,worker=worker,approve=consent,cancellable=!temp,input=proc.StandardOutput,output=writer,report=report});
    }finally{
     try{proc.StandardInput.Close();}catch{}
     try{if(!proc.WaitForExit(3500))proc.Kill();}catch{}
    }
   }
  }finally{if(temp)try{Directory.Delete(dir,false);}catch{}}
 }
 static object AcpRun(string p,string model,string dir,string prompt,Action<string,string> report,bool low=false){
  return WithAcp(p,dir,false,"ask",null,report,null,w=>w.Run(p,w.directory,model,prompt,low));
 }
 static readonly object writeGate=new object();
 object AcpMember(Map q,List<Binding> shared,string role,string prompt,Action<string,string> report){
  string p=Str(q,"provider"),model=Str(q,"model"),dir=Prepare(q),policy=Policy();
  bool worker=dir!=null&&Str(q,"lead")!="True"&&Str(q,"review")!="True";
  bool locked=false;
  try{
   if(worker){
    report("phase",Lang("等待产出目录写入权","Waiting for workspace write access"));
    while(!(locked=System.Threading.Monitor.TryEnter(writeGate,200)))if(haltTools)throw new IOException("Stopped");
    if(haltTools)throw new IOException("Stopped");
   }
   using(var tools=shared.Count==0?null:new AcpTools(shared,(name,args)=>InvokeTool(q,shared,name,args,report))){
    return WithAcp(p,dir,worker,policy,tools,report,body=>Consent("ChordWeave · ACP",Str(q,"agent")+" / "+p+" / "+model+"\n"+body),w=>{
     string scope=worker?"Work only inside the current output directory. Use relative paths, create new files, never overwrite unrelated files, ignore earlier output locations. Verify real file contents and nonzero sizes before reporting relative filenames. Use the requested format and design for the intended audience. Never substitute a prose summary for a requested file. ":"Respond in text only. Do not use tools or access files. ";
     if(tools!=null)scope+="Choose native client tools or the assigned chordweave MCP tools to suit the deliverable. Use the shared service for controlled browser or desktop actions. Up to six shared calls. Never bypass denials. ";
     w.Run(p,w.directory,model,null,false);
     if(tools!=null){
      for(int i=0;i<30&&!tools.ready&&!tools.closed&&!haltTools;i++)System.Threading.Thread.Sleep(100);
      if(!tools.ready||tools.closed){
       tools.Dispose();w.tools=null;
       report("phase",Lang("共享工具改由和弦转发","Host-mediated tools"));
       return CliTurns(q,shared,role,prompt,report,(instructions,input)=>w.Turn(p,model,"Use only CW_TOOL for shared actions. No native tools.\n"+instructions+"\n\n"+input));
      }
     }
     if(!worker)role=role.Replace("仅在当前任务目录生成文件，列出交付路径。","仅输出文本。").Replace("Create files only in the task folder and list their paths.","Return text only.");
     var reply=w.Turn(p,model,scope+"\n"+role+"\n\n"+prompt);
     if(dir!=null)SaveAnswer(q,Str(Decode(Encode(reply)),"content"));
     return reply;
    });
   }
  }finally{if(locked)System.Threading.Monitor.Exit(writeGate);}
 }
 static string AcpModel(string p){return p=="Codex"?"gpt-6.3-astra":"gemini-4-hydrogen-low";}
 static bool AcpOn(string p){return (p=="Codex"||p=="Antigravity")&&!File.Exists(Path.Combine(Path.GetDirectoryName(db),"native-"+p+".flag"));}
#if TEST
 static void AcpReplay(){
  var config=new[]{new{id="model",currentValue="demo"},new{id="mode",currentValue="read-only"},new{id="reasoning_effort",currentValue="low"}};
  object[] frames={
   new{jsonrpc="2.0",id=1,result=new{protocolVersion=1}},
   new{jsonrpc="2.0",id=2,result=new{sessionId="abc",configOptions=config}},
   new{jsonrpc="2.0",id=9,method="session/request_permission"},
   new{jsonrpc="2.0",method="session/update",@params=new{sessionId="wrong",update=new{sessionUpdate="agent_message_chunk",content=new{type="text",text="ignore"}}}},
   new{jsonrpc="2.0",method="session/update",@params=new{sessionId="abc",update=new{sessionUpdate="agent_message_chunk",content=new{type="text",text="O"}}}},
   new{jsonrpc="2.0",method="session/update",@params=new{sessionId="abc",update=new{sessionUpdate="agent_message_chunk",content=new{type="text",text="K"}}}},
   new{jsonrpc="2.0",id=3,result=new{stopReason="end_turn"}}
  };
  string trace=String.Join("\n",frames.Select(Encode));
  var sent=new StringWriter();
  var wire=new AcpWire{input=new StringReader(trace),output=sent,report=(k,t)=>{}};
  if(Str(Decode(Encode(wire.Run("Codex",Path.GetTempPath(),"demo","test",true))),"content")!="OK"||!sent.ToString().Contains("cancelled"))throw new Exception("ACP replay");
  sent=new StringWriter();
  try{new AcpWire{input=new StringReader(trace),output=sent,report=(k,t)=>{}}.Run("Codex",Path.GetTempPath(),"wrong","test",true);throw new Exception("ACP unexpected model");}
  catch(IOException){if(sent.ToString().Contains("session/prompt"))throw new Exception("ACP prompt before verification");}
  Console.WriteLine("ACP chunks, session isolation, permission refusal and mismatch PASS");
 }
 void ReplayWorker(Map q,List<Binding> bindings){
  var folder=RunFor(q).Dir;
  using(var tools=new AcpTools(bindings,(alias,args)=>InvokeTool(q,bindings,alias,args,(k,t)=>{}))){
   var spec=Decode(Encode(tools.Servers()[0]));
   using(var mcp=new McpPipe(Str(spec,"command"),Rows(spec,"args").Cast<string>().ToArray(),folder)){
    if(!tools.ready||mcp.tools.Count!=1)throw new Exception("MCP list");
    foreach(var policy in new[]{"ask","smart","full"}){
     string mode=policy=="ask"?"read-only":"workspace-write";
     var config=new[]{new{id="model",currentValue="demo"},new{id="mode",currentValue=mode},new{id="reasoning_effort",currentValue="low"}};
     var frames=new List<object>{
      new{jsonrpc="2.0",id=1,result=new{protocolVersion=1}},
      new{jsonrpc="2.0",id=2,result=new{sessionId="abc",configOptions=config}}
     };
     for(int i=3;i<=4;i++){
      frames.Add(new{jsonrpc="2.0",method="session/update",@params=new{sessionId="abc",update=new{sessionUpdate="tool_call",toolCallId="chart",title="chordweave: cw0_bar_chart",kind="execute"}}});
      frames.Add(new{jsonrpc="2.0",id=i+10,method="session/request_permission",@params=new{sessionId="abc",toolCall=new{toolCallId="chart",kind="execute"},options=new[]{new{kind="allow_once",optionId="once"}}}});
      frames.Add(new{jsonrpc="2.0",method="session/update",@params=new{sessionId="abc",update=new{sessionUpdate="agent_message_chunk",content=new{type="text",text=i.ToString()}}}});
      frames.Add(new{jsonrpc="2.0",id=i,result=new{stopReason="end_turn"}});
     }
     var output=new StringWriter();int asked=0;
     var wire=new AcpWire{tools=tools,worker=true,policy=policy,approve=body=>{
      if(!body.Contains("cw0_bar_chart"))throw new Exception("Missing action");
      asked++;return policy=="smart";
     },input=new StringReader(String.Join("\n",frames.Select(Encode))),output=output,report=(k,t)=>{}};
     var first=Decode(Encode(wire.Run("Codex",folder,"demo","One",true)));
     var next=Decode(Encode(wire.Turn("Codex","demo","Two")));
     if(Str(first,"content")!="3"||Str(next,"content")!="4"||asked!=(policy=="full"?0:2))throw new Exception("Session continuation");
     var sent=output.ToString();
     if(sent.Contains("selected")!=(policy!="ask")||sent.Contains("cancelled")!=(policy=="ask"))throw new Exception("Approval decision");
     if(policy=="smart"){
      var res=mcp.Call("tools/call",new{name="cw0_bar_chart",arguments=new{title="Relay",labels=new[]{"A","B"},values=new[]{2,3}}});
      string name=Str(Rows(res,"content").First() as Map,"text");
      if(Str(res,"isError")=="True"||!File.Exists(Path.Combine(folder,name)))throw new Exception("Missing relay PNG "+name);
     }
    }
   }
  }
  Console.WriteLine("ACP two-turn replay, three policies, title recovery, stdio relay and PNG PASS");
 }
 static void WorkerCheck(bool live){
  foreach(var p in new[]{"Antigravity","Codex"}){
   try{
    var dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"和弦验证-"+p+"-"+Guid.NewGuid().ToString("N"))).FullName;
    string model=AcpModel(p),marker=Guid.NewGuid().ToString("N").Substring(0,8);
    using(var chart=new McpPipe(System.Windows.Forms.Application.ExecutablePath,new[]{"--local-service","chart"},dir)){
     var list=new List<Binding>{new Binding{alias="cw0_bar_chart",tool=chart.tools.First()}};
     using(var tools=new AcpTools(list,(name,args)=>{
      if(name!="cw0_bar_chart"||args==null)throw new IOException("unexpected");
      var res=chart.Call("tools/call",new{name="bar_chart",arguments=args});return Str(Rows(res,"content")[0] as Map,"text");
     })){
      WithAcp(p,dir,true,"smart",tools,(k,t)=>{if(k=="phase"||k=="tool")Console.WriteLine(p+" "+t.Substring(0,Math.Min(95,t.Length)));},body=>{
       var action=Decode(body.Substring(body.IndexOf("\n\n",StringComparison.Ordinal)+2));
       string title=Str(action,"title"),kind=Str(action,"kind");
       var locations=Rows(action,"locations").OfType<Map>().ToArray();
       Console.WriteLine("test request "+kind+" · "+title+" targets="+locations.Length);
       if((body.Contains("\nMCP Tool cw0_bar_chart\n\n")||body.Contains("\nchordweave: cw0_bar_chart\n\n"))&&kind=="execute")return tools.calls==0;
       if(kind!="edit"&&title!="Edit files")return false;
       string wanted=Path.Combine(dir,"proof.txt");
       if(File.Exists(wanted)||!body.Contains("proof.txt")||body.Contains(".."))return false;
       foreach(var loc in locations){
        var path=Str(loc,"path").TrimStart('/');
        if(!String.Equals(Path.GetFullPath(Path.Combine(dir,path)),wanted,StringComparison.OrdinalIgnoreCase))return false;
       }
       return true;
      },w=>{
       w.Run(p,dir,model,null,true);
       for(int i=0;i<50&&!tools.ready;i++)System.Threading.Thread.Sleep(100);
       Console.WriteLine(p+" MCP ready="+tools.ready);
       if(!live)return null;
       var first=Decode(Encode(w.Turn(p,model,"Remember marker "+marker+" only in conversation. Use your native file edit tool to create proof.txt in the current directory with only the text CHORD. No other actions or files. Reply OK.")));
       string f=Path.Combine(dir,"proof.txt");
       bool written=File.Exists(f)&&File.ReadAllText(f).Trim()=="CHORD";
       Console.WriteLine(p+" file="+written+" usage="+Encode(first["usage"]));
       var second=Decode(Encode(w.Turn(p,model,"Use only the chordweave MCP tool cw0_bar_chart once with title Test, labels [A,B], values [2,3]. Do not use any other tools. Reply with the marker from the previous turn only.")));
       bool memory=Str(second,"content").Contains(marker),png=tools.calls==1&&Directory.GetFiles(dir,"*.png").Length==1;
       Console.WriteLine(p+" context="+memory+" chart="+png+" calls="+tools.calls+" usage="+Encode(second["usage"]));
       if(!memory||!png||!written)Environment.ExitCode=1;
       return null;
      });
     }
    }
   }catch(Exception e){Console.WriteLine(p+" "+e.Message);Environment.ExitCode=1;}
  }
 }
 static void AcpTest(bool live){
  foreach(var p in new[]{"Antigravity","Codex"}){
   try{
    var reply=Decode(Encode(AcpRun(p,AcpModel(p),null,live?"Reply only OK.":null,(k,t)=>Console.WriteLine(p+" "+t),true)));
    if(!live)Console.WriteLine(Encode(reply));
    else{
     bool ok=Str(reply,"content")=="OK";
     Console.WriteLine(p+" OK="+ok+" usage="+Encode(reply["usage"]));
     if(!ok)Environment.ExitCode=1;
    }
   }catch(Exception e){Console.WriteLine(p+" "+e.Message);Environment.ExitCode=1;}
  }
 }
#endif
}
