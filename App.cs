using System;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Threading;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Map=System.Collections.Generic.Dictionary<string,object>;
[assembly:AssemblyTitle("和弦 ChordWeave")]
[assembly:AssemblyVersion("0.7.2.0")]
partial class ChordWeave {
 static string db;
 static object gate=new object();
 
 
 static JavaScriptSerializer Json(){return new JavaScriptSerializer{MaxJsonLength=24000000};}
 static string Read(){return File.Exists(db)?File.ReadAllText(db):"{\"rev\":0,\"mem\":[],\"runs\":[]}";}
 static object Save(Map m){
  lock(gate){
   int rev=(int)Json().Deserialize<Map>(Read())["rev"];
   if((int)m["rev"]!=rev)throw new Exception(Lang("记录已更新，请刷新页面。","The workspace changed. Reopen ChordWeave."));
   m["rev"]=rev+1;
   string data=Json().Serialize(m);
   if(Encoding.UTF8.GetByteCount(data)>20000000)throw new Exception(Lang("记录过大，请先导出并清理历史。","Export and clear old records to free space first."));
   File.WriteAllText(db+".tmp",data,new UTF8Encoding(false));
   if(File.Exists(db))File.Replace(db+".tmp",db,null);else File.Move(db+".tmp",db);
   return new{rev=rev+1};
  }
 }
 static object Library(){
  string root=Environment.GetEnvironmentVariable("CHORDWEAVE_SKILLS")??@"D:\AI\Skills-Repo";
  string folder=Path.Combine(root,"skills");
  var items=new List<object>();var deps=new Dictionary<string,string[]>();
  try{deps=Json().Deserialize<Dictionary<string,string[]>>(Json().Serialize(Json().Deserialize<Map>(File.ReadAllText(Path.Combine(root,".provenance","dependencies.json")))["Skills"]))??deps;}catch{}
  if(Directory.Exists(folder))foreach(var dir in Directory.GetDirectories(folder)){
   var f=new FileInfo(Path.Combine(dir,"SKILL.md"));string name=Path.GetFileName(dir);
   try{if(f.Exists&&f.Length<=150000)items.Add(new{name,body=File.ReadAllText(f.FullName),deps=deps.ContainsKey(name)?deps[name]:null});}catch(IOException){}catch(UnauthorizedAccessException){}
  }
  return new{root,items};
 }
}