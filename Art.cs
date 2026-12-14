using System;
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave {
 sealed class Art {
  public string accent,ink,paper,font,layout,tint,contrast;
  public bool flexible;
  static string Hex(Map m,string k,string fallback){
   var s=Str(m,k).TrimStart('#');
   return Regex.IsMatch(s,@"\A[0-9a-fA-F]{6}\z")?s.ToUpperInvariant():fallback;
  }
  public static Color Paint(string c){return Color.FromArgb(Convert.ToInt32(c.Substring(0,2),16),Convert.ToInt32(c.Substring(2,2),16),Convert.ToInt32(c.Substring(4,2),16));}
  static double Light(string s){
   var c=Paint(s);
   Func<double,double> f=x=>x<=10?x/3294.6:Math.Pow((x/255+.055)/1.055,2.4);
   return .2126*f(c.R)+.7152*f(c.G)+.0722*f(c.B);
  }
  public Art(Map input){
   var m=input.ContainsKey("design")?input["design"] as Map:null;
   accent=Hex(m,"accent","3156B8");ink=Hex(m,"ink","1C2638");paper=Hex(m,"paper","FFFFFF");
   contrast=Light(accent)>.179?"101010":"FFFFFF";
   var a=Paint(accent);var p=Paint(paper);
   tint=String.Format("{0:X2}{1:X2}{2:X2}",(a.R+7*p.R)/8,(a.G+7*p.G)/8,(a.B+7*p.B)/8);
   font=Str(m,"font");
   if(!Regex.IsMatch(font,@"\A[\p{L}\p{N} ._-]{1,50}\z"))font="Microsoft YaHei";
   layout=Str(m,"layout");if(!ValidLayout(layout))layout="classic";
   flexible=Str(m,"flexible")=="True";
  }
  public static bool ValidLayout(string l){return l=="classic"||l=="split"||l=="center";}
  public void Word(XDocument doc){
   XNamespace w=doc.Root.Name.Namespace;
   int index=0;
   foreach(var para in doc.Descendants(w+"p")){
    bool title=index++==0,heading=!title&&para.Descendants(w+"pStyle").Any();
    var pp=new XElement(w+"pPr");
    if(title||heading){
     pp.Add(new XElement(w+"pStyle",new XAttribute(w+"val",title?"Title":"Heading1")));
     pp.Add(new XElement(w+"keepNext"));
    }
    bool block=title&&layout=="split";
    pp.Add(new XElement(w+"pBdr",new XElement(w+"bottom",new XAttribute(w+"val",title&&layout=="classic"?"single":"nil"),new XAttribute(w+"sz",12),new XAttribute(w+"space",9),new XAttribute(w+"color",accent))));
    pp.Add(new XElement(w+"shd",new XAttribute(w+"val","clear"),new XAttribute(w+"fill",block?accent:heading&&layout=="split"?tint:paper)));
    pp.Add(new XElement(w+"spacing",new XAttribute(w+"before",heading?260:0),new XAttribute(w+"after",title?380:120),new XAttribute(w+"line",layout=="center"?420:350),new XAttribute(w+"lineRule","auto")));
    pp.Add(new XElement(w+"jc",new XAttribute(w+"val",layout=="center"&&(heading||title)?"center":"left")));
    para.Elements(w+"pPr").Remove();para.AddFirst(pp);
    foreach(var r in para.Elements(w+"r")){
     var rp=new XElement(w+"rPr",new XElement(w+"rFonts",new[]{"ascii","hAnsi","eastAsia","cs"}.Select(k=>new XAttribute(w+k,font))));
     if(title||heading)rp.Add(new XElement(w+"b"));
     rp.Add(new XElement(w+"color",new XAttribute(w+"val",block?contrast:heading||title?accent:ink)),new XElement(w+"sz",new XAttribute(w+"val",title?54:heading?32:23)));
     r.Elements(w+"rPr").Remove();r.AddFirst(rp);
    }
   }
   doc.Root.Elements(w+"background").Remove();
   doc.Root.AddFirst(new XElement(w+"background",new XAttribute(w+"color",paper)));
  }
  public void Sheet(XDocument doc){
   var x=doc.Root.Name.Namespace;
   var fonts=doc.Root.Element(x+"fonts").Elements().ToArray();
   for(int i=0;i<2;i++){
    fonts[i].RemoveNodes();
    fonts[i].Add(new XElement(x+"name",new XAttribute("val",font)),new XElement(x+"sz",new XAttribute("val",11+i)),new XElement(x+"color",new XAttribute("rgb","FF"+(i==0?ink:contrast))));
    if(i==1)fonts[i].Add(new XElement(x+"b"));
   }
   var fills=doc.Root.Element(x+"fills");fills.Elements().Last().Remove();
   foreach(var c in new[]{accent,paper,tint})fills.Add(new XElement(x+"fill",new XElement(x+"patternFill",new XAttribute("patternType","solid"),new XElement(x+"fgColor",new XAttribute("rgb","FF"+c)))));
   fills.SetAttributeValue("count",5);
   var formats=doc.Root.Element(x+"cellXfs");
   formats.Elements().First().SetAttributeValue("fillId",3);
   var alt=new XElement(formats.Elements().First());alt.SetAttributeValue("fillId",4);formats.Add(alt);formats.SetAttributeValue("count",3);
   foreach(var fmt in formats.Elements()){
    fmt.SetAttributeValue("applyFill",1);fmt.SetAttributeValue("applyFont",1);fmt.SetAttributeValue("applyAlignment",1);
    fmt.Add(new XElement(x+"alignment",new XAttribute("vertical","center"),new XAttribute("horizontal",layout=="center"?"center":"general"),new XAttribute("wrapText",1)));
   }
  }
  public void Slide(XDocument doc,Map slide){
   XNamespace p=doc.Root.Name.Namespace,a=doc.Root.GetNamespaceOfPrefix("a");
   var shapes=doc.Descendants(p+"sp").ToArray();
   string l=flexible&&ValidLayout(Str(slide,"layout"))?Str(slide,"layout"):layout;
   bool split=l=="split",center=l=="center";
   doc.Root.Element(p+"cSld").AddFirst(new XElement(p+"bg",new XElement(p+"bgPr",new XElement(a+"solidFill",new XElement(a+"srgbClr",new XAttribute("val",paper))),new XElement(a+"effectLst"))));
   Action<int,double,double,double,double> pos=(i,x,y,w,h)=>{
    var t=shapes[i].Descendants(a+"xfrm").First();
    var off=t.Element(a+"off");var ext=t.Element(a+"ext");
    off.SetAttributeValue("x",(int)(914400*x));off.SetAttributeValue("y",(int)(914400*y));
    ext.SetAttributeValue("cx",(int)(914400*w));ext.SetAttributeValue("cy",(int)(914400*h));
   };
   if(split){
    pos(0,0,0,4.85,7.5);pos(1,.54,.8,1,.055);pos(2,.46,1.1,3.95,5.7);pos(3,5.43,.76,7.25,5.8);
   }else if(center){
    pos(0,5.98,.66,1.35,.075);pos(1,4.8,2.58,3.7,.024);pos(2,.8,.92,11.73,1.42);pos(3,1.1,2.93,11.13,3.66);
   }
   shapes[0].Descendants(a+"srgbClr").First().SetAttributeValue("val",accent);
   shapes[1].Descendants(a+"srgbClr").First().SetAttributeValue("val",split?contrast:accent);
   for(int i=2;i<=4;i++){
    var run=shapes[i].Descendants(a+"rPr").First();
    run.Descendants(a+"srgbClr").First().SetAttributeValue("val",i==2?(split?contrast:accent):ink);
    run.Element(a+"latin").SetAttributeValue("typeface",font);
    run.Add(new XElement(a+"ea",new XAttribute("typeface",font)));
    if(i<4){
     var bp=shapes[i].Descendants(a+"bodyPr").First();
     bp.SetAttributeValue("anchor",split||i==2?"ctr":"t");bp.Add(new XElement(a+"normAutofit"));
     if(center)shapes[i].Descendants(a+"p").First().AddFirst(new XElement(a+"pPr",new XAttribute("algn","ctr")));
     if(i==3&&Str(slide,"text").Length>145)run.SetAttributeValue("sz",split||center?1400:1650);
    }
   }
  }
 }

 object ReferenceArt(){
  using(var dlg=new OpenFileDialog{Filter="PNG, JPEG, Word, Excel, PowerPoint|*.png;*.jpg;*.jpeg;*.docx;*.xlsx;*.pptx"}){
   if(dlg.ShowDialog(this)!=DialogResult.OK)return null;
   string f=dlg.FileName,ext=Path.GetExtension(f).ToLowerInvariant();
   if(new FileInfo(f).Length>20000000)throw new IOException("20 MB");
   var colors=new List<string>();string font="";
   if(new[]{".png",".jpg",".jpeg"}.Contains(ext)){
    using(var im=Image.FromFile(f))
    using(var mini=new Bitmap(im,64,64)){
     for(int x=0;x<64;x++)for(int y=0;y<64;y++){
      var c=mini.GetPixel(x,y);if(c.A<160)continue;
      colors.Add(String.Format("{0:X2}{1:X2}{2:X2}",c.R/12*12,c.G/12*12,c.B/12*12));
     }
    }
   }else{
    using(var stream=File.OpenRead(f))
    using(var zip=new ZipArchive(stream,ZipArchiveMode.Read)){
     foreach(var entry in zip.Entries.Where(x=>Regex.IsMatch(x.FullName,@"^(word/(document|styles)|xl/styles|ppt/slides/slide[0-9]+|(?:ppt|word|xl)/theme/theme1)\.xml$")).OrderBy(x=>x.FullName.Contains("theme")?1:0).Take(10)){
      if(entry.Length>3000000)continue;
      using(var input=entry.Open())
      using(var reader=XmlReader.Create(input,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=3000000})){
       while(reader.Read()){
        if(reader.NodeType!=XmlNodeType.Element)continue;
        string tag=reader.LocalName;
        if(!new[]{"color","fgColor","shd","srgbClr","rFonts","name","latin","ea","background"}.Contains(tag))continue;
        while(reader.MoveToNextAttribute()){
         var k=reader.LocalName;string v=reader.Value;
         if(font==""&&(k=="eastAsia"||k=="ascii"||k=="typeface"||tag=="name"&&k=="val")&&Regex.IsMatch(v,@"\A[\p{L}\p{N} ._-]{1,50}\z"))font=v;
         if(new[]{"val","fill","color","rgb"}.Contains(k)&&Regex.IsMatch(v,@"\A(?:[a-f0-9A-F]{2})?[a-f0-9A-F]{6}\z"))colors.Add(v.Substring(v.Length-6).ToUpperInvariant());
        }
        reader.MoveToElement();
       }
      }
     }
    }
   }
   return new{font,colors=colors.GroupBy(c=>c).OrderByDescending(c=>c.Count()).Select(c=>"#"+c.Key).Take(24).ToArray()};
  }
 }
}
