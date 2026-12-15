using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Map=System.Collections.Generic.Dictionary<string,object>;
partial class ChordWeave{
 static byte[] BoundedRead(Stream s,int max){
  using(var ms=new MemoryStream()){
   var b=new byte[65536];int n;
   while((n=s.Read(b,0,b.Length))>0){if(ms.Length+n>max)throw new IOException("Preview limit");ms.Write(b,0,n);}
   return ms.ToArray();
  }
 }
 static byte[] PreviewCommand(string exe,string args,int max,int timeout){
  var start=new ProcessStartInfo(exe,args){WorkingDirectory=Path.GetDirectoryName(exe),UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true};
  using(var p=Process.Start(start)){
   try{
    p.StandardInput.Close();p.BeginErrorReadLine();
    var read=Task.Run(()=>BoundedRead(p.StandardOutput.BaseStream,max));
    if(Task.WhenAny(read,Task.Delay(timeout)).GetAwaiter().GetResult()!=read)throw new IOException("Preview timeout");
    var result=read.GetAwaiter().GetResult();
    if(!p.WaitForExit(1200)||p.ExitCode!=0)throw new IOException("Preview failed");
    return result;
   }finally{try{if(!p.HasExited)p.Kill();}catch{}}
  }
 }
 static bool EligibleEntry(string path){
  return path.Length>0&&path.Length<512&&!Regex.IsMatch(path,@"[:\\*?""\[\]\x00-\x1F]")&&path.Split('/').All(s=>s.Length>0&&s!=".."&&!s.StartsWith(".")&&!Regex.IsMatch(s,@"(?i)^(node_modules|__pycache__|id_rsa|id_ed25519|credentials|secrets?(\..*)?|.*\.(key|pem|pfx|p12|dpapi|exe|cmd|bat|scr|lnk|msi|dll))$"));
 }
 static object Archive84(string file){
  var docs=new List<object>();int skipped=0,left=12000000;
  var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  Action<string,byte[]> add=(name,data)=>{
   left-=data.Length;
   if(Regex.IsMatch(name,@"(?i)\.(docx|xlsx|pptx)$")){
    string text=OfficeText(new MemoryStream(data),Path.GetExtension(name).ToLowerInvariant());
    if(text.Length*3>left)throw new IOException("Office preview limit");
    left-=text.Length*3;docs.Add(new{name,text});return;
   }
   docs.Add(new{name,data=Convert.ToBase64String(data)});
  };
  if(file.EndsWith(".zip",StringComparison.OrdinalIgnoreCase)){
   using(var z=ZipFile.OpenRead(file)){
    foreach(var entry in z.Entries){
     string name=entry.FullName.Replace('\\','/');
     if(name.EndsWith("/"))continue;
     if(!EligibleEntry(name)||!names.Add(name)||entry.Length>left||docs.Count>=512||((entry.ExternalAttributes>>16)&61440)==40960){skipped++;continue;}
     try{using(var stream=entry.Open())add(name,BoundedRead(stream,left));}catch{skipped++;}
    }
   }
  }else if(Regex.IsMatch(file,@"(?i)(?<!\.tar)\.gz$")){
   using(var input=File.OpenRead(file))using(var gz=new GZipStream(input,CompressionMode.Decompress)){
    var name=Path.GetFileNameWithoutExtension(file);
    if(EligibleEntry(name))add(name,BoundedRead(gz,left));else skipped++;
   }
  }else{
   var exe=Path.Combine(Environment.SystemDirectory,"tar.exe");
   var list=Encoding.UTF8.GetString(PreviewCommand(exe,"-tf \""+file+"\"",1000000,12000));
   var timer=Stopwatch.StartNew();
   foreach(var raw in list.Split('\n')){
    var item=raw.TrimEnd('\r');if(item==""||item.EndsWith("/"))continue;
    var name=item.StartsWith("./")?item.Substring(2):item;
    if(!EligibleEntry(name)||!names.Add(name)||docs.Count>=100||left==0||timer.ElapsedMilliseconds>18000){skipped++;continue;}
    try{add(name,PreviewCommand(exe,"-xOf \""+file+"\" -- \""+item+"\"",left,5000));}catch{skipped++;}
   }
  }
  return new{docs,skipped};
 }
 static object Preview84(string path){
  if(!Regex.IsMatch(path,@"^[A-Za-z]:\\")||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException("Local files only");
  if(path.EndsWith(".pdf",StringComparison.OrdinalIgnoreCase)){
   var py=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"PyManager","python.exe");
   if(!File.Exists(py))return new{text=""};
   string script="import sys,fitz;d=fitz.open(sys.argv[1]);[sys.stdout.buffer.write((page.get_text()+'\\n').encode('utf-8')) for page in d]";
   var data=PreviewCommand(py,"-I -c \""+script+"\" \""+path+"\"",8000000,20000);
   return new{text=Encoding.UTF8.GetString(data)};
  }
  if(!Regex.IsMatch(path,@"(?i)\.(zip|tar|gz|tgz|txz|tbz2|tar\.xz|tar\.bz2|tar\.zst|7z|rar)$"))throw new IOException("Archive format");
  return Archive84(path);
 }
 static object Original84(Map q){
  var run=RunFor(q);var name=Str(q,"name");
  if(!Regex.IsMatch(name,@"\A[a-f0-9-]{36}\.[a-z0-9]{1,12}\z"))throw new IOException("Attachment ID");
  var dir=Path.Combine(run.Dir,".cw-input-"+run.Id);
  CheckDir(dir);Directory.CreateDirectory(dir);CheckDir(dir);
  string file=Path.Combine(dir,name);
  long offset=Convert.ToInt64(q["offset"]);
  if(offset>0&&(File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)throw new IOException("Invalid file");
  using(var dest=new FileStream(file,offset==0?FileMode.CreateNew:FileMode.Open,FileAccess.Write,FileShare.None)){
   if(dest.Length!=offset)throw new IOException("Attachment changed");
   dest.Position=offset;var bytes=Convert.FromBase64String(Str(q,"data"));dest.Write(bytes,0,bytes.Length);
  }
  return true;
 }
}
