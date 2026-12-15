using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Drawing.Imaging;
using System.Xml;
using System.Xml.Linq;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave{
 static object ElementSpec(){
  var coord=new{type="number",minimum=0,maximum=100};
  var rgb=new{type="string",description="Hex #RRGGBB"};
  return new{type="array",minItems=1,maxItems=80,description="Free composition, bottom to top. x,y,width,height in percentages of full canvas. Specify all visible text as elements.",items=new{type="object",properties=new{
   kind=new{type="string",@enum=new[]{"text","rect","ellipse","roundRect","triangle","diamond"}},
   x=coord,y=coord,width=coord,height=coord,color=rgb,text=new{type="string"},font=new{type="string"},size=new{type="number",minimum=6,maximum=120,description="Points on a 960 point wide canvas"},bold=new{type="boolean"},align=new{type="string",@enum=new[]{"left","center","right"}}
  },required=new[]{"kind","x","y","width","height","color"}}};
 }
 static string ColorCode(string value,string fallback){
  return Regex.IsMatch(value??"",@"\A#?[0-9A-Fa-f]{6}\z")?value.TrimStart('#').ToUpperInvariant():fallback;
 }
 static double Number(Map m,string key,double fallback){
  double d;return Double.TryParse(Str(m,key),out d)&&!Double.IsNaN(d)&&!Double.IsInfinity(d)?d:fallback;
 }
 const int W7=12192000,H7=6858000;
 static readonly XNamespace P7="http://schemas.openxmlformats.org/presentationml/2006/main",A7="http://schemas.openxmlformats.org/drawingml/2006/main";
 static XElement Fill7(string color){return new XElement(A7+"solidFill",new XElement(A7+"srgbClr",new XAttribute("val",color)));}
 static void Compose7(XDocument doc,Map page,Art art,int height){
  XNamespace p=P7,a=A7;
  var tree=doc.Descendants(p+"spTree").First();
  tree.Elements(p+"sp").Remove();
  var parts=Rows(page,"elements");int id=2;
  if(parts.Length<1||parts.Length>80)throw new IOException("Expected 1–80 elements");
  tree.Parent.AddFirst(new XElement(p+"bg",new XElement(p+"bgPr",Fill7(ColorCode(Str(page,"background"),art.paper)),new XElement(a+"effectLst"))));
  foreach(Map el in parts){
   string kind=Str(el,"kind");bool text=kind=="text";
   if(!new[]{"text","rect","ellipse","triangle","diamond","roundRect"}.Contains(kind))throw new IOException("Unsupported element");
   var x=Number(el,"x",-1);var y=Number(el,"y",-1);var w=Number(el,"width",0);var h=Number(el,"height",0);
   if(x<0||y<0||w<.01||h<.01||x+w>100.001||y+h>100.001)throw new IOException("Element outside canvas: "+(id-1));
   var color=ColorCode(Str(el,"color"),text?art.ink:art.accent);
   var sp=new XElement(p+"sp",new XElement(p+"nvSpPr",new XElement(p+"cNvPr",new XAttribute("id",id),new XAttribute("name",kind+" "+id)),new XElement(p+"cNvSpPr",new XAttribute("txBox",text?1:0)),new XElement(p+"nvPr")),
    new XElement(p+"spPr",new XElement(a+"xfrm",new XElement(a+"off",new XAttribute("x",(int)(x*W7/100)),new XAttribute("y",(int)(y*height/100))),
     new XElement(a+"ext",new XAttribute("cx",(int)(w*W7/100)),new XAttribute("cy",(int)(h*height/100)))),
     new XElement(a+"prstGeom",new XAttribute("prst",text?"rect":kind),new XElement(a+"avLst")),
     text?new XElement(a+"noFill"):Fill7(color),new XElement(a+"ln",new XElement(a+"noFill"))));id++;
   if(text){
    string font=Str(el,"font"),align=Str(el,"align");
    if(!Regex.IsMatch(font,@"\A[\p{L}\p{N} ._-]{1,50}\z"))font=art.font;
    int size=(int)(Math.Max(6,Math.Min(120,Number(el,"size",22)))*100);
    var tx=new XElement(p+"txBody",new XElement(a+"bodyPr",new XAttribute("anchor","ctr"),new[]{"lIns","tIns","rIns","bIns"}.Select(k=>new XAttribute(k,0)),new XElement(a+"normAutofit")),new XElement(a+"lstStyle"));
    foreach(var line in Required(el,"text",3000).Replace("\r","").Split('\n'))
     tx.Add(new XElement(a+"p",new XElement(a+"pPr",new XAttribute("algn",align=="center"?"ctr":align=="right"?"r":"l")),
      new XElement(a+"r",new XElement(a+"rPr",new XAttribute("sz",size),new XAttribute("b",Str(el,"bold")=="True"?1:0),Fill7(color),
       new XElement(a+"latin",new XAttribute("typeface",font)),new XElement(a+"ea",new XAttribute("typeface",font))),new XElement(a+"t",line))));
    sp.Add(tx);
   }
   tree.Add(sp);
  }
 }
 static string Poster7(Map page){
  var doc=new XDocument(new XElement(P7+"sld",new XElement(P7+"cSld",new XElement(P7+"spTree"))));
  string shape=Str(page,"format");
  int height=shape=="portrait"?W7*5/4:shape=="square"?W7:H7;
  Compose7(doc,page,new Art(page),height);
  string file="Poster-"+Guid.NewGuid().ToString("N").Substring(0,10)+".png";
  using(var bmp=DrawSlide7(doc,W7,height,1600))
  using(var fs=new FileStream(file,FileMode.CreateNew,FileAccess.Write))bmp.Save(fs,ImageFormat.Png);
  return file;
 }
 static string Val7(XElement node,string attr,string alt=""){return node==null?alt:(string)node.Attribute(attr)??alt;}
 static int Int7(XElement node,string attr,int alt=0){int n;return int.TryParse(Val7(node,attr),out n)?n:alt;}
 static string RGB7(XElement el,string def){return el==null?def:ColorCode(Val7(el.Descendants(A7+"srgbClr").FirstOrDefault(),"val"),def);}
 static void PaintText7(Graphics g,RectangleF box,string content,string family,float size,bool bold,string color,string align,bool middle){
  if(String.IsNullOrEmpty(content)||box.Width<=1||box.Height<=1)return;
  using(var brush=new SolidBrush(Art.Paint(color)))
  using(var fmt=new StringFormat{Alignment=align=="ctr"?StringAlignment.Center:align=="r"?StringAlignment.Far:StringAlignment.Near,LineAlignment=middle?StringAlignment.Center:StringAlignment.Near}){
   size=Math.Min(240,Math.Max(7,size));
   for(int i=0;i<13;i++){
    using(var font=new Font(family,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel)){
     var measured=g.MeasureString(content,font,new SizeF(box.Width,8000),fmt);
     if(i<12&&size>8&&measured.Height>box.Height+1){size*=.92f;continue;}
     g.DrawString(content,font,brush,box,fmt);break;
    }
   }
  }
 }
 static Bitmap DrawSlide7(XDocument doc,int width,int height,int pixels){
  XNamespace p=P7,a=A7;
  float scale=(float)pixels/width;
  if(width<=0||height<=0||height*scale>3000||height*scale<50)throw new IOException("Invalid page size");
  var bmp=new Bitmap(pixels,(int)Math.Round(height*scale));
  using(var g=Graphics.FromImage(bmp)){
   g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
   g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
   g.Clear(Art.Paint(RGB7(doc.Descendants(p+"bg").FirstOrDefault(),"FFFFFF")));
   foreach(var shape in doc.Descendants(p+"sp").Take(180)){
    var sp=shape.Element(p+"spPr");if(sp==null)continue;
    var xf=sp.Element(a+"xfrm");if(xf==null)continue;
    var pos=xf.Element(a+"off");var ext=xf.Element(a+"ext");
    float x=Int7(pos,"x")*scale,y=Int7(pos,"y")*scale,w=Int7(ext,"cx")*scale,h=Int7(ext,"cy")*scale;
    if(w<=0||h<=0||w>6000||h>6000)continue;
    var box=new RectangleF(x,y,w,h);
    if(sp.Element(a+"solidFill")!=null)using(var b=new SolidBrush(Art.Paint(RGB7(sp,"EEEEEE")))){
     switch(Val7(sp.Element(a+"prstGeom"),"prst")){
      case "ellipse":g.FillEllipse(b,box);break;
      case "triangle":g.FillPolygon(b,new[]{new PointF(x+w/2,y),new PointF(x+w,y+h),new PointF(x,y+h)});break;
      case "diamond":g.FillPolygon(b,new[]{new PointF(x+w/2,y),new PointF(x+w,y+h/2),new PointF(x+w/2,y+h),new PointF(x,y+h/2)});break;
      case "roundRect":
       float d=Math.Min(w,h)/3;
       using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
        path.AddArc(x,y,d,d,180,90);path.AddArc(x+w-d,y,d,d,270,90);path.AddArc(x+w-d,y+h-d,d,d,0,90);path.AddArc(x,y+h-d,d,d,90,90);path.CloseFigure();g.FillPath(b,path);
       }break;
      default:g.FillRectangle(b,box);break;
     }
    }
    var rp=shape.Descendants(a+"rPr").FirstOrDefault();
    if(rp==null)continue;
    var text=String.Join("\n",shape.Descendants(a+"p").Select(par=>String.Concat(par.Descendants(a+"t").Select(t=>t.Value))));
    var bp=shape.Descendants(a+"bodyPr").FirstOrDefault();
    PaintText7(g,box,text,Val7(rp.Element(a+"latin"),"typeface","Microsoft YaHei"),Int7(rp,"sz",1600)*127*scale,Val7(rp,"b")=="1",RGB7(rp,"222222"),Val7(shape.Descendants(a+"pPr").FirstOrDefault(),"algn"),Val7(bp,"anchor")=="ctr");
   }
  }
  return bmp;
 }

 static XDocument PackageXML(ZipArchive z,string path){
  var e=z.GetEntry(path);
  if(e==null||e.Length>5000000)throw new IOException(Lang("不支持该文件结构","Unsupported file structure"));
  using(var s=e.Open())using(var r=XmlReader.Create(s,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=5000000}))return XDocument.Load(r);
 }
 static string PngData7(Bitmap b){
  using(var ms=new MemoryStream()){
   b.Save(ms,ImageFormat.Png);
   return "data:image/png;base64,"+Convert.ToBase64String(ms.ToArray());
  }
 }

 static object[] SlideObjects(XDocument doc,int width,int height){
  var result=new List<object>();int index=-1;
  foreach(var shape in doc.Descendants(P7+"sp").Take(180)){
   index++;
   var xf=shape.Descendants(A7+"xfrm").FirstOrDefault();
   if(xf==null||shape.Ancestors(P7+"grpSp").Any())continue;
   var pos=xf.Element(A7+"off");var size=xf.Element(A7+"ext");
   var rp=shape.Descendants(A7+"rPr").FirstOrDefault();
   var content=String.Join("\n",shape.Descendants(A7+"p").Select(x=>String.Concat(x.Descendants(A7+"t").Select(t=>t.Value))));
   if(content.Length>3000)continue;
   string kind=rp!=null?"text":Val7(shape.Descendants(A7+"prstGeom").FirstOrDefault(),"prst");
   var fill=rp??shape.Element(P7+"spPr");
   if(fill==null||fill.Element(A7+"solidFill")==null)continue;
   result.Add(new{index,kind,text=content,color="#"+RGB7(fill,"202020"),size=Int7(rp,"sz",2200)/100.0,
     x=100.0*Int7(pos,"x")/width,y=100.0*Int7(pos,"y")/height,width=100.0*Int7(size,"cx")/width,height=100.0*Int7(size,"cy")/height});
  }
  return result.ToArray();
 }
 static string RevisionHash(Stream fs){
  fs.Position=0;
  using(var hasher=System.Security.Cryptography.SHA256.Create())return Convert.ToBase64String(hasher.ComputeHash(fs));
 }
 static object AdjustSlide(Map q){
  string name=Str(q,"name");int page=Convert.ToInt32(q["page"]);
  if(!Regex.IsMatch(name,@"(?i)\A[^\\/:]+\.pptx\z")||page<0||page>=300)throw new IOException("Invalid file");
  var source=Path.Combine(HistoryDir(q),name);
  string dir=CheckOutput(ReadOutput());
  if(dir!=Str(q,"expected"))throw new IOException("Output folder changed");
  string location=Path.GetDirectoryName(source);
  if(location!=dir){
   if(!location.StartsWith(dir.TrimEnd('\\')+"\\",StringComparison.OrdinalIgnoreCase))throw new IOException("Output folder changed");
   CheckDir(Path.GetDirectoryName(location));dir=CheckOutput(location);
  }
  if(new FileInfo(source).Length>30000000||(File.GetAttributes(source)&FileAttributes.ReparsePoint)!=0)throw new IOException(Lang("文件或产出位置已改变","File or folder changed"));
  string path="ppt/slides/slide"+(page+1)+".xml";
  using(var data=new MemoryStream()){
   using(var fs=File.OpenRead(source)){
    if(RevisionHash(fs)!=Str(q,"digest"))throw new IOException(Lang("原稿有变化，请重新打开","Original changed. Reopen preview."));
    fs.Position=0;fs.CopyTo(data);
   }
   data.Position=0;
   using(var z=new ZipArchive(data,ZipArchiveMode.Update,true)){
    if(z.Entries.Count>2000||z.Entries.Sum(e=>e.Length)>60000000)throw new IOException("File size limit");
    var doc=PackageXML(z,path);var sz=PackageXML(z,"ppt/presentation.xml").Descendants(P7+"sldSz").First();
    var width=Int7(sz,"cx");var height=Int7(sz,"cy");
    var edits=Rows(q,"changes");
    if(edits.Length==0||edits.Length>180)throw new IOException("Invalid changes");
    foreach(Map el in edits){
     var shape=doc.Descendants(P7+"sp").ElementAt(Convert.ToInt32(el["index"]));
     var xf=shape.Descendants(A7+"xfrm").First();
     var pos=xf.Element(A7+"off");var ext=xf.Element(A7+"ext");
     var x=Number(el,"x",-1);var y=Number(el,"y",-1);var w=Number(el,"width",0);var h=Number(el,"height",0);
     if(x<0||y<0||w<=0||h<=0||x+w>100.02||y+h>100.02)throw new IOException(Lang("元素超出画布，请检查百分比","Element exceeds slide bounds"));
     pos.SetAttributeValue("x",(int)(width*x/100));pos.SetAttributeValue("y",(int)(height*y/100));
     ext.SetAttributeValue("cx",(int)(width*w/100));ext.SetAttributeValue("cy",(int)(height*h/100));
     var body=shape.Element(P7+"txBody");var rp=shape.Descendants(A7+"rPr").FirstOrDefault();
     (rp??shape.Element(P7+"spPr")).Element(A7+"solidFill").ReplaceWith(Fill7(ColorCode(Str(el,"color"),"202020")));
     if(rp!=null){
      rp.SetAttributeValue("sz",(int)(Math.Max(6,Math.Min(120,Number(el,"size",22)))*100));
      var par=body.Element(A7+"p");var style=par.Element(A7+"pPr");
      body.Elements(A7+"p").Remove();
      foreach(string line in Required(el,"text",3000).Replace("\r","").Split('\n'))
       body.Add(new XElement(A7+"p",style,new XElement(A7+"r",rp,new XElement(A7+"t",line))));
     }
    }
    z.GetEntry(path).Delete();
    using(var write=z.CreateEntry(path).Open())doc.Save(write);
   }
   string file="Edit-"+Guid.NewGuid().ToString("N").Substring(0,12)+".pptx";
   using(var output=new FileStream(Path.Combine(dir,file),FileMode.CreateNew,FileAccess.Write))data.WriteTo(output);
   return new{name=file,size=data.Length,image=false};
  }
 }


 static object PreviewPage(Map q){
  var dir=HistoryDir(q);var name=Str(q,"name");int page=Convert.ToInt32(q["page"]);
  if(page<0||page>=(Regex.IsMatch(name,@"(?i)\.(md|markdown)$")?800:300)||Path.IsPathRooted(name)||name.Contains(":")||!Regex.IsMatch(name,@"(?i)\.(docx|xlsx|pptx|md|markdown)$"))throw new IOException();
  foreach(var part in name.Split('\\','/')){
   if(part.TrimEnd('.',' ')==""||part.TrimEnd(' ','.')!=part)throw new IOException();
   dir=Path.Combine(dir,part);
   if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)!=0)throw new IOException();
  }
  if(new FileInfo(dir).Length>30000000)throw new IOException("30 MB");
  if(Regex.IsMatch(dir,@"(?i)\.(md|markdown)$")){
   var text=File.ReadAllText(dir,System.Text.Encoding.UTF8);
   const int size=40000;
   int offset=page*size;
   if(offset>text.Length)throw new IOException("Page unavailable");
   int end=Math.Min(offset+size,text.Length);
   if(offset>0&&Char.IsHighSurrogate(text[offset-1]))offset--;
   if(end>0&&Char.IsHighSurrogate(text[end-1]))end--;
   return new{text=text.Substring(offset,end-offset),total=Math.Max(1,(text.Length+size-1)/size)};
  }
  using(var fs=File.OpenRead(dir))using(var z=new ZipArchive(fs,ZipArchiveMode.Read)){
   string ext=Path.GetExtension(dir).ToLowerInvariant();
   if(ext==".pptx"){
    var size=PackageXML(z,"ppt/presentation.xml").Descendants(P7+"sldSz").First();
    var total=z.Entries.Count(e=>Regex.IsMatch(e.FullName,@"^ppt/slides/slide\d+\.xml$"));
    var xml=PackageXML(z,"ppt/slides/slide"+(page+1)+".xml");
    using(var bmp=DrawSlide7(xml,Int7(size,"cx"),Int7(size,"cy"),1280))return new{image=PngData7(bmp),total=Math.Min(total,300),digest=RevisionHash(fs),objects=SlideObjects(xml,Int7(size,"cx"),Int7(size,"cy")),text=String.Join("\n",xml.Descendants(A7+"t").Take(160).Select(e=>e.Value))};
   }
   bool word=ext==".docx";
   var document=PackageXML(z,word?"word/document.xml":"xl/worksheets/sheet1.xml");
   var ns=document.Root.Name.Namespace;
   var lines=new List<string>();var fontColors=new List<string>();var fills=new List<string>();var families=new List<string>();var sizes=new List<int>();
   if(word){
    foreach(var par in document.Descendants(ns+"p").Take(1500)){
     string s=String.Concat(par.Descendants(ns+"t").Select(e=>e.Value));
     var color=ColorCode((string)par.Descendants(ns+"color").Attributes(ns+"val").FirstOrDefault(),"202020");
     var fill=ColorCode((string)par.Descendants(ns+"shd").Attributes(ns+"fill").FirstOrDefault(),"FFFFFF");
     var family=(string)par.Descendants(ns+"rFonts").Attributes(ns+"ascii").FirstOrDefault()??"Microsoft YaHei";
     int sz;if(!int.TryParse((string)par.Descendants(ns+"sz").Attributes(ns+"val").FirstOrDefault(),out sz))sz=22;
     for(int start=0;start<s.Length&&lines.Count<3000;start+=34){lines.Add(s.Substring(start,Math.Min(34,s.Length-start)));fontColors.Add(color);fills.Add(fill);families.Add(family);sizes.Add(Math.Max(12,Math.Min(36,sz)));}
    }
   }else{
    var shared=z.GetEntry("xl/sharedStrings.xml")==null?new string[0]:PackageXML(z,"xl/sharedStrings.xml").Descendants(ns+"si").Select(s=>s.Value).ToArray();
    foreach(var row in document.Descendants(ns+"row").Take(1000)){
     lines.Add(String.Join("\t",row.Elements(ns+"c").Take(26).Select(c=>{
      int n;return Val7(c,"t")=="s"&&int.TryParse(c.Value,out n)&&n>=0&&n<shared.Length?shared[n]:c.Value.Replace("\t"," ");})));
    }
   }
   int per=word?18:15;
   using(var bmp=new Bitmap(1120,word?1350:930))
   using(var g=Graphics.FromImage(bmp)){
    g.Clear(Color.White);g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
    for(int i=page*per;i<Math.Min(lines.Count,(page+1)*per);i++){
     int y=45+i%per*(word?70:56);
     if(word){
      using(var b=new SolidBrush(Art.Paint(fills[i])))g.FillRectangle(b,36,y,1048,70);
      PaintText7(g,new RectangleF(50,y,1020,70),lines[i],families[i],sizes[i],sizes[i]>25,fontColors[i],"l",true);
     }else{
      var values=lines[i].Split('\t');int width=1040/Math.Max(1,values.Length);
      for(int j=0;j<values.Length;j++){
       g.DrawRectangle(Pens.LightGray,40+width*j,y,width,56);
       PaintText7(g,new RectangleF(45+width*j,y,width-10,56),values[j],"Microsoft YaHei",18,i==0,"18273A","l",true);
      }
     }
    }
    return new{image=PngData7(bmp),total=Math.Max(1,(lines.Count+per-1)/per),text=String.Join("\n",lines.Skip(page*per).Take(per))};
   }
  }
 }
}

