using System;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Text.RegularExpressions;
partial class ChordWeave {
 static string DocumentText(string file){
  string ext=Path.GetExtension(file).ToLowerInvariant();
  if(!new[]{".docx",".pptx",".xlsx"}.Contains(ext))throw new IOException(Lang("仅支持 docx、pptx、xlsx。","Use DOCX, PPTX or XLSX."));
  return OfficeText(File.OpenRead(file),ext);
 }
 static string OfficeText(Stream source,string ext){
  var output=new StringBuilder();long total=0;
  using(var stream=source)
  using(var z=new ZipArchive(stream,ZipArchiveMode.Read)){
   Func<ZipArchiveEntry,XElement> read=e=>{
    total+=e.Length;if(total>128000000)throw new IOException("Office XML > 128 MB");
    using(var input=e.Open())using(var xml=XmlReader.Create(input,new XmlReaderSettings{XmlResolver=null,DtdProcessing=DtdProcessing.Prohibit,MaxCharactersInDocument=128000000}))return XElement.Load(xml);
   };
   var strings=z.GetEntry("xl/sharedStrings.xml");
   var pool=strings==null?new string[0]:read(strings).Elements().Where(x=>x.Name.LocalName=="si").Select(x=>x.Value).ToArray();
   string pattern=ext==".docx"?@"^word/document\.xml$":ext==".pptx"?@"^ppt/slides/slide(\d+)\.xml$":@"^xl/worksheets/sheet(\d+)\.xml$";
   foreach(var e in z.Entries.Where(x=>Regex.IsMatch(x.FullName,pattern)).OrderBy(x=>x.FullName.Length).ThenBy(x=>x.FullName)){
    var root=read(e);
    if(ext!=".docx")output.AppendLine(Path.GetFileNameWithoutExtension(e.Name));
    if(ext==".xlsx"){
     foreach(var row in root.Descendants().Where(x=>x.Name.LocalName=="row")){
      foreach(var cell in row.Elements().Where(c=>c.Name.LocalName=="c")){
       var v=cell.Elements().FirstOrDefault(x=>x.Name.LocalName=="v"||x.Name.LocalName=="is");
       if(v==null)continue;
       int i;var val=v.Value;
       if((string)cell.Attribute("t")=="s"&&Int32.TryParse(val,out i)&&i>=0&&i<pool.Length)val=pool[i];
       output.Append((string)cell.Attribute("r")+"="+val+"\t");
       if(output.Length>8000000)throw new IOException("Office text > 8M");
      }
      output.AppendLine();
     }
    }else foreach(var para in root.Descendants().Where(x=>x.Name.LocalName=="p"))
     output.AppendLine(String.Concat(para.Descendants().Where(x=>x.Name.LocalName=="t").Select(t=>t.Value)));
   }
  }
  if(output.Length>8000000||output.ToString().Trim()=="")throw new IOException(Lang("内容为空或文字过长","Empty or too much text"));
  return output.ToString();
 }
 static object DropContext(string[] paths){
  if(paths.Length==0)throw new IOException("No files");
  var docs=new List<object>();var roots=new List<string>();int size=0;
  foreach(var path in paths){
   if(!Regex.IsMatch(path,@"^[A-Za-z]:\\")||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException(Lang("请拖入本地文件","Use local files"));
   if(Directory.Exists(path))roots.Add(path);
   else if(Path.GetFileName(path).Equals("SKILL.md",StringComparison.OrdinalIgnoreCase))roots.Add(Path.GetDirectoryName(path));
   else{string text=DocumentText(path);size+=text.Length;if(size>8000000)throw new IOException("Office batch > 8M characters");docs.Add(new{name=Path.GetFileName(path),text});}
  }
  return new{docs,scan=roots.Count>0?ScanSkills(roots):null};
 }
}
