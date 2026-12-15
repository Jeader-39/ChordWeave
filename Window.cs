using System.Linq;
using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using System.Collections.Generic;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Map=System.Collections.Generic.Dictionary<string,object>;

partial class ChordWeave:Form {
 static volatile bool English;
 static string Lang(string zh,string en){return English?en:zh;}
 const string Home="https://chordweave.invalid/";
 readonly WebView2 view=new WebView2{Dock=DockStyle.Fill,AllowExternalDrop=true};
 readonly string folder;
 readonly NotifyIcon tray=new NotifyIcon();
 bool running,minimizeToTray,forceExit=false;
 string layout;
 [STAThread] static void Main(string[] args){
  if(args.Length==2&&args[0]=="--acp-tools"){try{ForwardTools(args[1]);}catch{Environment.ExitCode=1;}return;}
  if(args.Length>=2&&args[0]=="--local-service"&&IsBuiltin(args[1])){
   serviceKind=args[1];
   try{
    if(serviceKind=="desktop"){deskHandle=new IntPtr(long.Parse(args[2]));deskPid=int.Parse(args[3]);}
    if(serviceKind=="browser")BrowserServer();else ServeCharts();
   }catch{Environment.ExitCode=1;}return;
  }
  if(args.Length==1&&args[0]=="--chart-server"){try{ServeCharts();}catch{Environment.ExitCode=1;}return;}
#if TEST
  if(args.Length==1&&(args[0]=="--worker-check"||args[0]=="--worker-live")){WorkerCheck(args[0]=="--worker-live");return;}
  if(args.Length==1&&(args[0]=="--acp-check"||args[0]=="--acp-live")){AcpTest(args[0]=="--acp-live");return;}
  if(Environment.GetEnvironmentVariable("CHORDWEAVE_QUOTA_CHECK")=="1"){
   try{
    var list=ExecuteClient(CheckedClient("Antigravity"),"models",null,false);
    Console.WriteLine("AGY models available: "+list.Contains("gemini-4-hydrogen-low"));
    Console.WriteLine("AGY quota fields: "+ExecuteClient(CheckedClient("Antigravity"),"usage --json",null,false).Contains("%"));
    var quota=(string)RunCodex(CheckedClient("Codex"),"",null);
    Console.WriteLine("Codex quota fields: "+quota.Contains("%"));
   }catch(Exception ex){Console.WriteLine(ex.Message);Environment.ExitCode=1;}
   return;
  }
  if(Environment.GetEnvironmentVariable("CHORDWEAVE_CHECK_SESSION")=="1"){
   try{Console.WriteLine("Session only: "+RunCodex(CheckedClient("Codex"),"gpt-6.3-astra",null));}
   catch(Exception ex){Console.WriteLine(ex.Message);Environment.ExitCode=1;}
   return;
  }
#endif
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  System.Net.ServicePointManager.SecurityProtocol=System.Net.SecurityProtocolType.Tls12;
  English=File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ChordWeave","english.flag"));
  bool first;
#if TEST
  string id="ChordWeave-test-"+Guid.NewGuid();
#else
  string id="Local\\ChordWeave-Desktop-02";
#endif
  using(var mutex=new Mutex(true,id,out first)){
   if(!first){MessageBox.Show(Lang("和弦正在运行，请从任务栏或系统托盘打开。","ChordWeave is already running. Open it from the taskbar or system tray."),Lang("和弦","ChordWeave"));return;}
   Application.Run(new ChordWeave());
  }
 }
 ChordWeave(){
#if TEST
  English=false;
  folder=Path.GetFullPath("test-"+Guid.NewGuid().ToString("N"));
#else
  folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ChordWeave");
#endif
  Directory.CreateDirectory(folder);db=Path.Combine(folder,"workspace.json");layout=Path.Combine(folder,"desktop.txt");
minimizeToTray=File.Exists(Path.Combine(folder,"close-to-tray.flag"));
  Text=Lang("和弦 ChordWeave","ChordWeave");Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  BackColor=Color.White;StartPosition=FormStartPosition.CenterScreen;
  double scale;using(var g=CreateGraphics())scale=g.DpiX/96.0;
  var area=Screen.PrimaryScreen.WorkingArea;
  MinimumSize=new Size(Math.Min(area.Width,(int)(740*scale)),Math.Min(area.Height,(int)(540*scale)));
  Size=new Size(Math.Min(area.Width,(int)(1180*scale)),Math.Min(area.Height,(int)(795*scale)));
  try{
   var s=File.ReadAllLines(layout);
   var rect=new Rectangle(int.Parse(s[0]),int.Parse(s[1]),int.Parse(s[2]),int.Parse(s[3]));
   if(Screen.FromRectangle(rect).WorkingArea.Contains(rect)){StartPosition=FormStartPosition.Manual;Bounds=rect;}
   if(s[4]=="yes")WindowState=FormWindowState.Maximized;
  }catch{}
  Controls.Add(view);
#if TEST
  Opacity=0;ShowInTaskbar=false;ClientSize=new Size((int)(1120*scale),(int)(740*scale));
#endif
  tray.Icon=Icon;tray.Text=Lang("和弦 ChordWeave","ChordWeave");tray.DoubleClick+=(a,b)=>RestoreWindow();
  var menu=new ContextMenuStrip();menu.Items.Add(Lang("打开和弦","Open ChordWeave"),null,(s,e)=>RestoreWindow());menu.Items.Add(Lang("退出","Quit"),null,(s,e)=>{forceExit=true;Close();});tray.ContextMenuStrip=menu;
  tray.Visible=true;
  Shown+=Start;
  FormClosing+=(s,e)=>{
   if(minimizeToTray&&!forceExit&&e.CloseReason==CloseReason.UserClosing){
    e.Cancel=true;
    Hide();return;
   }
#if !TEST
   if(running&&MessageBox.Show(Lang("退出会中断当前任务。已发送的请求可能产生费用。仍要退出吗？","Quitting stops this task. Sent requests may still incur charges. Quit now?"),Lang("和弦","ChordWeave"),MessageBoxButtons.YesNo)!=DialogResult.Yes){forceExit=false;e.Cancel=true;return;}
#endif
   var box=WindowState==FormWindowState.Normal?Bounds:RestoreBounds;
   try{File.WriteAllLines(layout,new[]{box.X.ToString(),box.Y.ToString(),box.Width.ToString(),box.Height.ToString(),WindowState==FormWindowState.Maximized?"yes":"no"});}catch{}
   haltTools=true;StopPart(new Map());
   if(Monitor.TryEnter(toolGate)){try{foreach(var service in services.Values)service.Dispose();}finally{Monitor.Exit(toolGate);}}
   tray.Visible=false;tray.Dispose();menu.Dispose();
  };
 }
 void RestoreWindow(){Show();if(WindowState==FormWindowState.Minimized)WindowState=FormWindowState.Normal;Activate();}
 async void Start(object sender,EventArgs args){
  try{
   var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(folder,"WebView2"));
   await view.EnsureCoreWebView2Async(env);
   var core=view.CoreWebView2;
   core.Settings.AreDevToolsEnabled=false;core.Settings.AreBrowserAcceleratorKeysEnabled=false;
   core.Settings.IsPasswordAutosaveEnabled=false;core.Settings.IsGeneralAutofillEnabled=false;
   core.Settings.IsStatusBarEnabled=false;core.Settings.AreDefaultContextMenusEnabled=false;
   core.Settings.AreHostObjectsAllowed=false;
   core.NavigationStarting+=(s,e)=>{if(e.Uri!=Home)e.Cancel=true;};
   core.NewWindowRequested+=(s,e)=>e.Handled=true;
   core.PermissionRequested+=(s,e)=>e.State=CoreWebView2PermissionState.Deny;
   core.AddWebResourceRequestedFilter("*",CoreWebView2WebResourceContext.All);
   core.WebResourceRequested+=(s,e)=>{
    if(e.Request.Uri==Home){
     var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("app");
     e.Response=env.CreateWebResourceResponse(stream,200,"OK","Content-Type: text/html; charset=utf-8\r\nCache-Control: no-store\r\nContent-Security-Policy: default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; img-src data:; base-uri 'none'; frame-ancestors 'none'; form-action 'none'");
    }else e.Response=env.CreateWebResourceResponse(null,403,"Blocked","");
   };
   core.WebMessageReceived+=Message;
#if TEST
   core.NavigationCompleted+=TestWindow;
#endif
   core.Navigate(Home);
  }catch(Exception ex){
#if TEST
   Console.WriteLine(ex);Environment.ExitCode=2;
#else
   MessageBox.Show(Lang("请确认已安装 Microsoft Edge WebView2 Runtime，并完整解压程序。","Check that WebView2 Runtime is installed and the app is fully extracted.")+Environment.NewLine+ex.Message,Lang("和弦启动失败","Startup failed"));
#endif
   Close();
  }
 }
 object LoadRegistry(){
  try{return Json().Deserialize<Map>(File.ReadAllText(Path.Combine(folder,"model-info.json")));}catch{return null;}
 }
 object LoadAbilities(){
  try{return Decode(File.ReadAllText(Path.Combine(folder,"capabilities.json")));}catch{return null;}
 }
 object LoadRanks(){
  try{return Json().Deserialize<Map>(File.ReadAllText(Path.Combine(folder,"model-order.json")));}catch{return null;}
 }
 async void Message(object sender,CoreWebView2WebMessageReceivedEventArgs e){
  if(e.Source!=Home)return;
  int id=0;object value=null;string error=null;
  try{
   var msg=Decode(e.WebMessageAsJson);
   id=(int)msg["id"];var q=(Map)msg["data"];var op=(string)msg["path"];
   switch(op){
    case "loadKeys":
     try{lock(gate)value=KeyVault.Read(folder);}
     catch{throw new Exception(Lang("无法读取本机密钥，已保留原文件。","Cannot read saved keys. Original file retained."));}
     break;
    case "storeKeys": case "forgetKeys":
     try{lock(gate)KeyVault.Update(folder,q,op=="forgetKeys");}
     catch{throw new Exception(Lang("本机密钥更新失败，请检查账户和目录权限。","Cannot update keys. Check account and folder access."));}
     break;
    case "abilitySave": case "infoSave": case "rankSave":
     lock(gate){
      var path=Path.Combine(folder,op=="abilitySave"?"capabilities.json":op=="infoSave"?"model-info.json":"model-order.json");
      File.WriteAllText(path+".new",Json().Serialize(q),new UTF8Encoding(false));
      if(File.Exists(path))File.Replace(path+".new",path,null);else File.Move(path+".new",path);
     }break;
    case "toolStop":StopPart(q);break;
    case "forgetPages":ForgetPages(Str(q,"task"));break;
    case "sharedPage":value=await Task.Run(()=>StorePage(q));break;
    case "artRef":value=ReferenceArt();break;
    case "toolPick":
     using(var d=new OpenFileDialog{Filter="Executable (*.exe)|*.exe"})if(d.ShowDialog(this)==DialogResult.OK)value=d.FileName;
     break;
    case "toolConnect":
     if(running&&(!outputs.ContainsKey(Str(q,"autoTask"))||!IsBuiltin(Str(q,"id"))||haltTools))throw new IOException("Busy");
     if(Str(q,"id")=="desktop")ChooseDesktop(q);
     if(!IsBuiltin(Str(q,"id"))&&!Approve("ChordWeave · MCP",Lang("仅运行可信程序。服务以当前用户权限运行，可访问目录之外的文件和网络。","Run only trusted programs. This service runs as your user and can access files outside the folder and the network.")+"\n\n"+Str(q,"exe")+"\n"+Encode(q["args"])+"\n"+ReadOutput()))throw new IOException(Lang("连接已取消","Connection cancelled"));
     value=await Task.Run(()=>Connect(q));break;
    case "toolClose":
     if(Str(q,"finished")!="")await Task.Run(()=>Disconnect(Str(q,"finished")+":"+Str(q,"id")));
     else if(!running||outputRun==null)await Task.Run(()=>Disconnect(Str(q,"id")));break;
    case "prepareFeedback":value=PrepareFeedback(q);break;
    case "original84":value=await Task.Run(()=>Original84(q));break;
    case "preview84":{
     var source=e.AdditionalObjects.OfType<CoreWebView2File>().Single().Path;
     value=await Task.Run(()=>Preview84(source));break;}
    case "dropContext":{
     var paths=e.AdditionalObjects.OfType<CoreWebView2File>().Select(x=>x.Path).ToArray();
     value=await Task.Run(()=>DropContext(paths));break;}
    case "scanSkills":{
     if(running)throw new IOException("Busy");
     string path=null;
     if(Str(q,"mode")=="1"){
      using(var pick=new OpenFileDialog{Filter="SKILL.md|SKILL.md",CheckFileExists=true}){
       if(pick.ShowDialog(this)!=DialogResult.OK)break;
       path=Path.GetDirectoryName(pick.FileName);
      }
     }else if(Str(q,"mode")=="2"){
      using(var pick=new FolderBrowserDialog{ShowNewFolderButton=false}){
       if(pick.ShowDialog(this)!=DialogResult.OK)break;
       path=pick.SelectedPath;
      }
     }
     value=await Task.Run(()=>ScanSkills(path==null?SkillRoots():new[]{path}));break;}
    case "changeSkills":
     if(running)throw new IOException("Busy");
     value=await Task.Run(()=>ChangeSkills(q));break;
    case "manifest":
     value=await Task.Run(()=>RunFor(q).Finish());break;
    case "init":value=await Task.Run<object>(()=>{lock(gate)return new{feedbackAddress=FeedbackAddress(),policy=Policy(),acp=new{Codex=AcpOn("Codex"),Antigravity=AcpOn("Antigravity")},abilities=LoadAbilities(),outputDir=ReadOutput(),registry=LoadRegistry(),ranks=LoadRanks(),english=English,closeToTray=minimizeToTray,state=Json().Deserialize<Map>(Read()),skills=Library()};});break;
    case "save":value=await Task.Run(()=>Save(q));break;
    case "codexLevels":value=await Task.Run(()=>BundledEfforts());break;
    case "catalog":value=await Task.Run(()=>Catalog(q));break; case "ask":value=await AskPart(q,id);break;
    case "quota":value=await Task.Run(()=>Quota(q));break;
    case "pickOutput":value=PickOutput();break;
    case "beginOutput":haltTools=false;value=await Task.Run(()=>BeginOutput(q));break;
    case "files":value=await Task.Run(()=>EndOutput(q));break;
    case "adjustSlide":if(running)throw new IOException("Busy");value=await Task.Run(()=>AdjustSlide(q));break;
    case "previewPage":value=await Task.Run(()=>PreviewPage(q));break;
    case "image":value=await Task.Run(()=>ImageData(HistoryDir(q),Str(q,"name")));break;
    case "showFolder":{
     OutputRun activeOutput;var dir=Str(q,"previous")==""&&outputs.TryGetValue(Str(q,"task"),out activeOutput)?RunFor(q).Dir:HistoryDir(q);if(!Directory.Exists(dir))throw new IOException(Lang("目录不存在","Missing directory"));
     System.Diagnostics.Process.Start("explorer.exe","\""+dir+"\"");break;}
    case "copyHelp":Clipboard.SetText(Str(q,"text"));break;
    case "website":{
     var url=Str(q,"provider")=="Codex"?"https://chatgpt.com/codex/settings/usage":Str(q,"provider")=="Antigravity"?"https://antigravity.google/":"https://platform.deepseek.com/usage";
     System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url){UseShellExecute=true});break;}
    case "busy":if((bool)q["on"])busyIds.Add(Str(q,"task"));else busyIds.Remove(Str(q,"task"));running=busyIds.Count>0;break;
    case "language":
     string languageFile=Path.Combine(folder,"english.flag");
     if((bool)q["english"])File.WriteAllText(languageFile,"en");else File.Delete(languageFile);
     English=(bool)q["english"];
     Text=Lang("和弦 ChordWeave","ChordWeave");tray.Text=Text;
     if(tray.ContextMenuStrip!=null){
       tray.ContextMenuStrip.Items[0].Text=Lang("打开和弦","Open ChordWeave");
       tray.ContextMenuStrip.Items[1].Text=Lang("退出","Quit");
     }
     value=English;break;
    case "policy":{
     string v=Str(q,"value");
     if(running||outputRun!=null||!(v=="smart"||v=="ask"||v=="full"))throw new IOException("Busy or invalid policy");
     if(v=="full"&&!Approve(Lang("完全授权","Full authorization"),Lang("后续任务将自动批准和弦收到的 ACP 与共享工具请求，包括外部工具、浏览器和桌面操作，可能修改文件或向外发送数据。此选择会一直保留，直到您更改。","Automatically allow ACP and shared tool requests, including desktop, browser and external actions. Files may change and data may leave this computer. This persists until changed."),true))throw new IOException(Lang("未更改授权","Authorization unchanged"));
     File.WriteAllText(ModePath,v);value=Policy();break;}
    case "acpSet": case "acpCheck":{
     string provider=Str(q,"provider");
     if(running||outputRun!=null||!(provider=="Codex"||provider=="Antigravity"))throw new IOException(Lang("任务进行中或平台不可用","Busy or invalid provider"));
     if(op=="acpCheck"){
      value=await Task.Run(()=>AcpRun(provider,"",null,null,(k,t)=>{},false));
     }else{
      string path=Path.Combine(folder,"native-"+provider+".flag");
      if((bool)q["enabled"])File.Delete(path);else File.WriteAllText(path,"native");
     }
     break;}
    case "closeMode":
     string flag=Path.Combine(folder,"close-to-tray.flag");
     if((bool)q["minimize"])File.WriteAllText(flag,"enabled");else File.Delete(flag);
     minimizeToTray=(bool)q["minimize"];break;
    case "export":
     using(var dlg=new SaveFileDialog{InitialDirectory=ReadOutput(),RestoreDirectory=true,Filter=Lang("JSON 记录|*.json","JSON records|*.json"),DefaultExt="json",FileName="ChordWeave-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".json"}){
#if TEST
      string file=Path.Combine(folder,"record.json");
#else
      if(dlg.ShowDialog(this)!=DialogResult.OK)break;string file=dlg.FileName;
#endif
      File.WriteAllText(file,(string)q["body"],new UTF8Encoding(false));value=true;
     }break;
    default:throw new Exception(Lang("操作不可用","Operation unavailable"));
   }
  }catch(Exception ex){error=ex.Message;}
  if(!IsDisposed && !view.IsDisposed)view.CoreWebView2.PostWebMessageAsJson(Json().Serialize(new{id,value,error}));
 }
}
