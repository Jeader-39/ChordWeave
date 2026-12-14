using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text;
using Map=System.Collections.Generic.Dictionary<string,object>;
partial class ChordWeave {
 static string SkillStore{get{return Path.Combine(Path.GetDirectoryName(db),"skill-library.json");}}
 static string SkillBase{get{return Environment.GetEnvironmentVariable("CHORDWEAVE_SKILLS")??@"D:\AI\Skills-Repo";}}
 static readonly object skillGate=new object();
 static readonly Dictionary<string,string> skillSources=new Dictionary<string,string>();
 static Dictionary<string,Map> SavedSkills(){
  if(!File.Exists(SkillStore))return new Dictionary<string,Map>(StringComparer.OrdinalIgnoreCase);
  return new Dictionary<string,Map>(Json().Deserialize<Dictionary<string,Map>>(File.ReadAllText(SkillStore)),StringComparer.OrdinalIgnoreCase);
 }
 static string SkillBody(string path){
  var file=new FileInfo(path);
  if(!file.Exists||file.Length>150000||(file.Attributes&FileAttributes.ReparsePoint)!=0)return "";
  string body=File.ReadAllText(path,new UTF8Encoding(false,true));
  return String.IsNullOrWhiteSpace(body)||body.Contains('\0')?"":body;
 }
 static object ScanSkills(IEnumerable<string> roots){
  lock(skillGate){
   skillSources.Clear();
   var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
   var results=new List<object>();int count=0;
   Action<string,int> walk=null;
   walk=(dir,depth)=>{
    if(depth>4||count>=2400||results.Count>=500||!seen.Add(dir))return;
    count++;
    try{
     if(!Directory.Exists(dir)||(File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)return;
     var f=Path.Combine(dir,"SKILL.md");
     if(File.Exists(f)){
      string body=SkillBody(f);
      if(body!=""){
       string token=Guid.NewGuid().ToString("N");skillSources[token]=f;
       results.Add(new{token,name=Path.GetFileName(dir),path=f,preview=body.Substring(0,Math.Min(400,body.Length))});
      }
      return;
     }
     foreach(string sub in Directory.EnumerateDirectories(dir)){
      if(count>=2400||results.Count>=500)break;
      if(!new[]{".git","node_modules",".venv","__pycache__"}.Contains(Path.GetFileName(sub)))walk(sub,depth+1);
     }
    }catch(IOException){}catch(UnauthorizedAccessException){}catch(DecoderFallbackException){}
   };
   foreach(string root in roots)walk(root.TrimEnd('\\','/').Length==2?root:root.TrimEnd('\\','/'),0);
   return new{items=results,limited=count>=2400||results.Count>=500};
  }
 }
 static IEnumerable<string> SkillRoots(){
  yield return Path.Combine(SkillBase,"skills");
  var home=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
  foreach(string name in new[]{".agents",".codex",".claude",".gemini",".cursor",".kimi",".antigravity",".codeium\\windsurf",".gemini\\antigravity",".config\\opencode"})
   yield return Path.Combine(home,name,"skills");
 }
 static object Library(){
  lock(skillGate){
   var items=SavedSkills();string root=SkillBase;
   var deps=new Dictionary<string,string[]>();
   try{deps=Json().Deserialize<Dictionary<string,string[]>>(Encode(Decode(File.ReadAllText(Path.Combine(root,".provenance","dependencies.json")))["Skills"]))??deps;}catch{}
   try{
    foreach(var dir in Directory.EnumerateDirectories(Path.Combine(root,"skills"))){
     string name=Path.GetFileName(dir);
     if(items.ContainsKey(name))continue;
     try{
      CheckDir(dir);string body=SkillBody(Path.Combine(dir,"SKILL.md"));
      if(body!="")items[name]=new Map{{"name",name},{"body",body},{"deps",deps.ContainsKey(name)?deps[name]:null}};
     }catch(IOException){}catch(UnauthorizedAccessException){}catch(DecoderFallbackException){}
    }
   }catch(IOException){}catch(UnauthorizedAccessException){}
   return new{root,items=items.Values.Where(v=>Str(v,"body")!="").OrderBy(v=>Str(v,"name")).ToArray()};
  }
 }
 static object ChangeSkills(Map q){
  lock(skillGate){
   var saved=SavedSkills();string remove=Str(q,"remove");
   if(remove!="")saved[remove]=new Map{{"hidden",true}};
   else{
    var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var approvals=new HashSet<string>(Rows(q,"overwrite").OfType<string>(),StringComparer.Ordinal);
    foreach(string token in Rows(q,"tokens").Cast<string>()){
     string path;
     if(!skillSources.TryGetValue(token,out path))throw new IOException("Scan again");
     string name=Path.GetFileName(Path.GetDirectoryName(path)),body=SkillBody(path);
     if(name==""||body==""||!names.Add(name))throw new IOException(Lang("技能同名或文件不可读，请检查选择。","Duplicate name or unreadable skill."));
     Map prior;
     bool exists=saved.TryGetValue(name,out prior)?Str(prior,"body")!="":File.Exists(Path.Combine(SkillBase,"skills",name,"SKILL.md"));
     if(exists&&!approvals.Contains(token))throw new IOException(Lang("已有同名技能，请重新选择是否覆盖。","Skill already exists. Review the overwrite choice."));
     saved[name]=new Map{{"name",name},{"body",body},{"imported",true}};
    }
   }
   var json=Encode(saved);
   if(Encoding.UTF8.GetByteCount(json)>8000000)throw new IOException(Lang("技能副本总量超过 8 MB","Skill copies exceed 8 MB"));
   File.WriteAllText(SkillStore+".tmp",json,new UTF8Encoding(false));
   if(File.Exists(SkillStore))File.Replace(SkillStore+".tmp",SkillStore,null);else File.Move(SkillStore+".tmp",SkillStore);
   skillSources.Clear();return Library();
  }
 }
}
