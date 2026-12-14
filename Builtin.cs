using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Map=System.Collections.Generic.Dictionary<string,object>;
partial class ChordWeave{
 static string serviceKind="chart";
 static bool IsBuiltin(string id){return new[]{"chart","office","browser","desktop"}.Contains(id);}
 static object ToolDef(string name,string description,object properties,params string[] required){
  return new{name,description,inputSchema=new{type="object",properties,required,additionalProperties=false}};
 }
 static string CreateArtifact(Map a){
  string name=Required(a,"filename",110),content=Str(a,"content");
  if(String.IsNullOrWhiteSpace(content)||content.Length>30000||name.StartsWith(".")||name.IndexOfAny(System.IO.Path.GetInvalidFileNameChars())>=0||name.Contains("..")||System.Text.RegularExpressions.Regex.IsMatch(name,@"^(con|prn|aux|nul|com\d|lpt\d)\s*\.",System.Text.RegularExpressions.RegexOptions.IgnoreCase))
   throw new System.IO.IOException("Invalid filename or empty content");
  string ext=System.IO.Path.GetExtension(name).ToLowerInvariant();
  if(!new[]{".html",".md",".csv",".txt",".json",".css",".js",".py",".svg",".xml",".yaml",".ts"}.Contains(ext))throw new System.IO.IOException("Unsupported extension");
  if(ext==".json")Json().DeserializeObject(content);
  if(ext==".html"&&content.IndexOf("<",StringComparison.Ordinal)<0)throw new System.IO.IOException("HTML markup missing");
  string stem=System.IO.Path.GetFileNameWithoutExtension(name);
  for(int n=0;n<100;n++){
   string candidate=n==0?name:stem+"-"+n+ext;
   try{
    using(var stream=new System.IO.FileStream(candidate,System.IO.FileMode.CreateNew,System.IO.FileAccess.Write,System.IO.FileShare.None))
    using(var writer=new System.IO.StreamWriter(stream,new System.Text.UTF8Encoding(ext==".csv")))writer.Write(content);
    return candidate;
   }catch(System.IO.IOException e){if((e.HResult&65535)!=80&&(e.HResult&65535)!=183)throw;}
  }
  throw new System.IO.IOException("Name conflict");
 }
 static object[] LocalTools(){
  var text=new{type="string"};var id=new{type="integer",minimum=0};
  if(serviceKind=="office")return new[]{
   ToolDef("file_create","Create a new UTF-8 file in the output folder. Supply complete content, no markdown fences. Supported: html, md, csv, txt, json, css, js, py, svg, xml, yaml, ts. Use a single filename without directories. Never executes. Returns real filename.",new{filename=text,content=text},"filename","content"),
   ToolDef("word_create","Create a new Word .docx report with a title and sections.",new{title=text,sections=new{type="array",items=new{type="object",properties=new{heading=text,text},required=new[]{"heading","text"}}}},"title","sections"),
   ToolDef("excel_create","Create a new Excel .xlsx. Rectangular rows of strings or numbers. First row contains headings. Up to 26 columns. No formulas.",new{rows=new{type="array",items=new{type="array",items=new{anyOf=new object[]{text,new{type="number"}}}}}},"rows"),
   ToolDef("poster_create","Create a freeform PNG poster or graphic. Design your own layout, visual hierarchy, typography and palette. Use percent coordinates.",new{format=new{type="string",@enum=new[]{"portrait","square","landscape"}},background=text,elements=ElementSpec()},"format","background","elements"),
   ToolDef("ppt_create","Create editable 16:9 PPTX, 1 to 30 slides. For bespoke compositions use background and elements on each slide, including all titles and text. Otherwise provide title and text.",new{slides=new{type="array",items=new{type="object",properties=new{background=text,elements=ElementSpec(),title=new{type="string",maxLength=46},layout=new{type="string",@enum=new[]{"classic","center","split"},description="Optional per-slide layout when design.flexible is true"},text=new{type="string",maxLength=260}}}}},"slides")
  };
  if(serviceKind=="browser")return new[]{
   ToolDef("web_open","Open an HTTPS URL in an isolated browser. Returns page text and control IDs.",new{url=text},"url"),
   ToolDef("web_read","Read current page text and refresh control IDs.",new{}),
   ToolDef("web_click","Click a link or button using the latest ID and read page.",new{id},"id"),
   ToolDef("web_fill","Set a plain text or search field, never credentials. Returns current page.",new{id,text},"id","text")
  };
  return new[]{
   ToolDef("window_read","Read visible labels and control IDs from the user-selected Windows window.",new{}),
   ToolDef("window_press","Invoke one button from the latest window_read. Read again after the action.",new{id},"id"),
   ToolDef("window_fill","Replace plain text in a Windows Edit control by ID. No secrets. Read again afterwards.",new{id,text},"id","text")
  };
 }
 static string LocalAction(string name,Map a){
  if(!LocalTools().Any(t=>Str(Decode(Encode(t)),"name")==name))throw new Exception("Unknown action");
  if(serviceKind=="office"&&name=="file_create")return CreateArtifact(a);
  if(serviceKind=="office"&&name=="poster_create")return Poster7(a);
  if(serviceKind=="office")return Office(name,a);
  if(serviceKind=="desktop")return DesktopAction(name,a);
  return ((Task<string>)browserHost.Invoke(new Func<Task<string>>(()=>WebAction(name,a)))).GetAwaiter().GetResult();
 }
}
