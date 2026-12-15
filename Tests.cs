using System;
using System.IO;
using Map=System.Collections.Generic.Dictionary<string,object>;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
partial class ChordWeave {
 async Task WaitFor(string cond){
  for(int n=0;n<130;n++){
   if(await view.CoreWebView2.ExecuteScriptAsync("Boolean("+cond+")")=="true")return;
   await Task.Delay(80);
  }
  throw new Exception("timeout: "+cond+" "+await view.CoreWebView2.ExecuteScriptAsync("document.body.innerText.slice(0,600)"));
 }
 async Task CheckNotes(int count){
  await WaitFor(@"document.querySelectorAll('.voice .glyph').length==="+count+@" &&
   Array.from(document.querySelectorAll('.voice .glyph')).every(el=>{
    const m=el.getScreenCTM(), box=el.getBoundingClientRect(), parent=el.closest('button').getBoundingClientRect()
    return Math.abs(m.a-m.d)<0.001 && Math.abs(m.a-61/62)<0.001 &&
      Math.abs(box.left+box.width/2-parent.left-parent.width/2)<0.6
   })");
  Console.WriteLine("Uniform note scale and alignment PASS: "+count);
 }
 async Task Shot(string name){
  await Task.Delay(300);
  using(var file=File.Create(name+".png"))await view.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,file);
 }
 async void TestWindow(object sender,CoreWebView2NavigationCompletedEventArgs args){
  try{
   var web=view.CoreWebView2;
   CheckClientFolder(folder,folder+"\\");
   bool mismatch52=false;
   try{CheckClientFolder(folder,Path.Combine(folder,"old"));}catch(IOException){mismatch52=true;}
   if(!mismatch52||!AgyProblem("CANCELLED","soft-denying tool confirmation","Bash").Contains("授权"))throw new Exception("Directory or denial handling");
   Console.WriteLine("Folder mismatch and denied tool diagnostics PASS");
   var alt=Json().Serialize(ReplayCodex("demo",true,false));
   if(!alt.Contains("test-alternate")||alt.Contains("ignored"))throw new Exception("wrong route");
   bool blocked=false;
   try{ReplayCodex("demo",false,true);}catch(Exception ex){blocked=ex.Message.Contains("发送前")||ex.Message.Contains("before sending");}
   if(!blocked)throw new Exception("model mismatch");
   Console.WriteLine("Codex model mismatch and per-turn reroute PASS");
   await WaitFor("window.document.querySelector('#draft')");
   await Shot("home");
   await web.ExecuteScriptAsync("draft='未设置';render();start()");
   await WaitFor("$('modal').open && $('modal').innerText.includes('请先选择产出位置后才可运行') && !busy && !pending");
   await Shot("required");
   await web.ExecuteScriptAsync("closePop();draft='';render()");
   await web.ExecuteScriptAsync("go(5)");
   await WaitFor("Array.from($('language').options,o=>o.text).join('|')==='简体中文|English'");
   if(!tray.Visible||tray.ContextMenuStrip.Items[1].Text!="退出")throw new Exception("Tray startup/language");
   await Shot("zhGeneral");
   var target=Path.Combine(folder,"和弦 Saved files");Directory.CreateDirectory(target);
   var skillTest=Path.Combine(folder,"技能扫描","样例Test081");
   Directory.CreateDirectory(skillTest);
   var sourceFile=Path.Combine(skillTest,"SKILL.md");
   File.WriteAllText(sourceFile,"# 测试技能\n仅检查文稿。");
   var scan=Decode(Encode(ScanSkills(new[]{Path.GetDirectoryName(skillTest)})));
   var sampleToken=Str((Map)Rows(scan,"items")[0],"token");
   var copied=Encode(ChangeSkills(Decode(Encode(new{tokens=new[]{sampleToken}}))));
   if(!copied.Contains("样例Test081"))throw new Exception("skill import");
   File.WriteAllText(sourceFile,"changed");
   if(!Encode(Library()).Contains("仅检查文稿"))throw new Exception("copy isolation");
   await web.ExecuteScriptAsync("init().then(()=>go(2))");
   await WaitFor("page===2&&skills.some(s=>s.imported&&s.name==='样例Test081')");
   await Shot("skill81");
   await web.ExecuteScriptAsync("showSkillText({name:'文稿检查',body:Array.from({length:130},(_,i)=>(i+1)+' · 检查交付文件与任务要求是否一致。').join('\\n')});const view82=$('skillReader').querySelector('pre');view82.scrollTop=view82.scrollHeight");
   await WaitFor("view82.scrollTop>0&&$('closeReader').getBoundingClientRect().bottom<=innerHeight&&$('skillReader').scrollTop===0");
   await Shot("reader82");
   await web.ExecuteScriptAsync("$('closeReader').click()");
   await WaitFor("!$('skillReader')&&page===2");
   await web.ExecuteScriptAsync(@"foundSkills=['样例Test081','样例Test081','导入示例','导入示例',builtin.name].map((name,i)=>({name,preview:'测试文稿',path:'技能库 '+(i+1)+'/SKILL.md'}));pop('Test',foundSkills.map((x,i)=>'<input type=checkbox class=skillPick checked value='+i+'>').join(''));importSkills();chooseAllSkills(true)");
   await WaitFor("$('planTotals').textContent==='新增 1 · 覆盖 1'&&document.getElementsByName('conflict2').length===0");
   await web.ExecuteScriptAsync("document.getElementsByName('conflict0')[2].click();chooseAllSkills(true);document.querySelector('.skillConflict button').click()");
   await WaitFor("$('skillReader')?.open&&$('modal').open");
   await web.ExecuteScriptAsync("$('closeReader').click()");
   await WaitFor("!$('skillReader')&&$('modal').open&&document.getElementsByName('conflict0')[2].checked");
   await Shot("batch82");
   var normal82=Size;Size=new System.Drawing.Size(760,550);
   await Task.Delay(250);
   await web.ExecuteScriptAsync("document.querySelector('.conflictList').scrollTop=9999");
   await WaitFor("document.querySelector('.conflictList').scrollTop>0&&$('modal').scrollHeight<=$('modal').clientHeight+1&&$('modal').scrollWidth<=$('modal').clientWidth+1");
   await web.ExecuteScriptAsync("showSkillText({name:'preview',body:'test '.repeat(12000)});$('skillReader').querySelector('pre').scrollTop=99999");
   await WaitFor("$('skillReader').querySelector('pre').scrollTop>0&&$('closeReader').getBoundingClientRect().bottom<=innerHeight&&$('skillReader').scrollHeight<=$('skillReader').clientHeight+1");
   await web.ExecuteScriptAsync("$('closeReader').click()");
   Size=normal82;
   await web.ExecuteScriptAsync("chooseAllSkills(false)");
   await WaitFor("$('planTotals').textContent==='新增 0 · 覆盖 0'");
   await web.ExecuteScriptAsync("closePop()");
   Console.WriteLine("Long skill reader, nested preview, bulk apply, protected skills and manual overrides PASS");
   var again=Decode(Encode(ScanSkills(new[]{Path.GetDirectoryName(skillTest)})));
   var incoming=(Map)Rows(again,"items")[0];
   string token81=Str(incoming,"token");
   try{ChangeSkills(Decode(Encode(new{tokens=new[]{token81}})));throw new Exception("Implicit overwrite");}catch(IOException){}
   string setup81="foundSkills=["+Encode(incoming)+"];pop('Test','<input class=skillPick type=checkbox checked value=0>');importSkills()";
   await web.ExecuteScriptAsync(setup81);
   await WaitFor("document.querySelector('input[name=conflict0]:checked')?.value==='-1'");
   await web.ExecuteScriptAsync("confirmSkillImport()");
   if(!Encode(Library()).Contains("仅检查文稿"))throw new Exception("Keep failed");
   await web.ExecuteScriptAsync(setup81);
   await web.ExecuteScriptAsync("document.querySelector('.msg')?.remove()");
   await Shot("duplicate81");
   await web.ExecuteScriptAsync("document.querySelectorAll('input[name=conflict0]')[1].click();confirmSkillImport()");
   await WaitFor("!writing&&skills.some(s=>s.name==='样例Test081'&&s.body==='changed')");
   if(!Encode(Library()).Contains("changed"))throw new Exception("Replace failed");
   Console.WriteLine("Explicit skill override, default keep and write guard PASS");

   ChangeSkills(new Map{{"remove","样例Test081"}});
   if(Encode(Library()).Contains("样例Test081")||File.ReadAllText(sourceFile)!="changed")throw new Exception("skill removal");
   await web.ExecuteScriptAsync("init().then(()=>go(1))");
   await WaitFor("page===1 && $('learnToggle') && !skills.some(s=>s.name==='样例Test081')");
   await WaitFor("(()=>{const t={mem:[]};learnFromTask(t,'我叫小明。我喜欢简洁排版。我的密码是123456。');learnFromTask(t,'我叫小明。我喜欢简洁排版。');if(t.mem.length!==2)return false;learnFromTask(t,'我叫小林。');t.autoLearn=false;learnFromTask(t,'我来自南京。');return t.mem.length===2&&t.mem.some(m=>m.text==='我叫小林')&&!t.mem.some(m=>m.text.includes('密码'))})()");
   await WaitFor("missingOutputs('制作 PPT 和 HTML',[{name:'测试.html',size:1}]).join()==='PPTX'");
   await web.ExecuteScriptAsync("document.querySelector('.foot button').click()");
   await WaitFor("$('aboutProject')&&!$('issueTitle')&&document.querySelectorAll('.foot button').length===2");
   await web.ExecuteScriptAsync("document.querySelector('#aboutProject details').open=true");
   await WaitFor("document.querySelectorAll('.shortcutRow').length===6&&getComputedStyle(document.querySelector('.shortcutRow kbd')).color==='rgb(18, 73, 62)'");
   await Shot("shortcuts82");
   await web.ExecuteScriptAsync("closePop();document.querySelector('.foot button:last-child').click();$('issueTitle').value='反馈示例';$('issueText').value='请描述遇到的问题';");
   await WaitFor("$('sendVia').options.length===2 && !$('prepareIssue').disabled");
   await web.ExecuteScriptAsync(@"(async()=>{let c=document.createElement('canvas');c.width=240;c.height=120;let ctx=c.getContext('2d');ctx.fillStyle='#105b51';ctx.fillRect(0,0,240,120);ctx.fillStyle='white';ctx.font='20px Arial';ctx.fillText('ChordWeave',40,68);const blob=await new Promise(r=>c.toBlob(r));await addPictures([blob,blob]);window.pictureProof=await collage(issuePictures)})()");
   await WaitFor("window.pictureProof && issuePictures.length===2");
   var jpg=FeedbackImage(Json().Deserialize<string>(await web.ExecuteScriptAsync("pictureProof")));
   if(jpg.Length<100)throw new Exception("Empty attachment");
   await Shot("feedback81");
   await web.ExecuteScriptAsync("$('sendVia').value='email';showDestination()");
   await WaitFor("!$('prepareIssue').disabled&&$('sendVia').value==='email'&&(!recipientAddress||$('destination').textContent.includes(recipientAddress))");
   await web.ExecuteScriptAsync("closePop();go(5)");
   var address=FeedbackAddress();
   var letter=DraftEmail(address==""?"test@example.com":address,"反馈示例","测试正文",new[]{jpg});
   if(address!=""&&!letter.Contains("To: "+address+"\r\n"))throw new Exception("Wrong recipient");
   Console.WriteLine("Feedback recipient: "+address);
   if(!letter.Contains("X-Unsent: 1")||!letter.Contains(Mime64(jpg))||!letter.Contains("image/jpeg")||!IssueLink("Q&A","a#b").Contains("Q%26A"))throw new Exception("Feedback");
   using(var filePipe=new McpPipe(System.Windows.Forms.Application.ExecutablePath,new[]{"--local-service","office"},target)){
    for(int round=0;round<2;round++){
     var fileResult=filePipe.Call("tools/call",new{name="file_create",arguments=new{filename="中文页.html",content="<h1>和弦"+round+"</h1>"}});
     var fileName=Str((Map)Rows(fileResult,"content")[0],"text");
     if(fileName!=(round==0?"中文页.html":"中文页-1.html")||!File.ReadAllText(Path.Combine(target,fileName)).Contains("和弦"+round))throw new Exception("Output file "+fileName);
    }
    var refused=filePipe.Call("tools/call",new{name="file_create",arguments=new{filename="../outside.txt",content="denied"}});
    if(Str(refused,"isError")!="True")throw new Exception("Invalid path not blocked");
   }
   Console.WriteLine("Skills, memory, bilingual feedback draft, manifest, MCP HTML, collision and traversal PASS");
   File.WriteAllText(Path.Combine(target,"old.txt"),"keep");
   StoreOutput(target);
   try{StoreOutput(Path.Combine(target,"missing"));throw new Exception("Invalid selection saved");}catch(IOException){}
   var absent=Path.Combine(target,"disconnected");
   File.WriteAllText(PathSetting,absent);
   try{BeginOutput(new Map{{"task",Guid.NewGuid().ToString()},{"expected",absent}});throw new Exception("Missing path accepted");}catch(IOException){}
   if(Directory.Exists(absent)||outputRun!=null)throw new Exception("Unexpected fallback");
   StoreOutput(target);
   Console.WriteLine("Unavailable output blocked before dispatch PASS");
   if(ReadOutput()!=target)throw new Exception("output not persisted");
   await web.ExecuteScriptAsync("init()");
   await WaitFor("document.querySelector('.outputPath')?.textContent.includes('Saved files')");
   await Shot("folder");
   await web.ExecuteScriptAsync("go(6)");
   await WaitFor("!document.querySelector('.toolset') && document.querySelector('.autoServices')");
   await Shot("smart");
   await web.ExecuteScriptAsync("go(0);editArt();chooseArt(2)");
   await Shot("studio");
   await web.ExecuteScriptAsync("closePop();go(5)");
   await web.ExecuteScriptAsync("state.toolMode='manual';go(6);linkService(0)");
   await WaitFor("!linking && connections.get('chart')?.tools[0]?.name==='bar_chart'");
   await WaitFor("!document.querySelector('.toolset')");
   await Shot("tools");
   await web.ExecuteScriptAsync("linkService(1)");
   await WaitFor("!linking && connections.get('office')?.tools.length===5");
   await web.ExecuteScriptAsync("linkService(2)");
   await WaitFor("!linking && connections.get('browser')?.tools.length===4");
   await WaitFor("!document.querySelector('.toolset') && !$('shareMcp')");
   await web.ExecuteScriptAsync("closePop();pending=null;go(6);linkService(2)");
   await WaitFor("!linking && !connections.has('browser')");
   await web.ExecuteScriptAsync("linkService(1)");
   await WaitFor("!linking && connections.size===1");
   Console.WriteLine("Office, browser, automatic tool UI PASS");

   string tid=Guid.NewGuid().ToString();
   var mq=Decode(Encode(new{task=tid,expected=target,approved=true,key="test-only",model="chart-test",provider="DeepSeek",role="worker",prompt="chart",mcp=new[]{new{id="chart",name="bar_chart"}}}));
   var lane86=BeginOutput(mq);
   Connect(new Map{{"autoTask",tid},{"id","chart"}});
   if(!lane86.StartsWith(Path.Combine(target,DateTime.Now.ToString("yyyy-MM-dd"))))throw new Exception("Date path");
   foreach(var platform in new[]{"DeepSeek","Claude"}){
    mq["provider"]=platform;
    var resp=Decode(Encode(await Task.Run(()=>Model(mq,(k,t)=>Console.WriteLine(k+" "+t)))));
    if(Str((Map)resp["usage"],"total_tokens")!="8"||Str(resp,"content")!="OK")throw new Exception("tool accounting");
   }
   if(Rows(Decode(Encode(EndOutput(mq))),"files").Length!=2)throw new Exception("PNG count");
   using(var fixture=new System.Windows.Forms.Form{Opacity=0,ShowInTaskbar=false,Text="CW offline test",Width=420,Height=240}){
    var input=new System.Windows.Forms.TextBox{Top=20,Left=10,Width=280,AccessibleName="plain"};
    var submit=new System.Windows.Forms.Button{Top=80,Left=10,Width=180,Text="Test action"};
    var secret=new System.Windows.Forms.TextBox{Top=130,Left=10,Width=100,UseSystemPasswordChar=true,AccessibleName="excluded"};
    bool clicked=false;submit.Click+=(a,b)=>clicked=true;
    fixture.Controls.AddRange(new System.Windows.Forms.Control[]{input,submit,secret});fixture.Show(this);
    string h=fixture.Handle.ToInt64().ToString();
    await Task.Run(()=>{
     using(var pipe=new McpPipe(System.Windows.Forms.Application.ExecutablePath,new[]{"--local-service","desktop",h,System.Diagnostics.Process.GetCurrentProcess().Id.ToString()},target)){
      Func<string,object,string> call=(name,a)=>{
       var res=pipe.Call("tools/call",new{name,arguments=a});
       string txt=Str((Map)Rows(res,"content")[0],"text");
       if(Str(res,"isError")=="True")throw new Exception(txt);
       return txt;
      };
      Func<string,int> find=kind=>{
       string snapshot=call("window_read",new{});
       if(snapshot.Contains("excluded"))throw new Exception("Password control");
       foreach(Map el in Rows(Decode(snapshot),"controls"))if(Str(el,"kind")==kind)return (int)el["id"];
       throw new Exception(snapshot);
      };
      call("window_fill",new{id=find("Edit"),text="verified"});
      call("window_press",new{id=find("Button")});
     }
    });
    await Task.Delay(250);
    if(input.Text!="verified"||!clicked)throw new Exception("Desktop actions failed");
    Console.WriteLine("Desktop scoped fixture, password exclusion, fill + press PASS");
   }
   var lane86b=BeginOutput(mq);
   Connect(new Map{{"autoTask",tid},{"id","chart"}});
   var bindings=Bindings(mq);int calls=0;
   await Task.Run(()=>ReplayWorker(mq,bindings));
   var session=CliTurns(mq,bindings,"worker","mock",(k,t)=>{},(role,context)=>{
    if(calls>0&&!context.Contains(".png"))throw new Exception("Missing history");
    calls++;
    return new{model="local",usage=new{total_tokens=7},content=calls==3?"delivered":"CW_TOOL "+Encode(new{name="cw0_bar_chart",arguments=new{title="Round "+calls,labels=new[]{"test"},values=new[]{calls}}})};
   });
   if(calls!=3||Str(Decode(Encode(session)),"content")!="delivered"||!Encode(session).Contains("21"))throw new Exception("CLI tool turns");
   haltTools=true;
   var stopped=CliTurns(mq,bindings,"worker","mock",(k,t)=>{},(role,context)=>{calls++;return null;});
   haltTools=false;
   if(calls!=3||!Encode(stopped).Contains("failure"))throw new Exception("Stop CLI");
   if(Rows(Decode(Encode(EndOutput(mq))),"files").Length!=3)throw new Exception("CLI outputs");
   Console.WriteLine("CLI multi-round tool results, usage and stop PASS");

   var test86=Decode(Encode(new{task=Guid.NewGuid().ToString(),expected=target,approved=true,key="test-only",model="continue86",provider="DeepSeek",role="worker",prompt="text",autoContinue=true,outputLimit=6144,index=3}));
   var outDir86=BeginOutput(test86);
   foreach(var provider86 in new[]{"DeepSeek","Claude"}){
    test86["provider"]=provider86;
    var pass=Decode(Encode(Model(test86,(k,t)=>{})));
    if(Str(pass,"content")!="Part-one overlap-second-part done"||Str(Part(pass,"usage"),"total_tokens")!="15"||Str(pass,"continued")!="2")throw new Exception("Continuation and dedup "+Encode(pass));
   }
   test86["model"]="continue86-fail";
   var fail86=Decode(Encode(Model(test86,(k,t)=>{})));
   if(Str(fail86,"partial")!="Part-one overlap-"||!Str(fail86,"failure").Contains("disconnect"))throw new Exception("Lost partial");
   test86["autoContinue"]=false;
   if(Str(Decode(Encode(Model(test86,(k,t)=>{}))),"continued")!="0")throw new Exception("Unexpected paid continuation");
   if(Rows(Decode(Encode(EndOutput(test86))),"files").Length!=2||File.ReadAllText(Directory.GetFiles(outDir86,"Partial-*.md")[0])!="Part-one overlap-")throw new Exception("Partial MD");
   Console.WriteLine("API capacity, two continuations, dedup, usage, disconnect, disabled and partial Markdown PASS");
   File.Copy(Directory.GetFiles(lane86b,"Chart-*.png")[0],"sample-chart.png",true);
   Console.WriteLine("MCP stdio discovery + two mock model protocols + real PNGs PASS");
   await web.ExecuteScriptAsync(@"linkService(0);window.tempRoster=roster;roster=[{p:'Antigravity',model:'gemini-4-hydrogen-medium'},{p:'DeepSeek',model:'deepseek-flash'},{p:'Codex',model:'gpt-6.3-astra'},{p:'GLM',model:'glm-5'},{p:'Claude',model:'sonnet'}];draft='根据本周的练习记录绘制图表，并整理一份小结。';go(0);busy=true;current={online:true,members:roster,team:roster.map(m=>m.p),steps:[{index:0,usage:{total_tokens:1234},ms:8600}]};active.add(1);active.add(2);live={1:{start:Date.now()-5300,action:'MCP · ChordWeave / bar_chart',events:[],tokens:402},2:{start:Date.now()-3200,action:'正在输出',events:[]}};render()");
   await WaitFor("document.querySelectorAll('.part').length===5 && !linking");
   await Shot("progress");
   await web.ExecuteScriptAsync("showVoice(1);go(6);go(0)");
   await WaitFor("document.querySelector('.partDetail') && document.documentElement.scrollWidth<=innerWidth");
   await web.ExecuteScriptAsync("roster=window.tempRoster;busy=false;current=null;live={};active.clear();draft='';openedVoice=-1;go(5)");


   Console.WriteLine("Missing output guard and saved path PASS");
   await web.ExecuteScriptAsync("setLanguage(true)");
   await WaitFor("english && document.documentElement.lang==='en'");
   if(!English||Text!="ChordWeave"||!File.Exists(Path.Combine(folder,"english.flag")))throw new Exception("English preferences");
   await WaitFor("Array.from($('language').options,o=>o.text).join('|')==='简体中文|English'");
   if(!tray.Visible||tray.ContextMenuStrip.Items[1].Text!="Quit")throw new Exception("Tray startup/language");
   await Shot("enGeneral");
   await web.ExecuteScriptAsync(@"window.audit=()=>{
     const root=$('modal').open?$('modal'):document.body
     let strings=[root.innerText.split(outputDir).join('').replace(""简体中文"",""""),...[...root.querySelectorAll('[placeholder],[aria-label],[title]')].map(el=>[el.placeholder,el.title,el.ariaLabel].join(' '))]
     const bad=strings.join('\n').split('\n').filter(s=>/[\u4e00-\u9fff]/.test(s))
     if(bad.length)throw Error('Chinese UI text: '+bad.join(' | '))
     if(document.documentElement.scrollWidth>innerWidth+1)throw Error('Horizontal overflow')
   };window.auditUI=async()=>{
     try{
      audit()
      for(let i=0;i<7;i++){
       go(i);audit()
       if(i===0){editMember(1);audit();closePop();materials();audit();closePop()}
       if(i===1){edit(-1);audit();closePop()}
       if(i===3){chooseRecord();audit();closePop()}
       if(i===4){for(let j=0;j<providers.length;j++){selectProvider(j);audit()}}
      }
      about();audit();closePop();openFeedback();audit();closePop();go(0);$('draft').value='Keep my draft';updateDraft();go(5);showSection(1);audit()
      window.auditPass=true
     }catch(e){window.auditError=e.message}
   };auditUI()");
   await WaitFor("window.auditPass||window.auditError");
   Console.WriteLine(await web.ExecuteScriptAsync("[window.auditPass,window.auditError]"));
   await WaitFor("window.auditPass");
   await web.ExecuteScriptAsync("example();start()");
   await WaitFor("current && current.steps.length===3 && !busy && state.rev===1");
   Console.WriteLine(await web.ExecuteScriptAsync("current.steps[2].findings"));
   await web.ExecuteScriptAsync("try{audit();window.resultOK=true}catch(e){window.auditError=e.message}");
   Console.WriteLine(await web.ExecuteScriptAsync("[window.resultOK,window.auditError]"));
   await WaitFor("window.resultOK");
   await web.ExecuteScriptAsync("window.scrollTo(0,0)");
   AcpReplay();
   await WaitFor("(()=>{let r={members:[{},{},{job:'translate'},{}],task:'translate'},t=[];routeExtras(r,t,Array.from({length:30},(_,i)=>({name:i===29?'translate':'misc',service:'demo'})));return t.length===24&&r.skippedTools===6&&t[0].worker===2&&t[0].name==='translate'})()");

   await WaitFor("acpFlags.Codex&&acpFlags.Antigravity&&permission==='smart'");
   await web.ExecuteScriptAsync("showSection(0);changePolicy('ask')");
   await WaitFor("!acpBusy&&permission==='ask'&&$('policy').options.length===3");
   if(Policy()!="ask"||!NeedsApproval("ask","office")||NeedsApproval("smart","office")||!NeedsApproval("smart","desktop")||NeedsApproval("full","desktop"))throw new Exception("Policy");
   await web.ExecuteScriptAsync("changePolicy('smart')");
   await WaitFor("!acpBusy&&permission==='smart'");
   await web.ExecuteScriptAsync("window.scrollTo(0,document.body.scrollHeight)");
   await Shot("policy");
   await web.ExecuteScriptAsync("window.scrollTo(0,0)");

   await web.ExecuteScriptAsync("showSection(0);setAcp(1,'acp')");
   await WaitFor("!acpBusy&&acpFlags.Codex");
   if(!AcpOn("Codex"))throw new Exception("ACP flag");
   await web.ExecuteScriptAsync("setAcp(1,'native')");
   await WaitFor("!acpBusy&&!acpFlags.Codex");
   if(AcpOn("Codex"))throw new Exception("Restore native");
   await web.ExecuteScriptAsync("showSection(1)");
   await Shot("enDiagnostics");
   await web.ExecuteScriptAsync("go(0)");
   await WaitFor("online && draft==='Keep my draft'");
   await web.ExecuteScriptAsync("state.runs=[];draft='';render();save()");
   await WaitFor("state.rev===2");
   await Shot("english");
   await web.ExecuteScriptAsync("try{draft='Test assignment';render();start();audit();window.previewOk=true}catch(e){window.auditError=e.message}");
   Console.WriteLine(await web.ExecuteScriptAsync("[window.previewOk,window.auditError]"));
   await WaitFor("window.previewOk");
   await web.ExecuteScriptAsync("closePop();draft='';pending=null");

   await web.ExecuteScriptAsync("go(5);setLanguage(false)");
   await WaitFor("!english");
   if(English||File.Exists(Path.Combine(folder,"english.flag")))throw new Exception("Chinese preferences");
   await web.ExecuteScriptAsync("showSection(1);draft='';current=null;render()");
   await Shot("zhDiagnostics");
   await web.ExecuteScriptAsync("example();start()");
   await WaitFor("current && current.steps.length===3 && !busy && state.rev===3");
   Console.WriteLine(await web.ExecuteScriptAsync("[current.status,current.steps[2].findings,skills.length]"));
   await web.ExecuteScriptAsync("downloadRun(current.id);go(1);edit(-1);$('memo').value='验证记忆';storeMem(-1)");
   await WaitFor("state.rev===4");
   await web.ExecuteScriptAsync("edit(0);$('memo').value='共享测试';storeMem(0)");
   await WaitFor("state.rev===5");
   if(!File.Exists(Path.Combine(folder,"record.json")))throw new Exception("Export");
   await web.ExecuteScriptAsync("go(4)");
   await Shot("models");
   await web.ExecuteScriptAsync(@"selectProvider(0);const field=$('secret');field.focus();document.execCommand('insertText',false,'  test-only  ');");
   await WaitFor("form.keys.OpenAI==='test-only' && !$('dotOpenAI').hidden");
   await web.ExecuteScriptAsync("document.querySelector('.panel .inputline button').click()");
   await WaitFor("cache.OpenAI?.ids.length===2 && !$('candidates').disabled && !loading.OpenAI");
   await web.ExecuteScriptAsync("clearKey();$('secret').value='test-only';document.querySelector('.panel .inputline button').click()");
   await WaitFor("cache.OpenAI?.ids.length===2 && !loading.OpenAI");
   await web.ExecuteScriptAsync(@"clearKey();selectProvider(6);$('ws').value='ws-test';$('ws').dispatchEvent(new Event('input'));");
   await WaitFor("form.ws==='ws-test' && $('hostname').textContent.startsWith('ws-test.')");
   await web.ExecuteScriptAsync("selectProvider(0)");
   Console.WriteLine("Real input, button fetch, silent fill and workspace PASS");
   await web.ExecuteScriptAsync(@"window.dragTest=async()=>{
    const row=p=>document.querySelector('[data-source='+p+']')
    const point=p=>row(p).getBoundingClientRect().top+12
    const emit=(type,p)=>row(p).dispatchEvent(new PointerEvent(type,{bubbles:true,clientX:290,clientY:point(p),pointerId:20,isPrimary:true,button:0}))
    emit('pointerdown','GLM')
    await new Promise(r=>setTimeout(r,430))
    emit('pointermove','OpenAI');emit('pointerup','OpenAI')
    await savingRanks
    const saved=(await api('init')).ranks
    if(saved.order[0]!=='GLM')throw Error('persist order')
    selectProvider(1);$('secret').value='test-only';$('secret').dispatchEvent(new Event('input'));await pull()
    if(ordered()[0]!=='GLM')throw Error('list is not validation')
    await requestModel(true)
    if(ordered()[0]!=='Gemini')throw Error('priority')
    selectProvider(4);$('secret').value='test-only';$('secret').dispatchEvent(new Event('input'));await pull();chooseId('beta-chat');await requestModel(true)
    if($('candidates').options[1].value!=='beta-chat')throw Error('candidate rank')
    window.sortOK=true
   };dragTest().catch(e=>window.sortError=e.message)");
   await WaitFor("window.sortOK||window.sortError");
   Console.WriteLine(await web.ExecuteScriptAsync("[window.sortOK,window.sortError,ordered()]"));
   await WaitFor("window.sortOK");
   await Shot("ranked");
   if(KeyVault.Read(folder)["DeepSeek"]!="test-only")throw new Exception("Auto save failed");
   await web.ExecuteScriptAsync("chooseId('deepseek-flash');editInfo()");
   await WaitFor("modelName('DeepSeek','deepseek-flash')==='DeepSeek-V4.1-Flash' && $('meta-context').placeholder==='1048576'");
   await Shot("details");
   await web.ExecuteScriptAsync(@"window.regDone=false;(async()=>{ $('meta-name').value='Custom'; await saveInfo(false); await pull();let a=await api('init');if(a.registry['DeepSeek|deepseek-flash'].custom.name!=='Custom'||form.models.DeepSeek!=='deepseek-flash')throw Error('registry');editInfo();await saveInfo(true);window.regDone=true})().catch(e=>window.regError=e.message)");
   await WaitFor("window.regDone && modelName('DeepSeek','deepseek-flash')==='DeepSeek-V4.1-Flash'");
   await Shot("registry");
   await web.ExecuteScriptAsync("setPriority(false);reorder('Kimi','GLM');window.custom=ordered()[0];setPriority(true);resetRanks()");
   await WaitFor("window.custom==='Kimi' && ordered()[0]==='Gemini'");
   Console.WriteLine(await web.ExecuteScriptAsync("document.querySelectorAll('.sources button').length"));
   await web.ExecuteScriptAsync(@"window.allDone=false;(async()=>{
   for(let i=0;i<providers.length;i++){
    selectProvider(i);if(client(provider)){
     if($('secret'))throw Error('client key field')
     await pull();chooseId(cache[provider].ids[0]);await requestModel(true)
     if(!verified[provider]||keys[provider])throw Error('client route')
     continue
    }
    if(provider==='Qwen')$('ws').value='ws-sample';
    $('secret').value='  test-only  ';$('secret').dispatchEvent(new InputEvent('input',{inputType:'insertFromPaste',bubbles:true}));
    if(form.keys[provider]!=='test-only')throw Error('paste input '+provider)
    document.querySelector('.panel .inputline button').click()
    while(loading[provider])await new Promise(resolve=>setTimeout(resolve,10))
    if(!cache[provider]?.ids.length)throw Error('catalog '+provider)
    if(provider==='Gemini'&&form.models.Gemini!=='gemini-demo')throw Error('autofill')
    if(provider==='OpenAI'&&cache.OpenAI.ids.length!==2)throw Error('filter')
    chooseId(cache[provider].ids[0]);await requestModel(true)
    if(!verified[provider])throw Error('probe '+provider)
    if(provider==='GLM'){chooseId('glm-manual');await pull();if(form.models.GLM!=='glm-manual')throw Error('overwrite')}
   }
   selectProvider(0);await setModels();window.allDone=true
   })().catch(e=>window.testError=e.message)");
   await WaitFor("state.rev===6 && Object.keys(verified).length===13");
   await web.ExecuteScriptAsync("go(0)");
   await WaitFor("document.querySelectorAll('.voice').length===3");
   await CheckNotes(3);
   await Shot("trio");
   await web.ExecuteScriptAsync("go(4);selectProvider(10)");
   await WaitFor("verified.Codex.evidence.accepted==='gpt-demo' && !verified.Codex.actual && $('feedback').textContent.includes('未收到改道通知') && $('feedback').textContent.includes('合计 11')");
   await Shot("codex");
   await web.ExecuteScriptAsync("delete verified.Codex;feedback()");
   await WaitFor("$('feedback').textContent.includes('上次成功记录')");
   await web.ExecuteScriptAsync("selectProvider(11)");
   await WaitFor("verified.Antigravity.actual==='gemini-revision' && verified.Antigravity.evidence.accepted==='gemini-demo' && $('feedback').textContent.includes('gemini-revision')");
   await Shot("google");
   await web.ExecuteScriptAsync("go(0);window.oldRoster52=roster;roster=[{p:'Antigravity',model:'gemini-demo'},{p:'Antigravity',model:'gemini-demo'},{p:'Codex',model:'gpt-demo'}];$('draft').value='demo';start();pending.filesEnabled=true");
   await WaitFor("instructions(pending,0).includes('仅输出文本') && instructions(pending,1).includes('生成文件')");
   await web.ExecuteScriptAsync("closePop();pending=null;roster=oldRoster52;draft='';render()");
   await web.ExecuteScriptAsync("window.agyNoFinal=modelReceipt('gemini-4-hydrogen-low','',{provider:'Antigravity',accepted:'gemini-4-hydrogen-low'},{total_tokens:10729,input_tokens:10698,output_tokens:31,thinking_tokens:29})");
   await WaitFor("agyNoFinal.includes('最终响应未披露模型 ID') && agyNoFinal.includes('10,729') && agyNoFinal.includes('29')");
   var folderId=Guid.NewGuid().ToString();var images=TaskDir(folderId);Directory.CreateDirectory(images);
   using(var bmp=new System.Drawing.Bitmap(5,5))bmp.Save(Path.Combine(images,"demo.png"),System.Drawing.Imaging.ImageFormat.Png);
   if(!Json().Serialize(FilesFor(images)).Contains("demo.png")||!ImageData(images,"demo.png").StartsWith("data:image/png;base64,"))throw new Exception("Image preview");
   bool traversal=false;try{ImageData(images,"../demo.png");}catch(IOException){traversal=true;}
   if(!traversal)throw new Exception("Image path");
   Console.WriteLine("AGY init-only evidence and image preview PASS");
   await web.ExecuteScriptAsync("go(0);window.originalTeam=roster;roster=[{p:'Codex',model:'gpt-demo'},{p:'Antigravity',model:'gemini-demo'},{p:'Codex',model:'gpt-demo'}];$('draft').value='Client route test';start()");
   await WaitFor("$('modal').open && $('modal').textContent.includes('客户端任务 3') && $('modal').textContent.includes('确认发送并开始')");
   await web.ExecuteScriptAsync("closePop();pending=null;roster=window.originalTeam;draft='';render()");
   await web.ExecuteScriptAsync("go(0)");
   await web.ExecuteScriptAsync(@"window.setupError='';(async()=>{
    async function change(i,p,id,job){
     editMember(i);$('platform').value=p;changePlatform();$('memberId').value=id;$('job').value=job;await commitMember(false)
    }
    await change(0,'OpenAI','gpt-demo','');
    await change(1,'Gemini','gemini-demo','提取需求');
    await change(2,'Claude','claude-demo','');
    await change(-1,'GLM','glm-demo','核对数据');
    await change(-1,'OpenAI','gpt-mini-demo','补充测试');
    await change(-1,'Grok','extra','');editMember(4);await commitMember(true)
    window.readyTeam=true
   })().catch(e=>window.setupError=e.message)");
   await WaitFor("window.readyTeam && roster.length===5 && state.rev===13");
   await CheckNotes(5);
   await Shot("team");
   await web.ExecuteScriptAsync("editMember(2)");
   await Shot("edit");
   await web.ExecuteScriptAsync("closePop();materials();setSharing(false);document.querySelectorAll('.choice input')[0].click();document.querySelectorAll('.choice input')[1].click();closePop()");
   await Task.Delay(180);
   await web.ExecuteScriptAsync("$('draft').value='协作测试';updateDraft();start()");
   await WaitFor("pending && pending.memories[0]==='共享测试' && pending.skills.length===1 && $('modal').open");
   await web.ExecuteScriptAsync("run()");
   await WaitFor("current && current.steps.length===5 && !busy && state.rev===14");
   Console.WriteLine(await web.ExecuteScriptAsync("[current.status,current.steps.map(x=>x.agent_id),current.steps.map(x=>x.requestedModel)]"));
   await web.ExecuteScriptAsync("let altered=structuredClone(current);altered.steps[2].findings=['wrong'];verify(altered).catch(()=>window.rejected=true);verify(state.runs[1]).then(()=>window.oldOk=true);init().then(()=>window.readyAgain=true)");
   await WaitFor("window.readyAgain && window.oldOk && window.rejected && roster.length===5 && state.runs.length===2 && state.mem[0].text==='共享测试' && current.status==='复核完成'");
   await WaitFor("current.steps[3].requestedModel==='gpt-mini-demo' && handoff(current,4).includes('执行 3交接内容') && !handoff(current,3).includes('执行 1交接内容')");
   await web.ExecuteScriptAsync("go(5);saveClose(1)");
   await WaitFor("closeToTray");
   await Shot("preferences");
   Close();
   if(!tray.Visible||Visible||IsDisposed||!File.Exists(Path.Combine(folder,"close-to-tray.flag")))throw new Exception("Close handling");
   RestoreWindow();
   await web.ExecuteScriptAsync("saveClose(0)");
   await WaitFor("!closeToTray");
   if(!tray.Visible||!Visible||File.Exists(Path.Combine(folder,"close-to-tray.flag")))throw new Exception("Restore");
   Console.WriteLine("Window close / restore PASS");
   if(File.ReadAllText(Path.Combine(folder,"model-order.json")).Contains("test-only"))throw new Exception("key in order");
   if(File.ReadAllText(db).Contains("test-only"))throw new Exception("secret in file");
   await web.ExecuteScriptAsync("go(2)");
   await WaitFor("document.querySelectorAll('.library article').length===skills.length");
   await Shot("library");
   await web.ExecuteScriptAsync("filterRows('agent-browser');window.found=Array.from(document.querySelectorAll('.library article')).some(x=>x.hidden);filterRows('')");
   await WaitFor("window.found");
   Size=MinimumSize;
   await Task.Delay(250);
   await web.ExecuteScriptAsync("go(5);showSection(1);draft='';current=null;render();window.scrollTo(0,0)");
   await WaitFor("document.documentElement.scrollWidth<=innerWidth && document.querySelector('.pad .primary').getBoundingClientRect().bottom<=innerHeight");
   await Shot("compact");
   await web.ExecuteScriptAsync("go(0);slide(1)");
   await WaitFor("$('rail').scrollWidth>$('rail').clientWidth && document.documentElement.scrollWidth<=innerWidth");
   await CheckNotes(5);
   await Shot("narrowTeam");
   await web.ExecuteScriptAsync("let orig=roster.slice();roster=[orig[0],...Array.from({length:20},()=>orig[1]),orig.at(-1)];render();draft='规模测试';$('draft').value=draft;start();run()");
   await WaitFor("!busy && current?.steps.length===22 && current.status==='复核完成' && state.rev===15");
   await CheckNotes(22);
   Console.WriteLine("22-agent run PASS");
   await web.ExecuteScriptAsync("$('draft').value='取消测试';start();run();cancelRun()");
   await WaitFor("!busy && current?.status==='已停止' && current.steps.length<=1 && state.rev===16");
   Console.WriteLine("Stop PASS");
   await web.ExecuteScriptAsync("go(4);selectProvider(6);clearKey()");
   await WaitFor("!cache.Qwen && !keys.Qwen && !verified.Qwen && document.documentElement.scrollWidth<=innerWidth");
   await Shot("narrow");
   var savedKeys=KeyVault.Read(folder);
   if(savedKeys.Count!=9||savedKeys.ContainsKey("Qwen")||File.ReadAllText(KeyVault.Location(folder)).Contains("test-only"))throw new Exception("Vault check failed");
   await web.ExecuteScriptAsync("keys={};form=null;window.ranksReady=false;init().then(()=>window.keyRestored=true)");
   await WaitFor("window.keyRestored && keys.DeepSeek==='test-only' && !keys.Qwen && form.keys.Gemini==='test-only'");
   Console.WriteLine("Encrypted reload and per-provider removal PASS");
   await web.ExecuteScriptAsync("go(3);openRun(0)");
   await WaitFor("$('modal').open");
   await web.ExecuteScriptAsync("closePop();go(0);draft='';newTask()");
   Size=new System.Drawing.Size(1120,780);
   await web.ExecuteScriptAsync(@"window.confirm=()=>true;newTask();window.before5=state.runs.length;
    roster=[{p:'OpenAI',model:'gpt-demo'},{p:'Antigravity',model:'gemini-demo'},{p:'DeepSeek',model:'truncate-demo'}];
    $('draft').value='核验复核流程与输出文件';updateDraft();start();if($('fileMode'))throw Error('unexpected checkbox');run();go(5);showSection(3)");
   await WaitFor("!busy && page===5 && section===3 && current.steps.length===2 && current.error.includes('finish_reason=length') && current.error.includes('26000') && current.failures[0].partial==='partial' && current.files.some(f=>f.name.startsWith('Partial-')) && state.rev===17");
   await web.ExecuteScriptAsync(@"quota(10);(async()=>{
     current.filesEnabled=false;current.files=[];delete current.outputDir;delete current.fileStart
     for(const s of current.steps)s.handoff_sha256=await hash(JSON.stringify([instructions(current,s.index),handoff(current,s.index),s.requestedModel]))
     await verify(current,true);window.previous5=JSON.stringify(current.steps)
    })()");
   await WaitFor("window.previous5");
   await WaitFor("$('qCodex').textContent==='80%'");
   await Shot("usage");
   await web.ExecuteScriptAsync("go(3);openRun(0)");
   await Shot("retry");
   await web.ExecuteScriptAsync("chooseReviewer(0);$('reviewM').value='deepseek-flash';retryReview(0,true)");
   await WaitFor("!busy && current.steps.length===3 && state.rev===18 && current.status==='复核完成' && current.files.length===1 && JSON.stringify(current.steps.slice(0,2))===previous5 && state.runs.length===before5+1");
   await web.ExecuteScriptAsync("go(3)");
   await Shot("history");
   var reports=Directory.GetFiles(target,"Review-*.md",SearchOption.AllDirectories);
   if(reports.Length<3||Directory.GetDirectories(target).Length<1||File.ReadAllText(Path.Combine(target,"old.txt"))!="keep")throw new Exception("Wrong output destination");
   var other=Directory.CreateDirectory(Path.Combine(folder,"new folder")).FullName;
   StoreOutput(other);
   var savedRun=(Map)Rows((Map)Json().DeserializeObject(Read()),"runs")[0];
   if(HistoryDir(new Map{{"task",Str(savedRun,"id")}})!=Str(savedRun,"outputDir"))throw new Exception("history location changed");
   var resume86=new Map{{"task",Str(savedRun,"id")},{"expected",target},{"resume",Str(savedRun,"outputDir")}};
   StoreOutput(target);
   if(BeginOutput(resume86)!=Str(savedRun,"outputDir"))throw new Exception("Retry must reuse output directory");
   EndOutput(resume86);StoreOutput(other);
   Console.WriteLine("Dated output, existing files, retry and historical path PASS");
   await web.ExecuteScriptAsync("changeTask(0,false)");
   await WaitFor("!writing && state.rev===19 && state.runs[0].archived && !liveOnly().includes(state.runs[0])");
   await web.ExecuteScriptAsync("go(5);showSection(2)");
   await WaitFor("document.querySelectorAll('.entry').length===1");
   await Shot("archive");
   await web.ExecuteScriptAsync("filterRows('no-such-title-500')");
   await WaitFor("document.querySelector('.entry').getBoundingClientRect().width===0");
   await web.ExecuteScriptAsync("filterRows('')");
   await web.ExecuteScriptAsync("openRun(0)");
   await WaitFor("$('modal').open && $('modal').textContent.includes('Review-')");
   await web.ExecuteScriptAsync("closePop()");
   await web.ExecuteScriptAsync("changeTask(0,false)");
   await WaitFor("!writing && state.rev===20 && !state.runs[0].archived");
   await web.ExecuteScriptAsync("go(3);changeTask(0,true)");
   await WaitFor("!writing && state.rev===21 && state.runs.length===before5 && !md('<script>bad</script>').includes('<script>')");
   Console.WriteLine("Antigravity, review retry, background, files, markdown, archive, restore, delete PASS");
   await web.ExecuteScriptAsync("go(5);setLanguage(true)");
   await WaitFor("english");
   await web.ExecuteScriptAsync("go(4)");
   await Shot("enNarrow");await web.ExecuteScriptAsync("init().then(()=>window.fresh60=true)");await WaitFor("window.fresh60");
   await web.ExecuteScriptAsync("state.toolMode='manual';keys.DeepSeek='test-only';roster=[{p:'DeepSeek',model:'demo'},{p:'DeepSeek',model:'chart-test'},{p:'DeepSeek',model:'demo'}];go(0);$('draft').value='bar chart';start()");
   await WaitFor("!$('shareMcp') && pending.creation.mode==='smart'");
   await web.ExecuteScriptAsync("run()");
   await WaitFor("!busy && !writing && current?.steps?.length===3 && current.steps[1].usage.total_tokens===8 && current.files.some(f=>f.name.endsWith('.png')) && current.steps[1].events.filter(e=>e.kind!=='phase').length===2&&current.steps[1].events.some(e=>e.kind==='phase')");
   Console.WriteLine("WebView MCP automatic, dispatch, handoff and PNG tracking PASS");
   await web.ExecuteScriptAsync("go(6)");
   await WaitFor("!document.querySelector('.toolset')&&!writing&&document.querySelector('.autoServices')");
   await web.ExecuteScriptAsync("go(0);editArt();chooseArt(2);$('artName').value='Night';keepArt()");
   await WaitFor("!writing&&state.artLibrary?.length===1");
   await web.ExecuteScriptAsync("$('artDefault').checked=true;applyArt()");
   await WaitFor("!writing&&!$('modal').open&&state.defaultArt?.layout==='split'");
   await web.ExecuteScriptAsync("newTask();$('draft').value='bar chart';start()");
   await WaitFor("pending?.creation?.mode==='smart' && !$('shareMcp')");
   await web.ExecuteScriptAsync("run()");
   await WaitFor("!busy && !writing && current?.steps?.length===3 && current.routing?.chart===1 && current.design?.paper==='#111933' && connections.size===0 && current.files.some(f=>f.name.endsWith('.png'))");
   await web.ExecuteScriptAsync("verify(current).then(()=>window.ok62=true)");
   await WaitFor("window.ok62 && current.deliverables.some(f=>f.name.endsWith('.png')) && handoff(current,2).includes('png')");
   var latest=Decode(Read());
   var item=(Map)Rows(latest,"runs")[0];
   var png=Array.Find(Rows(item,"files"),v=>Str((Map)v,"name").EndsWith(".png"));
   using(var image=new System.Drawing.Bitmap(Path.Combine(Str(item,"outputDir"),Str((Map)png,"name")))){
    if(image.GetPixel(50,8).ToArgb()!=System.Drawing.Color.FromArgb(17,25,51).ToArgb())throw new Exception("Style missing in file");
   }
   Console.WriteLine("Style library, smart assignment, new task default, PNG pixels and integrity PASS");

   await web.ExecuteScriptAsync("artDraft={...preset(0),auto:true};roster=['director-test','demo','demo','demo'].map(model=>({p:'DeepSeek',model}));go(0);$('draft').value='poster';start();run()");
   await WaitFor("!busy&&!writing&&current?.designSource==='lead'&&current.steps.length===4&&connections.size===0&&current.design.accent==='#872211'&&current.routing.office.join(',')==='1,2'&&current.routing.chart===2&&!current.routing.invalid&&instructions(current,2).includes('SimSun')&&!current.steps[0].findings[0].includes('CW_PLAN')");
   await web.ExecuteScriptAsync("verify(current).then(()=>window.directorOK=true);go(6)");
   await Task.Delay(250);
   Console.WriteLine(await web.ExecuteScriptAsync("[directorOK,writing,linking,state.toolMode,state.rev,document.querySelector('.msg')?.textContent]"));
   await WaitFor("window.directorOK && !writing && !document.querySelector('.toolset')");
   await web.ExecuteScriptAsync("init().then(()=>window.modesOK=!document.querySelector('.toolset')&&state.defaultArt.layout==='split')");
   await WaitFor("window.modesOK");
   Console.WriteLine("Lead style, multiple worker routing, reload and mode switch PASS");
   await web.ExecuteScriptAsync(@"window.confirm=()=>true;window.restorePool={ranks,verified,keys,registry};ranks={order:providers,first:true,used:{Codex:['gpt-code'],DeepSeek:['analyst'],Claude:['editor'],GLM:['no-key']}};verified={};keys={Claude:'test-only',DeepSeek:'test-only'};registry={'Codex|gpt-code':{custom:{strength:'coding'}},'DeepSeek|analyst':{custom:{strength:'planning'}},'Claude|editor':{custom:{strength:'review'}}};roster=['old','old2','old3'].map((model,i)=>({p:'DeepSeek',model,job:i===1?'coding':''}));go(0);$('draft').value='Build a web app';updateDraft();arrangeTeam()");
   await WaitFor("!writing&&arrangement&&roster.map(x=>x.p).join(',')==='DeepSeek,Codex,Claude'&&roster[1].job==='coding'&&eligibleModels().length===3&&document.documentElement.scrollWidth<=innerWidth");
   await web.ExecuteScriptAsync("assignmentDetails();audit();closePop();undoTeam()");
   await WaitFor("!writing && !arrangement && roster[0].model==='old' && roster[1].model==='old2'");
   await web.ExecuteScriptAsync("failedChecks.add('Codex|gpt-code');arrangeTeam()");
   await WaitFor("!writing&&arrangement?.reused&&!roster.some(m=>m.p==='Codex')&&roster[0].p!==roster[2].p");
   await web.ExecuteScriptAsync("editMember(1);$('memberId').value='custom-override';commitMember(false)");
   await WaitFor("!writing&&!arrangement&&roster[1].model==='custom-override'");
   await web.ExecuteScriptAsync("failedChecks.clear();({ranks,verified,keys,registry}=window.restorePool)");
   Console.WriteLine("Verified roster, role fit, exclusion, fallback, undo and manual override PASS");

   Size=new System.Drawing.Size(1140,800);
   await web.ExecuteScriptAsync(@"uiLang(false);go(0);ranks={order:providers,used:{Kimi:['kimi-k3','kimi-k3.1-pro']}};keys={Kimi:'test-only'};verified={};state.models.Kimi='kimi-k3';roster=[0,1,2].map(()=>({p:'Kimi',model:'kimi-k3',job:''}));window.choose0=()=>suggestRoster(roster,eligibleModels(),'').result[0].model;capabilityPage()");
   await WaitFor("choose0()==='kimi-k3.1-pro' && $('profileModel')");
   await WaitFor("autoRatings({model:'gemini-unknown'}).speed===3 && autoRatings({model:'gpt-mini'}).speed===4 && autoRatings({model:'gpt-6.3-astra'}).planning===5 && !autoRatings({model:'gpt-6.3-astra-other'}).planning");
   await WaitFor("suggestRoster([{...roster[0],locked:true},...roster.slice(1)],eligibleModels(),'').result[0].model==='kimi-k3'");
   await Shot("abilities");
   await web.ExecuteScriptAsync("$('rating2').value='5';$('strategyEdit').value='3';commitCapabilities()");
   await WaitFor("!writing&&abilityDB.strategy===3&&choose0()==='kimi-k3'");
   await web.ExecuteScriptAsync("setStrategy(1)");
   await WaitFor("!writing&&choose0()==='kimi-k3.1-pro'&&abilityDB.strategy===1");
   if(!File.ReadAllText(Path.Combine(folder,"capabilities.json")).Contains("kimi-k3"))throw new Exception("No capability profile");
   Console.WriteLine("K3.1 Pro vs K3, cost and quality policy persistence PASS");
   var inspectFolder=Directory.CreateDirectory(Path.Combine(folder,"proof")).FullName;
   string inspectID=Guid.NewGuid().ToString();
   using(var pipe=new McpPipe(System.Windows.Forms.Application.ExecutablePath,new[]{"--local-service","office"},inspectFolder)){
    Func<string,object,string> produce=(t,a)=>{
     var res=pipe.Call("tools/call",new{name=t,arguments=a});
     var value=Str((Map)Rows(res,"content")[0],"text");
     if(Str(res,"isError")=="True")throw new Exception(value);return value;
    };
    var items=new object[]{new{kind="ellipse",x=8,y=12,width=41,height=73,color="#e45749"},new{kind="text",x=45,y=25,width=50,height=42,color="#151823",size=58,text="四季声景"}};
    var pitch=new{background="#fff5e1",elements=items};
    string deck=produce("ppt_create",new{slides=new[]{pitch,pitch}});
    if(File.Exists(@"demo\Concert.pptx")){File.Copy(@"demo\Concert.pptx",Path.Combine(inspectFolder,"Concert.pptx"));deck="Concert.pptx";}
    string doc=produce("word_create",new{title="Title",sections=new[]{new{heading="H",text="Body"}}});
    string sheet=produce("excel_create",new{rows=new object[]{new[]{"A","B"},new[]{1,2}}});
    string post=produce("poster_create",pitch);
    File.WriteAllText(Path.Combine(inspectFolder,"notes.md"),"# 四季声景\n\n**演出安排**\n- 春日序曲\n- 夏夜音乐会\n<script>alert(1)</script>");
    var fake=new{id=inspectID,task="双场音乐会海报与演示文稿",outputDir=inspectFolder,online=true,steps=new object[0],team=new[]{"Kimi","Kimi","Kimi"},filesEnabled=true,files=new[]{new{name=deck,size=100},new{name=doc,size=100},new{name=sheet,size=100},new{name=post,size=100},new{name="notes.md",size=150}},status="Review complete"};
    await web.ExecuteScriptAsync("state.runs.unshift("+Encode(fake)+");save().then(()=>window.saved70=true)");
    await WaitFor("window.saved70");
    foreach(int j86 in new[]{0,1,2,4}){
     await web.ExecuteScriptAsync("closePop();view86(0,"+j86+")");
     await WaitFor(j86==4?"$('viewer86')?.innerText.includes('演出安排')&&!document.querySelector('#viewer86 script')":"document.querySelector('#viewer86 img')?.naturalWidth>0");
     if(j86==0||j86==4)await Shot(j86==0?"slides86":"markdown86");
    }
    await web.ExecuteScriptAsync("closePop()");
    Console.WriteLine("Local PPTX, DOCX, XLSX and sanitized Markdown viewer PASS");
    foreach(var fileName in new[]{doc,sheet,deck}){
     var thumb=Encode(PreviewPage(new Map{{"task",inspectID},{"name",fileName},{"page",0}}));
     if(!thumb.Contains("data:image/png"))throw new Exception("Preview failed");
    }
    await web.ExecuteScriptAsync("window.confirm=()=>true;ranks.used={Kimi:['vision-test']};inspectFile(0,0)");
    await WaitFor("$('proofImage')?.naturalWidth>0 && inspection.data.total===2");
    await Shot("review");
    StoreOutput(inspectFolder);
    await web.ExecuteScriptAsync("outputDir=inspection.r.outputDir;inspectFile(0,0)");
    await WaitFor("$('elementChoice')&&$('proofImage')?.naturalWidth>0");
    await web.ExecuteScriptAsync("document.querySelector('.tweak').open=true;$('elementChoice').value=inspection.data.objects.findIndex(o=>o.kind==='text');elementForm();editField('text','修改标题');editField('size',26);editField('color','#7B254A');editField('x',7);elementForm()");
    await Shot("tweak");
    await web.ExecuteScriptAsync("saveSlideCopy()");
    await WaitFor("inspection.f.name.startsWith('Edit-')&&inspection.data.text.includes('修改标题')&&inspection.data.objects.some(o=>o.color==='#7B254A'&&o.size===26&&Math.abs(o.x-7)<0.1)");
    if(!DocumentText(Path.Combine(inspectFolder,doc)).Contains("Body")||!DocumentText(Path.Combine(inspectFolder,sheet)).Contains("B"))throw new Exception("Office text import");
    if(DocumentText(Path.Combine(inspectFolder,deck)).Length<5)throw new Exception("PPT context");
    var origArgs=new Map{{"task",inspectID},{"name",deck},{"page",0},{"expected",inspectFolder},{"digest","wrong"}};
    if(Encode(PreviewPage(origArgs)).Contains("修改标题"))throw new Exception("Changed original");
    bool guard=false;try{AdjustSlide(origArgs);}catch(IOException){guard=true;}
    if(!guard||Directory.GetFiles(inspectFolder,"Edit-*.pptx").Length!=1)throw new Exception("Copy guard");
    Console.WriteLine("PPT local edit, reopened copy, protected original and changed-file rejection PASS");
    await web.ExecuteScriptAsync("$('proofNote').value='标题再向左移动';flipReview(1)");
    await WaitFor("inspection.page===1 && $('proofImage')?.naturalWidth>0");
    await web.ExecuteScriptAsync("aiProof()");
    await WaitFor("!writing&&inspection.check.pages[1]?.advice==='OK'");
    await web.ExecuteScriptAsync("$('proofNote').value='加大副标题';draftRevision()");
    await WaitFor("!writing&&!$('modal').open&&draft.includes('标题再向左移动')&&draft.includes('加大副标题')");
    Console.WriteLine("Free canvas, Office previews, vision mock and two-page revision PASS");
   }

   await web.ExecuteScriptAsync("closePop();window.confirm=()=>true;newTask();materials()");
   await WaitFor("$('materialsPanel')&&chosen.length===state.mem.length&&selected.length===skills.length");
   await web.ExecuteScriptAsync("setSharing(false)");
   await WaitFor("!chosen.length&&!selected.length");
   await web.ExecuteScriptAsync(@"setSharing(true);const dt82=new DataTransfer();dt82.items.add(new File(['context-82'],'材料.txt',{type:'text/plain'}));window.dispatchEvent(new DragEvent('drop',{dataTransfer:dt82,bubbles:true,cancelable:true}))");
   await WaitFor("!receiving&&attachments.length===1&&materialBundle().attachments[0].text==='context-82'&&selected.length===skills.length");
   await Shot("sharing82");
   await web.ExecuteScriptAsync("closePop();editArt();chooseArt(2);$('artName').value='自由排版';$('artFont').value='标题宋体，正文无衬线';$('artLayout').value='封面满版大图，正文左右交替';keepArt()");
   await WaitFor("!writing&&state.artLibrary[0].name==='自由排版'&&state.artLibrary[0].typography.includes('宋体')");
   await WaitFor("[0,1,2].every(i=>creationRole({creation:{...state.artLibrary[0],canvasVersion:3},members:[{},{},{}],design:{}},i).includes('封面满版大图'))");
   await Shot("creative82");
   await web.ExecuteScriptAsync("$('artName').value='自由排版2';updateStyle()");
   await WaitFor("!writing&&state.artLibrary[0].name==='自由排版2'");
   await web.ExecuteScriptAsync("$('artDefault').checked=true;applyArt()");
   await WaitFor("!writing&&state.defaultArt?.name==='自由排版2'");
   await web.ExecuteScriptAsync("editArt();manageStyles()");
   await Shot("manage82");
   await web.ExecuteScriptAsync("deleteStyle(0,true)");
   await WaitFor("!writing&&!state.defaultArt&&!state.artLibrary.some(x=>x.name==='自由排版2')");
   await web.ExecuteScriptAsync("(async()=>{for(let i=0;i<5;i++)await deleteStyle(i,false);closePop();await init();window.hidden82=true})()");
   await WaitFor("window.hidden82&&state.hiddenPalettes.length===5&&!state.defaultArt");
   await web.ExecuteScriptAsync("editArt();restoreStyles()");
   await WaitFor("!writing&&state.hiddenPalettes.length===0");
   await web.ExecuteScriptAsync("closePop();newTask()");
   await WaitFor("attachments.length===0&&selected.length===skills.length");
   Console.WriteLine("Drop, sharing, free typography and layout, style rename, delete, persistence and restore PASS");
   English=false;
   await web.ExecuteScriptAsync(@"closePop();uiLang(false);go(0);window.confirm=()=>true;tracks.clear();keys.DeepSeek='test-only';
    roster=['demo','demo','slow-83','demo'].map((model,i)=>({p:'DeepSeek',job:'job'+i,model,locked:i===2}));render();
    const rail83=$('rail').children, transfer83=new DataTransfer();
    rail83[2].dispatchEvent(new DragEvent('dragstart',{dataTransfer:transfer83,bubbles:true}));
    rail83[1].dispatchEvent(new DragEvent('drop',{dataTransfer:transfer83,bubbles:true,cancelable:true}));dragNote=-1");
   await WaitFor("!writing&&roster[1].job==='job2'&&roster[1].locked&&roster[2].job==='job1'&&roster[0].job==='job0'");
   await web.ExecuteScriptAsync(@"$('draft').value='春日摄影计划';start();window.first83=melodyId;window.id83=pending.id;run()");
   await WaitFor("busy&&live[1]&&current.steps.some(s=>s.index===2)");
   await web.ExecuteScriptAsync(@"newTask();roster=['demo','slow-83','demo'].map(model=>({p:'DeepSeek',model}));render();$('draft').value='整理读书笔记';start();window.second83=melodyId;window.idB=pending.id;run()");
   await WaitFor("busy&&live[1]&&jobs.size===2&&current.isolated&&jobs.get(first83).r.outputDir!==current.outputDir");
   await web.ExecuteScriptAsync("selectMelody(first83);openedVoice=1;live[1].last=Date.now()-70000;live[1].start=live[1].last;refreshBoard()");
   await WaitFor("!!document.querySelector('.stalled')");
   await Shot("parallel83");
   await web.ExecuteScriptAsync("stopPart(1);selectMelody(second83)");
   await WaitFor("!jobs.has(first83)&&state.runs.find(x=>x.id===id83)?.failures?.[0]?.index===1");
   await WaitFor("!busy&&!writing&&current.id===idB&&current.steps.length===3&&current.files.some(f=>f.name.startsWith('Review-'))");
   await web.ExecuteScriptAsync("selectMelody(first83)");
   await WaitFor("!!document.querySelector('.recover')&&current.steps.length===2&&!current.files.some(f=>f.name.startsWith('Review-'))");
   await web.ExecuteScriptAsync("$('result').scrollIntoView()");
   await Shot("recover83");
   await web.ExecuteScriptAsync("recoverPart(id83,1,true);$('reviewM').value='demo';recoverPart(id83,1)");
   await WaitFor("!busy&&!writing&&current.steps.length===4&&!current.error&&current.members[1].model==='demo'&&state.runs.filter(x=>x.id===id83).length===1");
   await web.ExecuteScriptAsync("verify(current).then(()=>window.recovered83=true)");
   await WaitFor("window.recovered83");
   Console.WriteLine("Drag reorder, simultaneous melodies, warning, isolated cancellation, replacement and review PASS");
   File.WriteAllText(ModePath,"smart");
   await web.ExecuteScriptAsync(@"newTask();roster=['demo','demo','demo'].map(model=>({p:'DeepSeek',model}));render();receiveFiles([new File(['a'.repeat(1600000)+'tail83'],'long83.txt')])");
   await WaitFor("!receiving&&attachments.length===1&&!!attachments[0].file");
   await web.ExecuteScriptAsync("closePop();$('draft').value='核对长文';start();window.doc83=pending.documents-1;run()");
   await WaitFor("!busy&&!writing&&current.documents>0&&current.steps.length===3&&!current.error");
   var rr83=(Map)Rows(Decode(Read()),"runs")[0];
   int doc83=(int)rr83["documents"]-1;
   if(!File.ReadAllText(PagePath(Str(rr83,"id"),doc83),System.Text.Encoding.Unicode).EndsWith("tail83"))throw new Exception("Lost end of large file");
   await web.ExecuteScriptAsync("changeTask(0,true)");
   await WaitFor("!writing&&!current");
   if(File.Exists(PagePath(Str(rr83,"id"),doc83)))throw new Exception("Orphaned shared file");
   Console.WriteLine("Large file streaming, all-role lookup and snapshot removal PASS");
   await web.ExecuteScriptAsync("newTask();roster=['demo','slow-83','demo'].map(model=>({p:'DeepSeek',model}));render();$('draft').value='restart';start();run()");
   await WaitFor("busy&&!!live[1]");
   await web.ExecuteScriptAsync("restartPart(1,true);$('reviewM').value='demo';restartPart(1)");
   await WaitFor("!busy&&!writing&&current.steps.length===3&&!current.error&&current.members[1].model==='demo'&&current.failures.length===1");
   Console.WriteLine("In-flight replacement PASS");
   if(File.Exists("sample84.pdf")&&!Encode(Preview84(Path.GetFullPath("sample84.pdf"))).Contains("ChordWeave pdf text"))throw new Exception("PDF preview");
   if(File.Exists("sample84.tar")&&Rows(Decode(Encode(Preview84(Path.GetFullPath("sample84.tar")))),"docs").Length!=1)throw new Exception("TAR preview");
   var testArchive=Path.Combine(folder,"技术笔记.zip");
   using(var archive=System.IO.Compression.ZipFile.Open(testArchive,System.IO.Compression.ZipArchiveMode.Create)){
    foreach(var name in new[]{"docs/讲义.txt","../unsafe.txt",".env","docs/图.png"})using(var sw=new StreamWriter(archive.CreateEntry(name).Open()))sw.Write("local test");
   }
   var opened84=Decode(Encode(Preview84(testArchive)));
   if(Rows(opened84,"docs").Length!=2||(int)opened84["skipped"]!=2)throw new Exception("Archive preview");
   var out84=new Map();ApplyEffort("DeepSeek","max",out84);
   if(Str(out84,"reasoning_effort")!="max"||Str(Part(out84,"thinking"),"type")=="disabled")throw new Exception("DeepSeek effort");
   out84.Clear();ApplyEffort("Claude","high",out84);
   if(!Encode(out84).Contains("output_config"))throw new Exception("Claude effort");
   await web.ExecuteScriptAsync(@"newTask();tracks.clear();go(0);document.querySelector('.song').dispatchEvent(new MouseEvent('contextmenu',{bubbles:true,cancelable:true}));act84('rename');$('title84').value='春季摄影作品集';act84('commit')");
   await WaitFor("!writing&&document.querySelector('.song span').textContent==='春季摄影作品集'");
   await web.ExecuteScriptAsync(@"roster=['gpt-demo','gpt-demo','gpt-demo'].map((model,i)=>({p:'Codex',model,job:'分工 '+i}));render();editMember(0)");
   await WaitFor("$('effortLevel')?.options.length===8");
   await web.ExecuteScriptAsync("$('effortLevel').value='high'");
   await Shot("effort84");
   await web.ExecuteScriptAsync("commitMember(false)");
   await WaitFor("!writing&&roster[0].effort==='high'");
   await web.ExecuteScriptAsync("moveNote(0,2)");
   await WaitFor("!writing&&roster[2].effort==='high'&&roster[0].job==='分工 2'&&roster[1].job==='分工 1'");
   await web.ExecuteScriptAsync("moveNote(1,0)");
   await WaitFor("!writing&&roster[0].job==='分工 1'&&roster[1].job==='分工 2'");
   await web.ExecuteScriptAsync(@"receiveFiles([{path:'摄影笔记/春天.toml',file:new File(['title=42'],'春天.toml')},{path:'摄影笔记/.env',file:new File(['private'],'secret')},new File([new Uint8Array([1,2,3])],'photo.png')])");
   await WaitFor("!receiving&&attachments.length===2&&attachments[0].name.includes('/')&&attachments[1].source&&!attachments[1].copy");
   await WaitFor("!$('modal').open&&document.querySelectorAll('.card85').length===2&&!$('nav').innerText.includes('任务记录')&&$('pinRows').getBoundingClientRect().top<$('recentRows').getBoundingClientRect().top");
   await web.ExecuteScriptAsync("materials();setSharing(false)");
   await WaitFor("attachments.every(f=>f.on)&&!$('materialsPanel').innerText.includes('photo.png')");
   await web.ExecuteScriptAsync("setSharing(true);closePop();document.querySelector('.card85>input').click()");
   await WaitFor("materialBundle().attachments.length===1");
   await web.ExecuteScriptAsync("checkFiles85(true);document.querySelector('.more85').click()");
   await WaitFor("$('recentRows').children.length>3&&$('recentRows').scrollHeight>$('recentRows').clientHeight");
   await Shot("import85");
   await web.ExecuteScriptAsync("window.navY85=()=>document.querySelector('#songsBox+button').getBoundingClientRect().top;window.before85=navY85();$('deskToggle').click()");
   await WaitFor("!expanded&&Math.abs(navY85()-before85)<1&&!$('songsBox').children.length");
   await Shot("closed85");
   await web.ExecuteScriptAsync("$('deskToggle').click()");
   await WaitFor("expanded&&Math.abs(navY85()-before85)<1");
   Size=MinimumSize;
   await Task.Delay(200);
   await Shot("small85");
   Size=new System.Drawing.Size(1120,780);
   await web.ExecuteScriptAsync("recentLimit=3;syncNav()");
   Console.WriteLine("Inline attachments, independent selection, pinned order and scrollable recent tasks PASS");
   await web.ExecuteScriptAsync(@"attachments[1].copy=true;closePop();roster=['demo','demo','demo'].map(model=>({p:'DeepSeek',model,effort:'high'}));render();$('draft').value='整理春季摄影作品';start();window.last84=pending.id;run()");
   await WaitFor("!busy&&!writing&&current?.steps.length===3&&current.title==='春季摄影作品集'&&current.steps[0].requestedEffort==='high'");
   var report84=(Map)Rows(Decode(Read()),"runs")[0];
   var copies84=Directory.GetFiles(Path.Combine(Str(report84,"outputDir"),".cw-input-"+Str(report84,"id")));
   if(copies84.Length!=1||new FileInfo(copies84[0]).Length!=3)throw new Exception("Original copy");
   await web.ExecuteScriptAsync(@"window.action84=(action)=>{const row=[...document.querySelectorAll('[data-record]')].find(x=>x.dataset.record===last84);row.dispatchEvent(new MouseEvent('contextmenu',{clientX:142,clientY:280,bubbles:true,cancelable:true}));if(action)act84(action)};action84('rename');$('title84').value='四月的光影';act84('commit')");
   await WaitFor("!writing&&current.title==='四月的光影'&&current.task==='整理春季摄影作品'");
   await web.ExecuteScriptAsync("action84('pin')");
   await WaitFor("!writing&&document.querySelector('.pins')?.textContent.includes('四月的光影')");
   await web.ExecuteScriptAsync("newTask();tracks.clear();render();action84('')");
   await WaitFor("$('menu84')?.children.length===4");
   await Shot("pinned84");
   await web.ExecuteScriptAsync("hide84();document.querySelector('.pins .historySong button').click()");
   await WaitFor("$('chat84')&&current.id===last84&&!draft");
   await web.ExecuteScriptAsync("$('draft').value='把标题改成英文';start()");
   await WaitFor("pending?.parentId===last84&&pending.input.includes('整理春季摄影作品')&&!pending.attachments");
   await web.ExecuteScriptAsync("window.root84=last84;run()");
   await WaitFor("!busy&&!writing&&current?.round===2&&roundsOf(current).length===2&&!current.error");
   await web.ExecuteScriptAsync("window.last84=current.id;verify(current).then(()=>window.pass84=true)");
   await WaitFor("window.pass84&&document.querySelectorAll('.ask84').length===2");
   await Shot("chat86");
   await web.ExecuteScriptAsync("document.querySelector('#chat84 .files86:last-child button').click()");
   await WaitFor("$('viewer86')&&$('viewer86').innerText.includes('OK')");
   await web.ExecuteScriptAsync("closePop()");
   await web.ExecuteScriptAsync("action84('archive')");
   await WaitFor("!writing&&state.runs.find(r=>r.id===last84)?.archived&&!document.querySelector('.pins').textContent.includes('四月的光影')");
   await web.ExecuteScriptAsync("changeTask(state.runs.findIndex(r=>r.id===last84),false)");
   await WaitFor("!writing&&!state.runs.find(r=>r.id===last84).archived");
   await web.ExecuteScriptAsync("newTask();tracks.clear();init().then(()=>window.reloaded84=true)");
   await WaitFor("window.reloaded84&&liveOnly().filter(x=>threadKey(x)===root84).length===1");
   await web.ExecuteScriptAsync("document.querySelector('.pastSongs:not(.pins) .historySong button').click()");
   await WaitFor("current?.id===last84&&document.querySelectorAll('.ask84').length===2");
   await web.ExecuteScriptAsync("$('draft').value='请缩短说明';start()");
   await WaitFor("pending?.round===3&&pending.conversation.length===2&&pending.parentId===last84");
   await web.ExecuteScriptAsync("closePop();pending=null;action84('delete')");
   Console.WriteLine("Multi-turn chat, history integrity, reload and third turn preview PASS");
   await WaitFor("!writing&&!state.runs.some(r=>threadKey(r)===root84)");
   Console.WriteLine("Folder and ZIP previews, original copy, effort, role swaps, melody title, history menu and pinned tasks PASS");
   await web.ExecuteScriptAsync("window.confirm=()=>true;clearKeys().then(()=>window.forgot=true)");
   await WaitFor("window.forgot && !Object.keys(keys).length");
   if(File.Exists(KeyVault.Location(folder)))throw new Exception("Clear all failed");
   await WaitFor("document.documentElement.scrollWidth<=innerWidth");
   minimizeToTray=true;
   if(!tray.Visible)throw new Exception("Tray missing");
   tray.ContextMenuStrip.Items[1].PerformClick();
   if(!forceExit||!IsDisposed)throw new Exception("Quit failed");
   Console.WriteLine("Tray quit PASS");Console.WriteLine("PASS");return;
  }catch(Exception ex){Console.WriteLine(ex);forceExit=true;Environment.ExitCode=1;}
  Close();
 }
}
