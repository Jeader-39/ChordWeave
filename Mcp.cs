using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave {
 const string Protocol="2025-11-25";
 static Map Decode(string s){return (Map)Json().DeserializeObject(s);}
 static string Encode(object o){return Json().Serialize(o);}
 static string QuoteArg(string s){
  if(s.IndexOf('\0')>=0)throw new IOException("Invalid argument");
  return "\""+Regex.Replace(s,@"\\*(?=""|$)",m=>m.Value+m.Value).Replace("\"","\\\"")+"\"";
 }
 sealed class McpPipe:IDisposable{
  Process proc;
  StreamWriter writer;
  int seq;
  public List<Map> tools=new List<Map>();
  public string version;
  public bool Alive{get{return proc!=null&&!proc.HasExited;}}
  public McpPipe(string exe,string[] args,string cwd){
   var psi=ClientStart(exe,String.Join(" ",args.Select(QuoteArg)),cwd);
   psi.EnvironmentVariables["PWD"]=cwd;
   try{
    proc=Process.Start(psi);
    proc.StandardError.BaseStream.CopyToAsync(Stream.Null);
    writer=new StreamWriter(proc.StandardInput.BaseStream,new UTF8Encoding(false)){NewLine="\n",AutoFlush=true};
    var init=Call("initialize",new{protocolVersion=Protocol,capabilities=new{},clientInfo=new{name="ChordWeave",version="0.8.6"}});
    version=Str(init,"protocolVersion");
    if(!new[]{Protocol,"2025-06-18","2025-03-26","2024-11-05"}.Contains(version))throw new IOException("MCP protocol "+version);
    Send(new{jsonrpc="2.0",method="notifications/initialized"});
    string cursor="";
    for(int page=0;page<12;page++){
     var list=Call("tools/list",cursor==""?(object)new{}:new{cursor});
     foreach(var t in Rows(list,"tools").OfType<Map>()){
      string name=Str(t,"name");
      if(!Regex.IsMatch(name,@"\A[A-Za-z0-9_.-]{1,128}\z")||!t.ContainsKey("inputSchema")||!(t["inputSchema"] is Map)||tools.Any(x=>Str(x,"name")==name))continue;
      tools.Add(t);
      if(tools.Count>256)throw new IOException("MCP > 256 tools");
     }
     cursor=Str(list,"nextCursor");if(cursor=="")break;
    }
    if(cursor!="")throw new IOException("MCP pagination limit");
   }catch{Dispose();throw;}
  }
  void Send(object o){writer.WriteLine(Encode(o));}
  public Map Call(string method,object args){
   int id=++seq;
   var t=Task.Run(()=>{
    Send(new{jsonrpc="2.0",id,method,@params=args});
    for(int k=0;k<512;k++){
     var line=proc.StandardOutput.ReadLine();
     if(line==null||line.Length>4000000)throw new IOException(Lang("MCP 服务关闭或响应过大","MCP closed or oversized reply"));
     var msg=Decode(line);
     if(Str(msg,"jsonrpc")!="2.0")throw new IOException("Invalid JSON-RPC");
     if(msg.ContainsKey("method")){
      if(msg.ContainsKey("id")){
       if(Str(msg,"method")=="ping")Send(new{jsonrpc="2.0",id=msg["id"],result=new{}});
       else Send(new{jsonrpc="2.0",id=msg["id"],error=new{code=-32601,message="Unsupported"}});
      }
      continue;
     }
     if(Str(msg,"id")!=id.ToString())continue;
     if(msg.ContainsKey("error"))throw new IOException("MCP "+method+" · "+Str(msg["error"] as Map,"code"));
     return (Map)msg["result"];
    }
    throw new IOException("MCP notification limit");
   });
   if(!((IAsyncResult)t).AsyncWaitHandle.WaitOne(method=="tools/call"?60000:15000)){
    Dispose();throw new TimeoutException("MCP "+method+" timeout");
   }
   return t.GetAwaiter().GetResult();
  }
  public void Dispose(){
   var p=proc;if(p==null)return;
   try{p.StandardInput.Close();if(!p.WaitForExit(400))p.Kill();}catch{}
   p.Dispose();proc=null;
  }
 }
 // A separate stdio process also works as a local MCP server.
 static void ServeCharts(){
  var utf=new UTF8Encoding(false);
  var input=new StreamReader(Console.OpenStandardInput(),utf);
  var output=new StreamWriter(Console.OpenStandardOutput(),utf){NewLine="\n",AutoFlush=true};
  string line;
  while((line=input.ReadLine())!=null){
   var req=Decode(line);if(!req.ContainsKey("id"))continue;
   var id=req["id"];object result;
   switch(Str(req,"method")){
    case "initialize":result=new{protocolVersion=Protocol,serverInfo=new{name="ChordWeave "+serviceKind,version="1.0"},capabilities=new{tools=new{}}};break;
    case "ping":result=new{};break;
    case "tools/list":if(serviceKind!="chart"){result=new{tools=LocalTools()};break;}result=new{tools=new[]{new{name="bar_chart",description="Save a horizontal bar chart as a new PNG in the output folder. Use only supplied nonnegative data.",inputSchema=new{type="object",properties=new{title=new{type="string",maxLength=48},labels=new{type="array",items=new{type="string",maxLength=18},minItems=1,maxItems=12},values=new{type="array",items=new{type="number",minimum=0},minItems=1,maxItems=12}},required=new[]{"title","labels","values"},additionalProperties=false}}}};break;
    case "tools/call":
     try{
      var param=(Map)req["params"];
      if(serviceKind!="chart"){var reply=LocalAction(Str(param,"name"),(Map)param["arguments"]);result=new{content=new[]{new{type="text",text=reply}}};break;}
      if(Str(param,"name")!="bar_chart")throw new Exception();
      string file=Chart((Map)param["arguments"]);
      result=new{content=new[]{new{type="text",text=file}}};
     }catch(Exception ex){result=new{isError=true,content=new[]{new{type="text",text=ex.Message}}};}
     break;
    default:output.WriteLine(Encode(new{jsonrpc="2.0",id,error=new{code=-32601,message="Unknown method"}}));continue;
   }
   output.WriteLine(Encode(new{jsonrpc="2.0",id,result}));
  }
 }
 static string Chart(Map a){
  var title=Str(a,"title");var labels=Rows(a,"labels").Cast<string>().ToArray();
  var values=Rows(a,"values").Select(x=>Convert.ToDouble(x,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
  if(title.Length>48||title.Trim()==""||labels.Length!=values.Length||values.Length<1||values.Length>12||labels.Any(x=>String.IsNullOrWhiteSpace(x)||x.Length>18)||values.Any(x=>!(x>=0&&x<=1e15)))throw new Exception();
  string file="Chart-"+Guid.NewGuid().ToString("N").Substring(0,10)+".png";
  var art=new Art(a);
  using(var track=new SolidBrush(Art.Paint(art.tint)))
  using(var b=new Bitmap(1440,168+values.Length*78))
  using(var g=Graphics.FromImage(b))
  using(var f=new Font(art.font,22,GraphicsUnit.Pixel))
  using(var h=new Font(art.font,28,FontStyle.Bold,GraphicsUnit.Pixel))
  using(var ink=new SolidBrush(Art.Paint(art.ink)))
  using(var green=new SolidBrush(Art.Paint(art.accent))){
   g.Clear(Art.Paint(art.paper));g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
   g.DrawString(title,h,ink,art.layout=="center"?Math.Max(20,(1440-g.MeasureString(title,h).Width)/2):42,36);
   if(art.layout=="split")g.FillRectangle(green,0,0,15,b.Height);
   double max=values.Max();
   int start=(int)labels.Max(x=>g.MeasureString(x,f).Width)+82;
   for(int i=0;i<values.Length;i++){
    int y=120+i*78,w=1130-start;
    g.DrawString(labels[i],f,ink,44,y);
    g.FillRectangle(track,start,y,w,32);
    if(max>0){
     var length=(int)(values[i]/max*w);
     if(art.layout=="center"){g.FillRectangle(green,start,y+12,length,8);g.FillEllipse(green,start+length-12,y+4,24,24);}
     else g.FillRectangle(green,start,y,length,32);
    }
    g.DrawString(values[i].ToString("G12"),f,ink,1150,y);
   }
   using(var s=new FileStream(file,FileMode.CreateNew,FileAccess.Write))b.Save(s,System.Drawing.Imaging.ImageFormat.Png);
  }
  return file;
 }

 sealed class Service:IDisposable {
  public string name,dir,exe,key,target,last="";
  public McpPipe pipe;
  public void Dispose(){pipe.Dispose();}
 }
 readonly Dictionary<string,Service> services=new Dictionary<string,Service>();
 readonly object toolGate=new object();

 object Connect(Map q){
  lock(toolGate){
   OutputRun lane;var dir=CheckOutput(outputs.TryGetValue(Str(q,"autoTask"),out lane)?lane.Dir:ReadOutput());var key=Str(q,"id");bool local=IsBuiltin(key);
   string exe=local?Application.ExecutablePath:Str(q,"exe");
   if(!Regex.IsMatch(exe,@"^[A-Za-z]:\\.+\.exe$",RegexOptions.IgnoreCase)||!File.Exists(exe))throw new IOException(Lang("请选择本机的 .exe 文件","Choose a local .exe file"));
   var args=local?(key=="desktop"?new[]{"--local-service",key,Str(q,"handle"),Str(q,"pid")}:new[]{"--local-service",key}):Rows(q,"args").Cast<string>().ToArray();
   var slot=lane==null?key:lane.Id+":"+key;Disconnect(slot);
   var s=new Service{target=Str(q,"target"),name=key=="chart"?"ChordWeave":Str(q,"name"),dir=dir,exe=exe,key=key,pipe=new McpPipe(exe,args,dir)};
   services[slot]=s;
   return new{dir,target=s.target,version=s.pipe.version,tools=s.pipe.tools.Select(t=>new{name=Str(t,"name"),description=Str(t,"description"),schema=t["inputSchema"]}).ToArray()};
  }
 }
 void Disconnect(string key){
  lock(toolGate){
   Service s;if(services.TryGetValue(key,out s)){services.Remove(key);s.Dispose();}
  }
 }
 class Binding{public Service service;public string name,alias;public Map tool;}
 static bool Matches86(OutputRun run,Service s){
  return s.dir==run.Dir||(!IsBuiltin(s.key)&&s.dir==ReadOutput()&&outputs.Count==1);
 }
 List<Binding> Bindings(Map q){
  var list=new List<Binding>();
  if(Str(q,"probe")=="True")return list;
  if(Str(q,"lead")=="True"||Str(q,"review")=="True")return WithPages(q,list);
  lock(toolGate){
   foreach(var item in Rows(q,"mcp").OfType<Map>()){
    var run=RunFor(q);Service s;
    if((!services.TryGetValue(run.Id+":"+Str(item,"id"),out s)&&!services.TryGetValue(Str(item,"id"),out s))||!Matches86(run,s)||!s.pipe.Alive)throw new IOException(Lang("请在工具中心重新连接服务","Reconnect in Tools"));
    string name=Str(item,"name");
    var tool=s.pipe.tools.Single(t=>Str(t,"name")==name);
    var alias="cw"+list.Count+"_"+Regex.Replace(name,@"[^a-zA-Z0-9_-]","_");
    list.Add(new Binding{service=s,name=name,alias=alias.Substring(0,Math.Min(64,alias.Length)),tool=tool});
   }
   if(list.Count>12&&list.Any(b=>b.service.key=="office"&&b.name=="file_create"))list.RemoveAll(b=>b.service.key=="office"&&b.name=="file_create");
   if(list.Count>12)throw new IOException("MCP limit 12");
  }
  return WithPages(q,list);
 }
 bool Approve(string title,string body,bool persist=false){
  using(var f=new Form{Text=title,Width=600,Height=430,StartPosition=FormStartPosition.CenterParent,MinimizeBox=false,ShowInTaskbar=false})
  using(var ok=new Button{Text=persist?Lang("启用完全授权","Enable full access"):Lang("允许一次","Allow once"),DialogResult=DialogResult.OK,AutoSize=true})
  using(var cancel=new Button{Text=Lang("拒绝","Deny"),DialogResult=DialogResult.Cancel,AutoSize=true}){
   var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=48,FlowDirection=FlowDirection.RightToLeft,Padding=new Padding(6)};
   bar.Controls.Add(cancel);bar.Controls.Add(ok);
   f.Controls.Add(new TextBox{Multiline=true,ReadOnly=true,Dock=DockStyle.Fill,ScrollBars=ScrollBars.Vertical,Text=body.Replace("\n","\r\n")});
   f.Controls.Add(bar);f.CancelButton=cancel;f.AcceptButton=cancel;
   return f.ShowDialog(this)==DialogResult.OK;
  }
 }
 static string ControlSummary(Service s,Map args){
  if(s.last==""||!args.ContainsKey("id"))return "";
  var snapshot=Decode(s.last);
  var item=Rows(snapshot,"controls").OfType<Map>().FirstOrDefault(x=>Str(x,"id")==Str(args,"id"));
  if(item==null)throw new IOException(Lang("请先读取目标控件","Read the target control first"));
  return Lang("目标控件（上次读取）","Target control at last read")+"\n"+Str(snapshot,"page")+Str(snapshot,"window")+"\n"+Encode(item);
 }
 string InvokeTool(Map q,List<Binding> bindings,string alias,Map args,Action<string,string> report){
  var b=bindings.SingleOrDefault(x=>x.alias==alias);
  if(b==null||args==null||Encode(args).Length>32000)throw new IOException("Invalid MCP tool or arguments");
  if(b.alias=="read_shared"){
   if(Policy()=="ask"){
    report("phase",Lang("等待确认 · 读取共享材料","Approval · read shared text"));
    if(!Consent("ChordWeave · read_shared",Str(q,"agent")+" / "+Str(q,"provider")+" / "+Str(q,"model")+"\n"+RunFor(q).Dir+"\n"+Lang("允许将选中材料的指定片段发给本成员？","Send the requested segment to this member?")+"\n"+Encode(args)))throw new IOException(Lang("已拒绝读取","Read denied"));
   }
   return ReadPage(q,args,report);
  }
  var s=b.service;string tag="MCP · "+s.name+" / "+b.name;
  report("tool",tag);
  lock(toolGate){
   if(haltTools||!s.pipe.Alive||!Matches86(RunFor(q),s))throw new IOException(Lang("工具已停止","Tools stopped"));
   if(NeedsApproval(Policy(),b.name=="file_create"?"file":s.key)){
    report("phase",Lang("等待确认 · ","Approval · ")+b.name);
    var message=Lang("工具返回内容将发送给模型，并可能出现在交接和记录中。请核对操作与参数。","Results go to the model and may be included in handoffs and history. Check the operation and arguments.")+"\n\n"+Str(q,"agent")+" / "+Str(q,"provider")+"\n"+s.exe+"\n"+tag+"\n"+s.dir+"\n"+s.target+"\n\n"+Encode(args)+"\n\n"+ControlSummary(s,args);
    if(!Consent("ChordWeave · MCP",message)){report("tool",tag+" ×");throw new IOException(Lang("已拒绝工具调用","Tool call denied"));}
   }
   if(haltTools)throw new IOException(Lang("已停止后续操作","Further actions stopped"));
   if(s.key!="office"&&s.key!="chart")report("phase",tag);
   if(s.key=="office"||s.key=="chart"){
    args.Remove("design");
    if(q.ContainsKey("design")&&q["design"] is Map)args["design"]=q["design"];
   }
   var result=s.pipe.Call("tools/call",new{name=b.name,arguments=args});
   
   var text=String.Join("\n",Rows(result,"content").OfType<Map>().Where(x=>Str(x,"type")=="text").Select(x=>Str(x,"text")));
   if(Str(result,"isError")=="True")throw new IOException(tag+Lang(" 执行失败"," failed")+(IsBuiltin(s.key)?" · "+text:""));
   if(s.key=="desktop"||s.key=="browser")s.last=text.StartsWith("{")?text:"";
   if(text==""&&result.ContainsKey("structuredContent"))text=Encode(result["structuredContent"]);
   if(s.key=="chart"||s.key=="office")RunFor(q).Mark(Path.Combine(s.dir,text));
   report("tool",tag+" ✓");
   return text.Length>12000?text.Substring(0,12000)+" [truncated]":text==""?"[No text result]":text;
  }
 }
 static object[] Definitions(List<Binding> list,bool claude){
  return list.Select(b=>{
   var desc=Str(b.tool,"description");var schema=b.tool["inputSchema"];
   return claude?(object)new{name=b.alias,description=desc,input_schema=schema}:new{type="function",function=new{name=b.alias,description=desc,parameters=schema}};
  }).ToArray();
 }
 Map AskWithTools(Map q,Map body,List<Binding> list,Action<string,string> report){
  string p=Str(q,"provider"),url=Endpoint(p,Str(q,"workspace").Trim(),false),key=Str(q,"key").Trim();
  bool claude=p=="Claude";
  if(list.Count==0)return Fetch(p,key,url,body);
  var messages=new List<object>((object[])body["messages"]);
  body["messages"]=messages;
  body["tools"]=Definitions(list,claude);
  long total=0;int calls=0;
  for(int turn=0;turn<4;turn++){
   if(haltTools)throw new IOException(Lang("已停止后续请求","Further requests stopped"));
   if(turn==3)body.Remove("tools");
   var data=Fetch(p,key,url,body);
   Map usage=data.ContainsKey("usage")?data["usage"] as Map:null;
   if(usage!=null){
    if(claude)total+=Convert.ToInt64(usage["input_tokens"])+Convert.ToInt64(usage["output_tokens"]);
    else if(usage.ContainsKey("total_tokens"))total+=Convert.ToInt64(usage["total_tokens"]);
    report("tokens",total.ToString());
   }
   var choice=Rows(data,"choices").OfType<Map>().FirstOrDefault();
   if((claude?Str(data,"stop_reason"):Str(choice,"finish_reason"))!=(claude?"tool_use":"tool_calls")){
    if(total>0)data["usage"]=new Map{{"total_tokens",total}};
    return data;
   }
   if(turn==3)break;
   var msg=claude?data:(Map)choice["message"];
   var requests=Rows(msg,claude?"content":"tool_calls").OfType<Map>().Where(x=>!claude||Str(x,"type")=="tool_use").ToArray();
   if(requests.Length==0||(calls+=requests.Length)>6)throw new IOException(Lang("工具请求无效或超过 6 次上限","Invalid request or over 6 calls"));
   if(claude)messages.Add(new{role="assistant",content=data["content"]});else messages.Add(msg);
   var results=new List<object>();
   foreach(var req in requests){
    var fn=claude?req:(Map)req["function"];
    var args=claude?(Map)fn["input"]:Decode(Str(fn,"arguments"));
    var text=InvokeTool(q,list,Str(fn,"name"),args,report);
    if(claude)results.Add(new{type="tool_result",tool_use_id=Str(req,"id"),content=text});
    else messages.Add(new{role="tool",tool_call_id=Str(req,"id"),content=text});
   }
   if(claude)messages.Add(new{role="user",content=results});
  }
  throw new IOException(Lang("已达工具轮次上限","Tool turn limit reached"));
 }
}

