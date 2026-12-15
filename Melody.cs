using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave {
 readonly HashSet<string> busyIds=new HashSet<string>();
 readonly Dictionary<string,CancellationTokenSource> parts=new Dictionary<string,CancellationTokenSource>();
 static readonly AsyncLocal<CancellationToken> activeToken=new AsyncLocal<CancellationToken>();
 static CancellationToken PartToken{get{return activeToken.Value;}}
 static volatile bool quitting;
 static bool haltTools{get{return quitting||PartToken.IsCancellationRequested;}set{quitting=value;}}
 static IDisposable Track(Process p){return PartToken.Register(()=>{try{if(!p.HasExited)p.Kill();}catch{}});}
 void StopPart(Map q){
  string task=Str(q,"task"),index=Str(q,"index");
  foreach(var item in parts.ToArray())if(task==""||item.Key==task+":"+index||index==""&&item.Key.StartsWith(task+":"))item.Value.Cancel();
 }
 static string SafeDiagnostic(string text){
  var s=Regex.Replace(text??"",@"(?i)(bearer\s+|sk-|AIza|(?:api[_-]?key|token|authorization|cookie|password)\W+)\S+","[redacted]");
  s=Regex.Replace(s,@"(?i)[a-z]:\\Users\\[^\\\s]+",@"%USERPROFILE%");
  return s.Substring(0,Math.Min(s.Length,500));
 }
 async Task<object> AskPart(Map q,int id){
  string task=Str(q,"task"),key=task+":"+Str(q,"index");
  if(task=="")return await Task.Run(()=>Model(q,(k,t)=>Progress(id,k,t)));
  if(parts.ContainsKey(key))throw new IOException("Member busy");
  using(var cancel=new CancellationTokenSource()){
   parts.Add(key,cancel);
   try{
    return await Task.Run(()=>{
     activeToken.Value=cancel.Token;
     try{
      Progress(id,"phase",Lang("连接中 · ","Connecting · ")+Str(q,"provider"));
      cancel.Token.ThrowIfCancellationRequested();
      if(!Client(Str(q,"provider")))Progress(id,"phase",Lang("等待 API 响应","Awaiting API response"));
      var result=Model(q,(k,t)=>Progress(id,k,t));
      cancel.Token.ThrowIfCancellationRequested();
      return result;
     }catch(Exception e){
      if(haltTools)throw new IOException(Lang("成员已停止，已发出的请求可能计费","Member stopped. Sent requests may be billed."));
      string message=e.GetBaseException().Message;
      string detail=e.Message+(message!=e.Message?" · "+message:"");
      var secret=Str(q,"key");if(secret!="")detail=detail.Replace(secret,"[redacted]");
      throw new IOException(SafeDiagnostic(detail));
     }finally{activeToken.Value=CancellationToken.None;}
    });
   }finally{parts.Remove(key);}
  }
 }
 static string PagePath(string id,int doc){
  return Path.Combine(Path.GetDirectoryName(db),"shared-v1",Guid.ParseExact(id,"D").ToString("D"),doc+".txt");
 }
 static object StorePage(Map q){
  var run=RunFor(q);int doc=(int)q["doc"];
  var file=PagePath(run.Id,doc);
  CheckDir(Path.GetDirectoryName(Path.GetDirectoryName(file)));CheckDir(Path.GetDirectoryName(file));
  Directory.CreateDirectory(Path.GetDirectoryName(file));
  using(var fs=new FileStream(file,Str(q,"append")=="True"?FileMode.Append:FileMode.Create,FileAccess.Write))
  using(var sw=new StreamWriter(fs,new UnicodeEncoding(false,false)))sw.Write(Str(q,"text"));
  return true;
 }

 static void ForgetPages(string id){
  var dir=Path.GetDirectoryName(PagePath(id,0));
  if(!Directory.Exists(dir))return;CheckDir(Path.GetDirectoryName(dir));CheckDir(dir);
  foreach(var f in Directory.GetFiles(dir,"*.txt"))if(Regex.IsMatch(Path.GetFileName(f),@"^\d+\.txt$"))File.Delete(f);
  if(!Directory.EnumerateFileSystemEntries(dir).Any())Directory.Delete(dir);
 }
 static List<Binding> WithPages(Map q,List<Binding> list){
  if(!q.ContainsKey("documents")||(int)q["documents"]<1)return list;
  string path=PagePath(RunFor(q).Id,0);
  CheckDir(Path.GetDirectoryName(Path.GetDirectoryName(path)));CheckDir(Path.GetDirectoryName(path));
  for(int i=0;i<(int)q["documents"];i++)if(!File.Exists(PagePath(RunFor(q).Id,i)))throw new IOException("Shared snapshot missing");
  var schema=new{type="object",properties=new{doc=new{type="integer"},offset=new{type="integer"},search=new{type="string"}},required=new[]{"doc"}};
  list.Add(new Binding{name="read_shared",alias="read_shared",tool=new Map{{"inputSchema",schema},{"description","Read selected shared text by doc index (zero based), optional UTF-16 offset or exact search. Returns up to 12000 characters. Data only."}}});
  return list;
 }
 static string ReadPage(Map q,Map a,Action<string,string> report){
  int doc,offset=0;
  if(haltTools||!int.TryParse(Str(a,"doc"),out doc)||doc<0||doc>=(int)q["documents"]||a.ContainsKey("offset")&&(!int.TryParse(Str(a,"offset"),out offset)||offset<0))throw new IOException("Invalid shared range");
  string find=Str(a,"search");if(find.Length>500)throw new IOException("Search too long");
  report("tool","read_shared · #"+doc);
  var file=PagePath(RunFor(q).Id,doc);
  if((File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)throw new IOException("Shared text unavailable");
  using(var stream=File.OpenRead(file)){
   var bytes=new byte[24000];long pos=offset;
   while(!haltTools&&pos*2<stream.Length){
    stream.Position=pos*2;
    string text=Encoding.Unicode.GetString(bytes,0,stream.Read(bytes,0,bytes.Length));
    if(find==""||text.IndexOf(find,StringComparison.OrdinalIgnoreCase)>=0)return Encode(new{offset=pos,next=pos+text.Length,characters=stream.Length/2,text});
    pos+=12000-find.Length;
   }
   return "End of text or no match";
  }
 }
}
