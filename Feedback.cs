using System;
using System.IO;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave{
 const string FeedbackEmail="";
 static string FeedbackAddress(){
  var path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"feedback-email.txt");
  var address=FeedbackEmail;
  if(address==""&&File.Exists(path))address=File.ReadAllText(path).Trim();
  return System.Text.RegularExpressions.Regex.IsMatch(address,@"\A[A-Za-z0-9_.+-]+@[A-Za-z0-9.-]+\.[a-zA-Z]{2,}\z")?address:"";
 }
 static string Mime64(byte[] bytes){return Convert.ToBase64String(bytes,Base64FormattingOptions.InsertLineBreaks);}
 static string DraftEmail(string recipient,string title,string text,byte[][] images){
  string boundary="cw"+Guid.NewGuid().ToString("N");
  var body=new StringBuilder();
  body.Append("X-Unsent: 1\r\nTo: "+recipient+"\r\nSubject: ");
  var segment="";
  foreach(var word in System.Globalization.StringInfo.ParseCombiningCharacters(title).Select((i,k)=>i)){
   var s=System.Globalization.StringInfo.GetNextTextElement(title,word);
   if(Encoding.UTF8.GetByteCount(segment+s)>42){body.Append("=?utf-8?B?"+Convert.ToBase64String(Encoding.UTF8.GetBytes(segment))+"?=\r\n ");segment="";}
   segment+=s;
  }
  body.Append("=?utf-8?B?"+Convert.ToBase64String(Encoding.UTF8.GetBytes(segment))+"?=\r\nMIME-Version: 1.0\r\nContent-Type: multipart/mixed; boundary=\""+boundary+"\"\r\n\r\n");
  body.Append("--"+boundary+"\r\nContent-Type: text/plain; charset=utf-8\r\nContent-Transfer-Encoding: base64\r\n\r\n"+Mime64(Encoding.UTF8.GetBytes(text))+"\r\n");
  int n=0;
  foreach(var image in images)body.Append("--"+boundary+"\r\nContent-Type: image/jpeg\r\nContent-Disposition: attachment; filename=\"feedback-"+(++n)+".jpg\"\r\nContent-Transfer-Encoding: base64\r\n\r\n"+Mime64(image)+"\r\n");
  return body.ToString()+"--"+boundary+"--\r\n";
 }
 static byte[] FeedbackImage(string data){
  const string prefix="data:image/jpeg;base64,";
  if(!data.StartsWith(prefix)||data.Length>5500000)throw new IOException("Invalid image");
  var bytes=Convert.FromBase64String(data.Substring(prefix.Length));
  using(var stream=new MemoryStream(bytes))using(var img=Image.FromStream(stream)){
   if(img.Width>2048||img.Height>2048||img.RawFormat.Guid!=System.Drawing.Imaging.ImageFormat.Jpeg.Guid)throw new IOException("Image size");
  }
  return bytes;
 }
 static string IssueLink(string title,string body){
  return "https://github.com/Jeader-39/ChordWeave/issues/new?title="+Uri.EscapeDataString(title)+"&body="+Uri.EscapeDataString(body);
 }
 object PrepareFeedback(Map q){
  var title="[ChordWeave 0.8.6] "+Str(q,"title").Trim();
  var body=Str(q,"body").Trim();
  if(title.Length>130||title.Any(Char.IsControl)||body.Length<1||body.Length>3000)throw new IOException(Lang("请检查标题和描述","Check title and description"));
  if(Str(q,"channel")=="issues"){
   var url=IssueLink(title,body);
   if(url.Length>7800)throw new IOException(Lang("公开反馈内容过长，请缩短或改用邮件。","Shorten this issue or use email."));
   if(Str(q,"image")!=""){
    using(var stream=new MemoryStream(FeedbackImage(Str(q,"image"))))
    using(var bitmap=new Bitmap(stream))Clipboard.SetImage(bitmap);
   }
   System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url){UseShellExecute=true});return true;
  }
  var recipient=FeedbackAddress();
  if(recipient=="")recipient=Str(q,"recipient");
  if(!System.Text.RegularExpressions.Regex.IsMatch(recipient,@"\A[A-Za-z0-9_.+-]+@[A-Za-z0-9.-]+\.[a-zA-Z]{2,}\z")||recipient!=Str(q,"recipient"))throw new IOException(Lang("请核对收件地址","Check recipient"));
  var images=Rows(q,"images").Cast<string>().Select(FeedbackImage).ToArray();
  if(images.Length>3)throw new IOException("Max 3");
  using(var dlg=new SaveFileDialog{Filter="Email draft (*.eml)|*.eml",DefaultExt="eml",FileName="ChordWeave-feedback-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".eml",RestoreDirectory=true}){
   if(dlg.ShowDialog(this)!=DialogResult.OK)return false;
   if(!String.Equals(Path.GetExtension(dlg.FileName),".eml",StringComparison.OrdinalIgnoreCase))throw new IOException(".eml");
   File.WriteAllText(dlg.FileName,DraftEmail(recipient,title,body,images),Encoding.ASCII);
   try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dlg.FileName){UseShellExecute=true});}catch{return "saved";}
   return true;
  }
 }
}
