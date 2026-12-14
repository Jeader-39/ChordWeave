using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave{
 static WebView2 webTool;
 static Form browserHost;
 static string browserProfile;
 static bool WebAddress(string address){
  Uri u;
  return Uri.TryCreate(address,UriKind.Absolute,out u)&&u.Scheme=="https"&&u.UserInfo==""&&!u.IsLoopback;
 }
 static void BrowserServer(){
  using(browserHost=new Form{ShowInTaskbar=false,Size=new Size(1200,800)}){
   var handle=browserHost.Handle;
   Task.Run(()=>{try{ServeCharts();}finally{browserHost.BeginInvoke((Action)(()=>Application.ExitThread()));}});
   Application.Run();
  }
 }
 static async Task<string> WebAction(string tool,Map a){
  if(webTool==null){
   webTool=new WebView2{Dock=DockStyle.Fill};
   browserHost.Controls.Add(webTool);var handle=webTool.Handle;
   browserProfile=Path.Combine(Path.GetTempPath(),"ChordWeave-web-"+Guid.NewGuid().ToString("N"));
   var env=await CoreWebView2Environment.CreateAsync(null,browserProfile);
   var opts=env.CreateCoreWebView2ControllerOptions();opts.IsInPrivateModeEnabled=true;
   await webTool.EnsureCoreWebView2Async(env,opts);
   var core=webTool.CoreWebView2;
   core.Settings.AreHostObjectsAllowed=false;core.Settings.AreDefaultScriptDialogsEnabled=false;
   core.Settings.IsPasswordAutosaveEnabled=false;core.Settings.IsGeneralAutofillEnabled=false;
   core.Settings.AreDevToolsEnabled=false;
   core.PermissionRequested+=(s,e)=>e.State=CoreWebView2PermissionState.Deny;
   core.NewWindowRequested+=(s,e)=>e.Handled=true;
   core.DownloadStarting+=(s,e)=>e.Cancel=true;
   core.BasicAuthenticationRequested+=(s,e)=>e.Cancel=true;
   core.LaunchingExternalUriScheme+=(s,e)=>e.Cancel=true;
   core.NavigationStarting+=(s,e)=>{
#if TEST
    if(e.Uri=="about:blank"||e.Uri.StartsWith("data:text/html"))return;
#endif
    if(!WebAddress(e.Uri))e.Cancel=true;
   };
  }
  var w=webTool.CoreWebView2;
  if(tool=="web_open"){
   string url=Required(a,"url",2500);
   bool demo=false;
#if TEST
   demo=url=="https://fixture.invalid/";
#endif
   if(!WebAddress(url))throw new IOException("Use an HTTPS website");
   var nav=new TaskCompletionSource<bool>();
   EventHandler<CoreWebView2NavigationCompletedEventArgs> listener=(sender,e)=>nav.TrySetResult(e.IsSuccess);
   w.NavigationCompleted+=listener;
   try{
    if(demo)w.NavigateToString("<input id='sample'><button onclick=\"this.innerText=document.querySelector('input').value\">Go</button>");
    else w.Navigate(url);
    if(await Task.WhenAny(nav.Task,Task.Delay(25000))!=nav.Task||!nav.Task.Result){w.Stop();throw new IOException("Unable to load page");}
   }finally{w.NavigationCompleted-=listener;}
  }else if(tool!="web_read"){
   string act="(()=>{const e=window.__cwTargets?.["+IndexOfControl(a)+"];if(window.__cwLocation!==location.href||!e?.isConnected||!e.getClientRects().length||e.disabled)return false;";
   if(tool=="web_click")act+="if(!e.matches('button,a[href],input[type=submit],[role=button]'))return false;e.click();";
   else act+="if(!e.matches('textarea,input')||!['text','textarea','search'].includes(e.type)||e.readOnly||e.autocomplete.includes('password'))return false;e.value="+Encode(Required(a,"text",2000))+";e.dispatchEvent(new Event('input',{bubbles:true}));e.dispatchEvent(new Event('change',{bubbles:true}));";
   if(await w.ExecuteScriptAsync(act+"return true})()")!="true")throw new IOException("Control changed or unsupported. Read again.");
   await Task.Delay(700);
  }
  string script=@"(()=>{const items=[...document.querySelectorAll('a[href],button,input,textarea,[role=button]')].filter(e=>e.getClientRects().length&&!e.disabled&&e.type!=='password').slice(0,65);window.__cwTargets=items;window.__cwLocation=location.href;
   return {page:location.origin+location.pathname,title:document.title,controls:items.map((e,id)=>({id,kind:e.type||e.tagName,label:(e.innerText||e.ariaLabel||e.placeholder||e.title||e.id||'').slice(0,60)})),text:document.body.innerText.slice(0,5200)}})()";
  return await w.ExecuteScriptAsync(script);
 }
 static int IndexOfControl(Map a){
  int id;if(!int.TryParse(Str(a,"id"),out id)||id<0||id>=120)throw new IOException("Invalid control id");
  return id;
 }
}
