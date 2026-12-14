using System;
using System.Linq;
using System.IO;
using System.IO.Pipes;
using System.Security.Principal;
using System.Security.AccessControl;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave{
 static string ModePath{get{return Path.Combine(Path.GetDirectoryName(db),"authorization.txt");}}
 static string Policy(){
  try{string v=File.ReadAllText(ModePath);return v=="ask"||v=="full"||v=="smart"?v:"ask";}
  catch(FileNotFoundException){return "smart";}
  catch{return "ask";}
 }
 static bool NeedsApproval(string policy,string service){
  return policy!="full"&&(policy!="smart"||(service!="chart"&&service!="office"));
 }
 readonly object consentGate=new object();
 bool Consent(string title,string message){
  lock(consentGate){
   if(haltTools||IsDisposed)return false;
   return (bool)Invoke(new Func<bool>(()=>Approve(title,message)))&&!haltTools;
  }
 }
 // One local stdio facade per worker. Only bindings assigned to this worker are exposed.
 sealed class AcpTools:IDisposable{
  readonly NamedPipeServerStream pipe;
  readonly string name="ChordWeave-"+Guid.NewGuid().ToString("N");
  readonly List<Binding> list;
  readonly Func<string,Map,string> call;
  public volatile bool ready,closed,armed;
  public int calls; public volatile int completed;
  public object[] Servers(){return new object[]{new{name="chordweave",command=Application.ExecutablePath,args=new[]{"--acp-tools",name},env=new object[0]}};}
  public AcpTools(List<Binding> tools,Func<string,Map,string> invoke){
   list=tools;call=invoke;
   var acl=new PipeSecurity();
   acl.SetAccessRuleProtection(true,false);
   acl.AddAccessRule(new PipeAccessRule(WindowsIdentity.GetCurrent().User,PipeAccessRights.FullControl,AccessControlType.Allow));
   pipe=new NamedPipeServerStream(name,PipeDirection.InOut,1,PipeTransmissionMode.Byte,PipeOptions.Asynchronous,8192,8192,acl);
   Task.Run((Action)Serve);
  }
  void Serve(){
   try{
    pipe.WaitForConnection();
    var reader=new StreamReader(pipe,new UTF8Encoding(false));
    var writer=new StreamWriter(pipe,new UTF8Encoding(false)){AutoFlush=true,NewLine="\n"};
    while(!closed){
     var line=reader.ReadLine();if(line==null||line.Length>1000000)break;
     var frame=Decode(line);if(!frame.ContainsKey("id"))continue;
     var id=frame["id"];var args=Part(frame,"params");object result;
     switch(Str(frame,"method")){
      case "initialize":result=new{protocolVersion=Str(args,"protocolVersion"),capabilities=new{tools=new{}},serverInfo=new{name="ChordWeave",version="0.8.2"}};break;
      case "ping":result=new{};break;
      case "tools/list":result=new{tools=list.Select(b=>new{name=b.alias,description=Str(b.tool,"description"),inputSchema=b.tool["inputSchema"]}).ToArray()};ready=true;break;
      case "tools/call":{
       string text;bool error=false;
       try{
        if(closed||!armed||!ready||haltTools||++calls>6)throw new IOException("Tools unavailable or limit reached");
        text=call(Str(args,"name"),Part(args,"arguments"));completed++;
       }catch(Exception e){error=true;text=e.Message;}
       result=new{content=new[]{new{type="text",text}},isError=error};break;
      }
      default:writer.WriteLine(Encode(new{jsonrpc="2.0",id,error=new{code=-32601,message="Unsupported"}}));continue;
     }
     writer.WriteLine(Encode(new{jsonrpc="2.0",id,result}));
    }
   }catch(Exception){}finally{closed=true;pipe.Dispose();}
  }
  public void Dispose(){closed=true;pipe.Dispose();}
 }
 static void ForwardTools(string name){
  if(!System.Text.RegularExpressions.Regex.IsMatch(name,@"^ChordWeave-[0-9a-f]{32}$"))return;
  using(var pipe=new NamedPipeClientStream(".",name,PipeDirection.InOut,PipeOptions.Asynchronous,TokenImpersonationLevel.Identification)){
   pipe.Connect(8000);
   var input=Console.OpenStandardInput();var output=Console.OpenStandardOutput();
   Task.WaitAny(Task.Run(()=>input.CopyTo(pipe)),Task.Run(()=>pipe.CopyTo(output)));
  }
 }
}
