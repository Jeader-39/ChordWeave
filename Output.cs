using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Windows.Forms;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave {
 static string PathSetting {get{return Path.Combine(Path.GetDirectoryName(db),"output-folder.txt");}}
 static string ReadOutput(){
  try{return File.ReadAllText(PathSetting,Encoding.UTF8);}catch(IOException){return "";}catch(UnauthorizedAccessException){return "";}
 }
 static string CheckOutput(string path){
  if(String.IsNullOrWhiteSpace(path))throw new IOException(Lang("请先选择产出位置后才可运行。","Choose an output folder before running."));
  try{
   if(!Path.IsPathRooted(path)||!Directory.Exists(path))throw new IOException();
   var full=Path.GetFullPath(path);
   CheckDir(full);
   using(var test=new FileStream(Path.Combine(full,".chordweave-"+Guid.NewGuid().ToString("N")+".tmp"),FileMode.CreateNew,FileAccess.Write,FileShare.None,4096,FileOptions.DeleteOnClose)){test.WriteByte(1);test.Flush();}
   return full;
  }catch(Exception){throw new IOException(Lang("产出位置不可用或无法写入，请重新选择文件夹。","Output folder unavailable or not writable. Choose another folder."));}
 }
 static string StoreOutput(string path){
  string full=CheckOutput(path);
  lock(gate){
   File.WriteAllText(PathSetting+".new",full,new UTF8Encoding(false));
   if(File.Exists(PathSetting))File.Replace(PathSetting+".new",PathSetting,null);else File.Move(PathSetting+".new",PathSetting);
  }
  return full;
 }
 string PickOutput(){
  using(var dlg=new FolderBrowserDialog()){
   dlg.Description=Lang("选择产出位置。文件会直接保存到这里，建议选用专用文件夹。","Select a dedicated folder. Outputs are written directly here.");
   dlg.ShowNewFolderButton=true;
   var old=ReadOutput();if(Directory.Exists(old))dlg.SelectedPath=old;
   if(dlg.ShowDialog(this)!=DialogResult.OK)return null;
   return StoreOutput(dlg.SelectedPath);
  }
 }
 static string HistoryDir(Map q){
  var id=Str(q,"task");
  Guid key;if(!Guid.TryParseExact(id,"D",out key))throw new IOException("Invalid task");
  lock(gate){
   var data=(Map)Json().DeserializeObject(Read());
   var r=Rows(data,"runs").OfType<Map>().FirstOrDefault(x=>Str(x,"id")==id);
   if(r==null)throw new IOException(Lang("未找到任务","Task not found"));
   var n=Str(q,"previous");
   if(n!=""){
    int index;if(!Int32.TryParse(n,out index)||index<0)throw new IOException();
    r=Rows(r,"earlierFiles").OfType<Map>().ElementAt(index);
   }
   var path=Str(r,"outputDir");
   if(path=="")return TaskDir(id);
   CheckDir(path);return path;
  }
 }
 sealed class OutputRun:IDisposable{
  public readonly string Id,Dir;
  readonly FileSystemWatcher watcher;
  readonly HashSet<string> changes=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  public bool overflow;
  public OutputRun(string id,string dir){
   Id=id;Dir=dir;
   watcher=new FileSystemWatcher(dir){IncludeSubdirectories=true,NotifyFilter=NotifyFilters.FileName|NotifyFilters.LastWrite|NotifyFilters.Size};
   watcher.Created+=Changed;watcher.Changed+=Changed;watcher.Renamed+=(s,e)=>Mark(e.FullPath);
   watcher.Error+=(s,e)=>overflow=true;
   watcher.EnableRaisingEvents=true;
  }
  void Changed(object s,FileSystemEventArgs e){Mark(e.FullPath);}
  public void Mark(string path){lock(changes){if(changes.Count<3000||path.EndsWith(".md",StringComparison.OrdinalIgnoreCase))changes.Add(path);else overflow=true;}}
  public object Finish(){
   var files=new List<object>();
   string prefix=Dir.TrimEnd('\\','/')+"\\";
   string[] paths;lock(changes)paths=changes.ToArray();
   foreach(var path in paths.OrderByDescending(x=>Path.GetFileName(x).StartsWith("Review-"))){
    if(files.Count>=150){overflow=true;break;}
    try{
     if(!path.StartsWith(prefix,StringComparison.OrdinalIgnoreCase)||!File.Exists(path))continue;
     string name=path.Substring(prefix.Length),part=Dir;bool skip=false;
     foreach(var s in name.Split('\\','/')){
      part=Path.Combine(part,s);
      if(s.StartsWith(".")||s=="node_modules"||(File.GetAttributes(part)&(FileAttributes.ReparsePoint|FileAttributes.Hidden))!=0){skip=true;break;}
     }
     if(skip)continue;
     var size=new FileInfo(path).Length;
     files.Add(new{name,size,image=size<4000000&&new[]{".png",".jpg",".jpeg",".webp",".gif"}.Contains(Path.GetExtension(name).ToLowerInvariant())});
    }catch(IOException){}catch(UnauthorizedAccessException){}
   }
   return new{files,overflow};
  }
  public void Dispose(){watcher.Dispose();}
 }
 static OutputRun outputRun;
 static string BeginOutput(Map q){
  string id=Str(q,"task");Guid key;if(!Guid.TryParseExact(id,"D",out key))throw new IOException("Invalid task");
  lock(gate){
   if(outputRun!=null)throw new IOException(Lang("已有任务运行中","A task is running"));
   var path=CheckOutput(ReadOutput());
   if(path!=Str(q,"expected"))throw new IOException(Lang("产出位置已改变，请重新确认。","Output folder changed. Confirm again."));
   outputRun=new OutputRun(id,path);
   return path;
  }
 }
 static OutputRun RunFor(Map q){
  var run=outputRun;
  if(run==null||run.Id!=Str(q,"task")||!Directory.Exists(run.Dir))throw new IOException(Lang("请先选择可用的产出位置。","Select a valid output folder first."));
  CheckDir(run.Dir);return run;
 }
 static object EndOutput(Map q){
  lock(gate){
   if(outputRun==null||outputRun.Id!=Str(q,"task"))throw new IOException("Unknown task");
   var run=outputRun;outputRun=null;
   using(run){return run.Finish();}
  }
 }
}
