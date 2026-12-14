using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave {
 static string Required(Map obj,string field,int max){
  var val=Str(obj,field).Trim();
  if(val.Length==0||val.Length>max)throw new IOException("Invalid "+field);
  return val;
 }
 static string Office(string tool,Map input){
  var art=new Art(input);
  bool doc=tool=="word_create",sheet=tool=="excel_create";
  string template=doc?"word":sheet?"sheet":"slides",ext=doc?".docx":sheet?".xlsx":".pptx";
  string name=template+"-"+Guid.NewGuid().ToString("N").Substring(0,10)+ext;
  using(var data=new MemoryStream()){
   using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(template))
   using(var src=new ZipArchive(stream,ZipArchiveMode.Read))
   using(var dst=new ZipArchive(data,ZipArchiveMode.Create,true)){
    foreach(var entry in src.Entries){
     using(var read=entry.Open()){
      string path=entry.FullName;
      if(doc&&path=="word/document.xml"){
       var xml=XDocument.Load(read);var w=xml.Root.Name.Namespace;
       var paras=xml.Descendants(w+"p").ToArray();
       paras[0].Descendants(w+"t").Single().Value=Required(input,"title",150);
       var sections=Rows(input,"sections").Cast<Map>().ToArray();
       if(sections.Length<1||sections.Length>80)throw new IOException("Expected 1–80 sections");
       foreach(var section in sections){
        var header=new XElement(paras[1]);header.Descendants(w+"t").Single().Value=Required(section,"heading",200);
        paras[1].AddBeforeSelf(header);
        foreach(var line in Required(section,"text",24000).Split('\n')){
         var para=new XElement(paras[2]);para.Descendants(w+"t").Single().Value=line.Trim();
         paras[1].AddBeforeSelf(para);
        }
       }
       paras[1].Remove();paras[2].Remove();art.Word(xml);
       using(var output=dst.CreateEntry(path).Open())xml.Save(output);
      }else if(sheet&&path=="xl/styles.xml"){
       var xml=XDocument.Load(read);art.Sheet(xml);
       using(var output=dst.CreateEntry(path).Open())xml.Save(output);
      }else if(sheet&&path=="xl/worksheets/sheet1.xml"){
       var xml=XDocument.Load(read);var x=xml.Root.Name.Namespace;
       var rows=Rows(input,"rows").Cast<object[]>().ToArray();
       if(rows.Length<1||rows.Length>1000||rows[0].Length<1||rows[0].Length>26||rows.Any(r=>r.Length!=rows[0].Length))throw new IOException("Expected a rectangular table, 1–26 columns and 1–1000 rows");
       var grid=xml.Root.Element(x+"sheetData");grid.RemoveNodes();
       var bounds="A1:"+(char)(64+rows[0].Length)+rows.Length;
       xml.Root.Element(x+"dimension").SetAttributeValue("ref",bounds);
       int i=0;
       foreach(var row in rows){
        var line=new XElement(x+"row",new XAttribute("r",++i));int j=0;
        foreach(var v in row){
         var c=new XElement(x+"c",new XAttribute("r",((char)(65+j++)).ToString()+i));
         if(i==1||art.layout=="split"&&j==1)c.SetAttributeValue("s",1);
         else if(i%2==0)c.SetAttributeValue("s",2);
         if(i>1&&(v is int||v is long||v is decimal||v is double))c.Add(new XElement(x+"v",v));
         else{c.SetAttributeValue("t","inlineStr");c.Add(new XElement(x+"is",new XElement(x+"t",Convert.ToString(v))));}
         line.Add(c);
        }
        line.SetAttributeValue("ht",i==1?32:Math.Min(400,Math.Max(24,18*row.Max(v=>1+Convert.ToString(v).Length/13))));line.SetAttributeValue("customHeight",1);
        grid.Add(line);
       }
       grid.AddAfterSelf(new XElement(x+"autoFilter",new XAttribute("ref",bounds)));
       using(var output=dst.CreateEntry(path).Open())xml.Save(output);
      }else if(!doc&&!sheet&&new[]{"ppt/slides/slide1.xml","ppt/slides/_rels/slide1.xml.rels","ppt/presentation.xml","ppt/_rels/presentation.xml.rels","[Content_Types].xml"}.Contains(path)){
       var slides=Rows(input,"slides").Cast<Map>().ToArray();
       if(slides.Length<1||slides.Length>30)throw new IOException("Expected 1–30 slides");
       var xml=XDocument.Load(read);
       if(path.StartsWith("ppt/slides/")){
        int i=0;
        foreach(var slide in slides){
         var clone=new XDocument(xml);i++;
         if(!path.EndsWith(".rels")&&Rows(slide,"elements").Length>0)Compose7(clone,slide,art,H7);
         else if(!path.EndsWith(".rels")){
         foreach(var node in clone.Descendants().Where(t=>t.Name.LocalName=="t")){
          switch(node.Value){
           case "CW_TITLE":node.Value=Required(slide,"title",46);if(node.Value.Length>25)node.Parent.Elements().First().SetAttributeValue("sz",2000);break;
           case "CW_BODY":node.Value=Required(slide,"text",260);if(node.Value.Length>180)node.Parent.Elements().First().SetAttributeValue("sz",1650);break;
           case "CW_NUM":node.Value=i+" / "+slides.Length;break;
          }
         }
         art.Slide(clone,slide);
         }
         using(var output=dst.CreateEntry(path.Replace("slide1.","slide"+i+".")).Open())clone.Save(output);
        }
       }else{
        var original=xml.Descendants().Single(el=>el.Name.LocalName=="sldId"||(string)el.Attribute("Target")=="slides/slide1.xml"||(string)el.Attribute("PartName")=="/ppt/slides/slide1.xml");
        for(int i=2;i<=slides.Length;i++){
         var copy=new XElement(original);
         if(copy.Name.LocalName=="sldId"){
          copy.SetAttributeValue("id",255+i);
          copy.Attributes().Single(a=>a.Name.NamespaceName!="").Value="cw"+i;
         }else if(copy.Attribute("Target")!=null){
          copy.SetAttributeValue("Id","cw"+i);copy.SetAttributeValue("Target","slides/slide"+i+".xml");
         }else copy.SetAttributeValue("PartName","/ppt/slides/slide"+i+".xml");
         original.Parent.Add(copy);
        }
        using(var output=dst.CreateEntry(path).Open())xml.Save(output);
       }
      }else using(var output=dst.CreateEntry(path).Open())read.CopyTo(output);
     }
    }
   }
   using(var file=new FileStream(name,FileMode.CreateNew,FileAccess.Write))data.WriteTo(file);
  }
  return name;
 }
}
