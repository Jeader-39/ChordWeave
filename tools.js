
const connections=new Map()
let linking='',openedVoice=-1
function localServices(){return [
 {id:'chart',name:T('和弦图表','ChordWeave Charts'),about:T('绘制 PNG 条形图。','Create PNG bar charts.')},
 {id:'office',name:T('Office 文件','Office files'),about:T('生成文档、表格、PPT、海报、网页及代码文件。','Create documents, slides, spreadsheets, posters, web pages and code files.')},
 {id:'browser',name:T('浏览器','Browser'),about:T('独立会话，打开 HTTPS 网页、读取内容、填写和点击。','Isolated session for HTTPS pages, reading, filling and clicking.')},
 {id:'desktop',name:T('Windows 桌面','Windows desktop'),about:T('连接时选择一个窗口，读取控件、填写文本或按下按钮。','Choose one window to inspect controls, fill text or press a button.')}
]}
function serviceList(){return [...localServices(),...(state.services||[])]}
function interactiveTool(t){return ['desktop','browser'].includes(t.id)}
function describeTool(t){
 return T(({bar_chart:'生成 PNG 条形图',word_create:'生成带分节标题的 Word 文档',excel_create:'生成带筛选的 Excel 数据表',poster_create:'自由画布 · PNG 海报',ppt_create:'多页 PPT · 支持逐元素设计',web_open:'打开 HTTPS 网页',web_read:'读取可见正文和控件',web_fill:'填写普通文本框或搜索框',web_click:'点击按钮或链接',window_read:'读取所选窗口的控件名称和编号',window_press:'按下指定按钮',window_fill:'替换普通输入框中的文字'})[t.name]||t.description,t.description)
}
function connectedExtras(){
 return serviceList().slice(localServices().length).filter(s=>connections.has(s.id)&&connections.get(s.id).dir===outputDir)
}
function toolCenter(){
 return smartCenter()+'<div class="paper stack"><div class="bar"><b>'+T('外部 MCP 服务','External MCP services')+'</b>'+btn(T('添加服务','Add service'),'editService(-1)','mini line')+'</div><small>'+T('只使用你已连接的服务。任务开始前会列出服务，工具按需调用。','Only connected services are offered. Review services before starting a task.')+'</small>'+
 serviceList().slice(4).map((s,j)=>{
 const i=j+4,c=connections.get(s.id)
 return '<div class="bar bottom"><div><b>'+esc(s.name)+'</b><small class="serverPath">'+esc(c?c.dir===outputDir?c.tools.length+T(' 个工具',' tools'):T('目录已变更，请重新连接','Folder changed. Reconnect.'):s.exe)+'</small></div><div class="row">'+(!c?btn(T('编辑','Edit'),'editService('+i+')','mini link'):'')+btn(c?T('断开','Disconnect'):T('连接','Connect'),'linkService('+i+')','mini line')+'</div></div>'
 }).join('')+'</div>'
}
async function linkService(i){
 if(busy||linking||writing)return notify(T('请等待当前操作结束','Wait for the current operation'))
 if(!outputDir)return needFolder()
 const s=serviceList()[i],close=connections.has(s.id)
 linking=s.id;render()
 try{
  if(close){
   await api('toolClose',{id:s.id});connections.delete(s.id)
  }else connections.set(s.id,await api('toolConnect',s))
 }catch(e){notify(e.message)}finally{linking='';if(page===6)render()}
}
function editService(i){
 if(busy||writing||linking)return notify(T('请等待当前操作结束','Wait for the current operation'))
 const s=serviceList()[i]||{}
 pop(T('本地 MCP 服务','Local MCP service'),'<div class="stack"><label>'+T('名称','Name')+'<input id="srvName" maxlength="60" value="'+esc(s.name)+'"></label><label>'+T('程序路径','Executable')+'<div class="row"><input id="srvExe" placeholder="C:\\Tools\\node.exe" value="'+esc(s.exe)+'">'+btn(T('浏览','Browse'),'browseServer()','line mini')+'</div></label><label>'+T('启动参数，每行一个，不加引号','Arguments, one per line without quotes')+'<textarea id="srvArgs" rows="4" placeholder="C:\\Tools\\server.js">'+esc((s.args||[]).join('\n'))+'</textarea></label><small>'+T('仅支持 stdio。配置以明文保存在本机，请勿填写密钥。只运行你信任的服务，外部程序拥有当前用户权限。','Stdio only. Saved as plain text locally. Keep secrets out. Trusted services only, they run with your user permissions.')+'</small><div class="bar">'+(i>0?btn(T('删除配置','Remove'),'storeService('+i+',true)','danger'):'<span></span>')+btn(T('保存','Save'),'storeService('+i+')','primary')+'</div></div>')
}
async function browseServer(){let f=await api('toolPick');if(f&&$('srvExe'))$('srvExe').value=f}
async function storeService(i,remove=false){
 if(busy||writing||linking)return
 let list=serviceList().slice(localServices().length),s={id:crypto.randomUUID(),name:$('srvName').value.trim(),exe:$('srvExe').value.trim(),args:$('srvArgs').value.split('\n').filter(Boolean)}
 if(remove)list.splice(i-localServices().length,1)
 else{
  if(!s.name||!/^[a-z]:\\.+\.exe$/i.test(s.exe))return notify(T('请填写名称并选择 .exe 文件','Enter a name and select an .exe file'))
  if(i<0)list.push(s);else list[i-localServices().length]=s
 }
 writing=true
 try{let next={...state,services:list};next.rev=(await api('save',next)).rev;state=next;closePop();render()}catch(e){notify(e.message)}finally{writing=false}
}
function toolConsent(){
 const names=connectedExtras().map(s=>s.name)
 return '<small><b>'+policyNames()[permission]+'</b> · '+policyNote()+' '+T('每位执行成员最多分配 12 个共享工具。工具定义和结果会提供给模型，多轮调用可能额外计费。','Up to 12 shared tools per worker. Models may receive tool definitions and results. Additional turns may incur charges.')+(names.length?'<br>'+T('已连接外部服务 · ','External services · ')+esc(names.join(' / ')):'')+'</small>'
}
function clockText(ms){const s=Math.max(0,Math.floor(ms/1000));return Math.floor(s/60)+':'+String(s%60).padStart(2,'0')}
function pulseBoard(){
 const r=current,n=r.members.length,steps=new Map(r.steps.map(x=>[x.index,x]))
 return (r.outputDir?'<div class="bar out86">'+btn(T('打开产出文件夹','Open output folder'),'api(\'showFolder\',{task:current.id}).catch(e=>notify(e.message))','line mini')+'</div>':'')+waitingBanner()+'<div class="bar lineup"><b>'+T('协作进度','Team progress')+'</b><small>'+active.size+T(' 人工作中　',' active　')+steps.size+' / '+n+T(' 已完成',' complete')+'</small></div><div class="meter"><i style="width:'+steps.size*100/n+'%"></i></div><div id="rail" class="ensemble">'+r.members.map((m,i)=>{
  const a=live[i],s=steps.get(i),err=r.failures?.findLast(f=>f.index===i),tok=a?.tokens??s?.usage?.total_tokens??err?.usage?.total_tokens
  let status=a?(a.action||(!i?T('正在分工','Planning'):i===n-1?T('复核中','Reviewing'):T('执行中','Working'))):s?T('已完成','Complete'):err?T('失败','Failed'):stop||r.error?T('已停止','Stopped'):i===n-1?T('等待执行结果','Awaiting results'):i&&!steps.has(0)?T('等待分工','Awaiting plan'):T('排队中','Queued')
  return '<button class="part '+(a?'now':s?'past':err?'fail':'')+'" onclick="showVoice('+i+')" aria-expanded="'+(openedVoice===i)+'"><span><i></i>'+displayLabel(i,n)+'</span><b title="'+esc(m.model)+'">'+esc(m.p)+' <small>'+esc((modelName(m.p,m.model)||m.model)+effortLabel(m))+'</small></b><span title="'+esc(status)+'">'+esc(status)+'</span><small>'+(tok!=null?Number(tok).toLocaleString('en-US')+' tokens':'—')+'</small><small '+(a?'data-start="'+a.start+'"':'')+'>'+(a?clockText(Date.now()-a.start):s?.ms!=null?clockText(s.ms):'—')+'</small><span>'+(openedVoice===i?'⌃':'⌄')+'</span></button>'
 }).join('')+'</div><small class="railTip">'+T('点击成员查看动态。用量以模型回传为准。','Select a member for details. Usage appears when reported.')+'</small>'+voiceDetail()
}
function voiceDetail(){
 const i=openedVoice,a=live[i]||current.steps.find(x=>x.index===i),m=current.members[i]
 if(!m)return ''
 return '<div class="partDetail"><b>'+esc(displayLabel(i,current.team.length)+' · '+m.p+' / '+m.model)+'</b><small>'+esc(m.job)+'</small>' + workerActions(i)+traces(a?.events)+'<pre>' +esc(a?.text||a?.findings?.[0]?.slice(-1600)||a?.action||current.failures?.findLast(f=>f.index===i)?.error||T('等待返回内容','Waiting for output'))+'</pre></div>'
}
function showVoice(i){openedVoice=openedVoice===i?-1:i;refreshBoard()}
function refreshBoard(){
 if(!busy||page!==0||!$('score'))return
 const scroll=$('rail')?.scrollTop||0,focus=document.activeElement?.closest('.part')
 const k=focus?[...$('rail').children].indexOf(focus):-1
 $('score').innerHTML=score();$('rail').scrollTop=scroll
 if(k>=0)$('rail').children[k]?.focus({preventScroll:true})
}
setInterval(()=>{if(busy&&!page)document.querySelectorAll('[data-start]').forEach(e=>e.textContent=clockText(Date.now()-Number(e.dataset.start)))},1000)

