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
   var watch=Stopwatch.StartNew();
   while(true){
    if((method=="session/prompt"&&cancellable&&haltTools)||watch.ElapsedMilliseconds>(method=="session/prompt"?300000:40000)){if(sid!="")Send(new{jsonrpc="2.0",method="session/cancel",@params=new{sessionId=sid}});throw new IOException("ACP · stopped / timeout");}
    var read=input.ReadLineAsync();
    while(!read.Wait(200)){
     if((method=="session/prompt"&&cancellable&&haltTools)||watch.ElapsedMilliseconds>(method=="session/prompt"?300000:40000)){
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
       Send(new{jsonrpc="2.0",id=x["id"],result=new{outcome=new{outcome="cancelled"}}});
       report("tool",Lang("ACP 已拒绝额外授权","ACP permission declined"));
      }else Send(new{jsonrpc="2.0",id=x["id"],error=new{code=-32601,message="Unsupported"}});
     }else if(op=="session/update"&&sid!=""&&Str(Obj(x,"params"),"sessionId")==sid){
      var u=Obj(Obj(x,"params"),"update");
      string kind=Str(u,"sessionUpdate");
      if(kind=="agent_message_chunk"&&method=="session/prompt"&&Str(Obj(u,"content"),"type")=="text"){
       answer.Append(Str(Obj(u,"content"),"text"));
       if(answer.Length>2000000)throw new IOException("ACP response limit");
      }
      if(kind=="tool_call"||kind=="tool_call_update")report("tool","ACP · "+kind+" "+Str(u,"status"));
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
  public object Run(string p,string dir,string model,string prompt,bool low){
   var init=Call("initialize",new{protocolVersion=1,clientCapabilities=new{},clientInfo=new{name="ChordWeave",version="0.7.2"}});
   if(Str(init,"protocolVersion")!="1")throw new IOException("ACP v1");
   var r=Call("session/new",new{cwd=dir,mcpServers=new object[0]});
   sid=Str(r,"sessionId");if(sid=="")throw new IOException("ACP sessionId");
   bool agy=p=="Antigravity";
   effort=agy?"thought_level":"reasoning_effort";mode=agy?"plan":"read-only";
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
   if(cancellable&&haltTools)throw new IOException("Stopped");
   var end=Call("session/prompt",new{sessionId=sid,prompt=new[]{new{type="text",text=prompt}}});
   if(Str(end,"stopReason")!="end_turn"||answer.ToString().Trim()=="")throw new IOException("ACP · "+Str(end,"stopReason"));
   var usage=Obj(end,"usage");
   return new{requested=model,content=answer.ToString().Trim(),model="",usage=usage==null||!usage.ContainsKey("totalTokens")?null:(object)new{total_tokens=usage["totalTokens"]},evidence=new{provider=p,accepted,source="acp",mode}};
  }
 }

 static object AcpRun(string p,string model,string dir,string prompt,Action<string,string> report,bool low=false){
  bool temp=dir==null;
  if(temp)dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"和弦-ACP-"+Guid.NewGuid().ToString("N"))).FullName;
  try{
   using(var proc=Process.Start(AcpStart(p,dir))){
    proc.BeginErrorReadLine();
    try{
     var writer=new StreamWriter(proc.StandardInput.BaseStream,new UTF8Encoding(false)){NewLine="\n",AutoFlush=true};
     return new AcpWire{cancellable=!temp,input=proc.StandardOutput,output=writer,report=report}.Run(p,dir,model,prompt,low);
    }finally{
     try{proc.StandardInput.Close();}catch{}
     try{if(!proc.WaitForExit(3500))proc.Kill();}catch{}
    }
   }
  }finally{if(temp)try{Directory.Delete(dir,false);}catch{}}
 }
 static string AcpModel(string p){return p=="Codex"?"gpt-6.3-astra":"gemini-4-hydrogen-low";}
 static bool AcpOn(string p){return (p=="Codex"||p=="Antigravity")&&File.Exists(Path.Combine(Path.GetDirectoryName(db),"acp-"+p+".flag"));}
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
