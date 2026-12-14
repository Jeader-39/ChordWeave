
const connections=new Map(), selectedTools=new Set()
let linking='',openedVoice=-1
function localServices(){return [
 {id:'chart',name:T('和弦图表','ChordWeave Charts'),about:T('绘制 PNG 条形图。','Create PNG bar charts.')},
 {id:'office',name:T('Office 文件','Office files'),about:T('生成 Word、Excel、可编辑 PPT 和自由排版的 PNG 海报。','Create Word, Excel, editable slides and freeform PNG posters.')},
 {id:'browser',name:T('浏览器','Browser'),about:T('独立会话，打开 HTTPS 网页、读取内容、填写和点击。','Isolated session for HTTPS pages, reading, filling and clicking.')},
 {id:'desktop',name:T('Windows 桌面','Windows desktop'),about:T('连接时选择一个窗口，读取控件、填写文本或按下按钮。','Choose one window to inspect controls, fill text or press a button.')}
]}
function serviceList(){return [...localServices(),...(state.services||[])]}
function interactiveTool(t){return ['desktop','browser'].includes(t.id)}
function describeTool(t){
 return T(({bar_chart:'生成 PNG 条形图',word_create:'生成带分节标题的 Word 文档',excel_create:'生成带筛选的 Excel 数据表',poster_create:'自由画布 · PNG 海报',ppt_create:'多页 PPT · 支持逐元素设计',web_open:'打开 HTTPS 网页',web_read:'读取可见正文和控件',web_fill:'填写普通文本框或搜索框',web_click:'点击按钮或链接',window_read:'读取所选窗口的控件名称和编号',window_press:'按下指定按钮',window_fill:'替换普通输入框中的文字'})[t.name]||t.description,t.description)
}
function pickedTools(){
 return serviceList().flatMap(s=>{
  const c=connections.get(s.id)
  return c?.dir===outputDir?c.tools.filter(t=>selectedTools.has(s.id+'/'+t.name)).map(t=>({id:s.id,name:t.name,service:s.name})):[]
 })
}
function toolCenter(){
 if(!manualTools())return smartCenter()
 const list=serviceList()
 return title(T('共享工具中心','Shared tools'),T('连接本机 MCP 服务，选择本次会话可用的工具。','Connect local MCP services and select tools for this session.'),btn(T('添加服务','Add service'),'editService(-1)','primary','plus'))+
 modeTabs()+'<div class="stack"><div class="bar"><small class="outputPath">'+esc(outputDir||T('请先选择产出位置','Choose an output folder first'))+'</small>'+btn(T('产出设置','Output settings'),'go(5)','mini link','settings-2')+'</div>'+
 list.map((s,i)=>{
 const c=connections.get(s.id),ready=c&&c.dir===outputDir
 const stateText=linking===s.id?T('连接中…','Connecting…'):ready?T('已连接','Connected')+' · '+c.tools.length+T(' 个工具',' tools'):c?T('目录已变更，请重新连接','Folder changed. Reconnect.'):T('未连接','Disconnected')
 return '<article class="paper server"><div class="bar"><div><b>'+esc(s.name)+'</b><small class="'+(ready?'linked':'')+'">'+stateText+'</small></div><div class="row">'+(!s.about&&!c?btn(T('编辑','Edit'),'editService('+i+')','mini link'):'')+btn(c?T('断开','Disconnect'):T('连接','Connect'),'linkService('+i+')','line mini')+'</div></div><small class="serverPath">'+(s.about?esc(s.about)+(c?.target?' · '+esc(c.target):''):'stdio · '+esc(s.exe))+'</small>'+
 (ready?'<div class="toolset">'+(c.tools.map((t,j)=>'<label class="choice"><input type="checkbox" '+(selectedTools.has(s.id+'/'+t.name)?'checked ':'')+(busy?'disabled ':'')+' onchange="pickTool('+i+','+j+',this)"><span><b>'+esc(t.name)+'</b><small>'+esc(s.about?describeTool(t):t.description)+'</small></span></label>').join('')||T('服务没有可用工具','No tools available'))+'<small>MCP '+esc(c.version)+'</small></div>':'')+'</article>'
 }).join('')+
 '<small>'+T('仅执行成员可用。每次任务发送前单独确认，浏览器、桌面和外部工具逐次询问。退出后断开连接，保留服务配置。','Workers only. Confirm sharing for each task and approve browser, desktop and external actions individually. Connections close on exit. Settings are saved.')+'</small></div>'
}
function pickTool(i,j,el){
 const s=serviceList()[i],key=s.id+'/'+connections.get(s.id).tools[j].name
 if(el.checked&&pickedTools().length+(['desktop','browser'].includes(s.id)&&!Array.from(selectedTools).some(k=>k.startsWith(s.id+'/'))&&!key.endsWith('/window_read')&&!key.endsWith('/web_open')?2:1)>12){el.checked=false;return notify(T('最多选择 12 个工具','Select up to 12 tools'))}
 if(el.checked)selectedTools.add(key);else selectedTools.delete(key)
 if(s.id==='desktop'||s.id==='browser'){
  const prerequisite=s.id==='desktop'?'window_read':'web_open'
  if(el.checked)selectedTools.add(s.id+'/'+prerequisite)
  else if(key.endsWith('/'+prerequisite))for(const k of selectedTools)if(k.startsWith(s.id+'/'))selectedTools.delete(k)
  if(selectedTools.size>12){selectedTools.delete(key);notify(T('最多选择 12 个工具','Select up to 12 tools'))}
  render()
 }
}
async function linkService(i){
 if(busy||linking||writing)return notify(T('请等待当前操作结束','Wait for the current operation'))
 if(!outputDir)return needFolder()
 const s=serviceList()[i],close=connections.has(s.id)
 linking=s.id;render()
 try{
  if(close){
   await api('toolClose',{id:s.id});connections.delete(s.id)
   for(const k of selectedTools)if(k.startsWith(s.id+'/'))selectedTools.delete(k)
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
 if(!manualTools())return '<small>'+T('按需调用内置工具，浏览器与桌面操作逐次确认。每位执行成员可能追加最多 3 次 API 或 6 次 CLI 请求，可能计费，工具结果可能发送给模型。','Built-in tools on demand. Browser and desktop actions require approval. Results may reach models. Up to 3 additional API or 6 CLI requests per worker may incur charges.')+'</small>'
 const tools=pickedTools()
 if(!tools.length)return '<small>'+T('本轮未选择 MCP 工具','No MCP tools selected')+'</small>'
 return '<label class="choice"><input type="checkbox" id="shareMcp"><span><b>'+T('本轮向执行成员共享 MCP 工具','Share MCP tools with workers this time')+'</b><small>'+tools.map(t=>esc(t.service+' / '+t.name)).join(' · ')+'</small><small>'+T('每位执行成员最多追加 3 次 API 或 6 次 CLI 请求，可能计费。工具定义和结果可能发送给模型。','Up to 3 additional paid API requests per worker. Up to 6 additional CLI requests per worker may incur charges. Models may receive tool definitions and results.')+'</small></span></label>'+(tools.some(interactiveTool)?'<label>'+T('浏览器与桌面操作交给','Browser and desktop operator')+'<select id="operator">'+pending.members.slice(1,-1).map((m,i)=>'<option value="'+(i+1)+'">'+esc(displayLabel(i+1,pending.members.length)+' · '+m.p)+'</option>').join('')+'</select><small>'+T('操作前逐次确认，任务结束后断开浏览器与桌面。','Confirm each action. Browser and desktop disconnect when the task ends.')+'</small></label>':'')
}
function clockText(ms){const s=Math.max(0,Math.floor(ms/1000));return Math.floor(s/60)+':'+String(s%60).padStart(2,'0')}
function pulseBoard(){
 const r=current,n=r.members.length,steps=new Map(r.steps.map(x=>[x.index,x]))
 return '<div class="bar lineup"><b>'+T('协作进度','Team progress')+'</b><small>'+active.size+T(' 人工作中　',' active　')+steps.size+' / '+n+T(' 已完成',' complete')+'</small></div><div class="meter"><i style="width:'+steps.size*100/n+'%"></i></div><div id="rail" class="ensemble">'+r.members.map((m,i)=>{
  const a=live[i],s=steps.get(i),err=r.failures?.findLast(f=>f.index===i),tok=a?.tokens??s?.usage?.total_tokens??err?.usage?.total_tokens
  let status=a?(a.action||(!i?T('正在分工','Planning'):i===n-1?T('复核中','Reviewing'):T('执行中','Working'))):s?T('已完成','Complete'):err?T('失败','Failed'):stop||r.error?T('已停止','Stopped'):i===n-1?T('等待执行结果','Awaiting results'):i&&!steps.has(0)?T('等待分工','Awaiting plan'):T('排队中','Queued')
  return '<button class="part '+(a?'now':s?'past':err?'fail':'')+'" onclick="showVoice('+i+')" aria-expanded="'+(openedVoice===i)+'"><span><i></i>'+displayLabel(i,n)+'</span><b title="'+esc(m.model)+'">'+esc(m.p)+' <small>'+esc(modelName(m.p,m.model)||m.model)+'</small></b><span title="'+esc(status)+'">'+esc(status)+'</span><small>'+(tok!=null?Number(tok).toLocaleString('en-US')+' tokens':'—')+'</small><small '+(a?'data-start="'+a.start+'"':'')+'>'+(a?clockText(Date.now()-a.start):s?.ms!=null?clockText(s.ms):'—')+'</small><span>'+(openedVoice===i?'⌃':'⌄')+'</span></button>'
 }).join('')+'</div><small class="railTip">'+T('点击成员查看动态。用量以模型回传为准。','Select a member for details. Usage appears when reported.')+'</small>'+voiceDetail()
}
function voiceDetail(){
 const i=openedVoice,a=live[i]||current.steps.find(x=>x.index===i),m=current.members[i]
 if(!m)return ''
 return '<div class="partDetail"><b>'+esc(displayLabel(i,current.team.length)+' · '+m.p+' / '+m.model)+'</b><small>'+esc(m.job)+'</small>'+traces(a?.events)+'<pre>'+esc(a?.text||a?.findings?.[0]?.slice(-1600)||current.failures?.findLast(f=>f.index===i)?.error||T('等待返回内容','Waiting for output'))+'</pre></div>'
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

