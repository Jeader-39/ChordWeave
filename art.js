
let artDraft=null,artEdit=null
const palettes=[
 ['#3156b8','#1c2638','#ffffff','Microsoft YaHei','classic'],
 ['#893b2d','#34291d','#fff8eb','SimSun','center'],
 ['#92e4ff','#fafaff','#111933','Microsoft YaHei','split'],
 ['#624398','#312a42','#f8f5ff','Microsoft YaHei','center'],
 ['#202020','#151515','#ffffff','SimSun','classic']
]
function styleNames(){return T(['清朗','书卷','深空','紫藤','黑白'],['Daylight','Bookish','Orbit','Wisteria','Monochrome'])}
function preset(k){
 const [accent,ink,paper,font,layout]=palettes[k]
 return {accent,ink,paper,font,layout,flexible:false}
}
function activeArt(){return artDraft||state.defaultArt||{auto:true,brief:'',...preset(0),flexible:true}}
function brightness(hex){
 const [r,g,b]=hex.slice(1).match(/../g).map(c=>parseInt(c,16)/255).map(x=>x<=.04045?x/12.92:((x+.055)/1.055)**2.4)
 return r*.2126+g*.7152+b*.0722
}
function ratio(a,b){const x=brightness(a)+.05,y=brightness(b)+.05;return Math.max(x/y,y/x)}
function soundArt(v){
 return v&&typeof v.font==='string'&&[v.accent,v.ink,v.paper].every(c=>/^#[a-f0-9]{6}$/i.test(c))&&ratio(v.ink,v.paper)>=4.5&&ratio(v.accent,v.paper)>=3&&/^[\p{L}\p{N} ._-]{1,50}$/u.test(v.font)&&v.font.trim()&&['classic','split','center'].includes(v.layout)
}
function artFields(v){
 return {accent:v.accent,ink:v.ink,paper:v.paper,font:v.font,layout:v.layout,flexible:!!v.flexible}
}
function artFallback(r){
 const t=r.creation.brief+' '+r.task
 const k=/深色|夜|科技|太空|dark|space|tech/i.test(t)?2:/古典|人文|复古|文学|vintage|book/i.test(t)?1:/黑白|学术|论文|academic|mono/i.test(t)?4:/花|紫|柔和|purple|soft/i.test(t)?3:0
 const first=palettes.findIndex((_,i)=>visiblePalette(i));return {...(visiblePalette(k)?preset(k):first>=0?preset(first):{font:'Microsoft YaHei',layout:'classic',accent:'#1e6556',ink:'#15201f',paper:'#ffffff'}),flexible:true}
}
function swatches(v){return ['accent','ink','paper'].map(k=>'<i class="swatch" style="background:'+v[k]+'"></i>').join('')}
function artLabel(v){return v.auto?T('智能创作','Auto design'):v.name||T('自定义','Custom')}
function styleButton(){
 const v=activeArt()
 return btn((v.auto?'✧ ':swatches(v))+T('创作风格','Style'),'editArt()','link styleButton')
}
function editArt(){
 artEdit=structuredClone(activeArt())
 editingStyle=state.artLibrary?.some(s=>s.name===artEdit.name)?artEdit.name:""
 pop(T('创作风格','Creative direction'),'<div id="artStudio"></div>')
 drawArt()
}
function drawArt(){
 const v=artEdit,lib=state.artLibrary||[]
 $('artStudio').innerHTML='<div class="bar"><div class="tabs">'+btn(T('智能创作','Auto design'),'artMode(true)',v.auto?'selected':'')+btn(T('自定义','Custom'),'artMode(false)',!v.auto?'selected':'')+'</div>'+'<div class="row">'+btn(T('从参考文件提取','Sample a reference'),'importArt()','mini link')+btn(T('管理风格','Manage styles'),'manageStyles()','mini line')+'</div>'+'</div>'+
 '<div class="studioBody"><div><label>'+T('设计要求','Design brief')+'<textarea id="brief" rows="3" maxlength="800" placeholder="'+T('例如，像一本独立音乐杂志，留白充足。','For example, a music magazine with generous white space.')+'" oninput="artEdit.brief=this.value;previewArt()">'+esc(v.brief)+'</textarea></label>'+
 (v.auto?'<p>'+T('模型可自由编排 PPT 与海报的文字、图形和配色。设计要求与共享技能会传给整个团队。','Models can freely lay out text, shapes and colors for slides and posters. Your brief and shared skills guide the team.')+'</p><small>'+T('常规文档缺少设计参数时使用本地风格。','If needed, a local fallback matches task keywords.')+'</small>':
 '<div class="artColors">'+['accent','ink','paper'].map((k,i)=>'<label>'+T(['主色','文字','背景'],['Accent','Text','Paper'])[i]+'<input type="color" value="'+v[k]+'" oninput="artChange(\''+k+'\',this.value)"></label>').join('')+'</div>'+
 '<div class="freeType"><label>'+T('字体要求','Typography')+'<textarea rows="2" id="artFont" maxlength="500" placeholder="'+T('如：标题用宋体，正文用无衬线字体','Serif headings and sans-serif body text')+'" oninput="artEdit.typography=this.value;previewArt()">'+esc(v.typography??v.font)+'</textarea></label><label>'+T('版式要求','Layout direction')+'<textarea rows="2" id="artLayout" maxlength="800" placeholder="'+T('如：封面用整页照片，正文左右交替','Full-bleed cover, alternate image and text placement')+'" oninput="artEdit.composition=this.value;previewArt()">'+esc(v.composition??'')+'</textarea></label><small>'+T('原文交给智能体，右侧仅为示意。','Agents receive the exact wording. The preview is illustrative.')+'</small></div>')+
 '</div><div><div id="artSample"></div><small id="artHint"></small><div class="chips">'+palettes.map((p,i)=>!visiblePalette(i)?'':btn(swatches(preset(i))+styleNames()[i],'chooseArt('+i+')','mini line')).join('')+'</div></div></div>'+
 '<div class="artShelf"><div class="bar"><b>'+T('我的风格','My styles')+'</b>'+'</div><div class="chips">'+lib.map((item,i)=>'<span>'+btn(esc(artLabel(item.auto?{...item,auto:false}:item)),'recallArt('+i+')','mini link')+btn('×','deleteStyle('+i+',true)','mini danger')+'</span>').join('')+'</div><div class="row"><input id="artName" maxlength="24" placeholder="'+T('为这套风格命名','Name this style')+'" value="'+esc(v.name)+'">'+(editingStyle?btn(T('保存修改','Update'),'updateStyle()','mini line'):'')+btn(editingStyle?T('另存为','Save as'):T('存入风格库','Save to library'),'keepArt()','mini line')+'</div></div>'+
 '<div class="bar"><label class="row"><input type="checkbox" id="artDefault">'+T('设为新任务默认风格','Default for new tasks')+'</label>'+btn(T('应用到任务','Apply to task'),'applyArt()','primary')+'</div>'
 const box=$('artStudio'),tray=box.lastElementChild,scroll=document.createElement('div')
 scroll.className='studioScroll'
 while(box.firstElementChild!==tray)scroll.append(box.firstElementChild)
 box.prepend(scroll)
 previewArt()
}
function artMode(auto){artEdit.name=$('artName')?.value||'';artEdit.auto=auto;drawArt()}
function chooseArt(i){editingStyle='';artEdit={...preset(i),presetId:i,composition:T(['左对齐','分栏','居中'],['Left aligned','Columns','Centered'])[['classic','split','center'].indexOf(preset(i).layout)],auto:false,brief:artEdit.brief};drawArt()}
function recallArt(i){editingStyle=state.artLibrary[i].name;artEdit=structuredClone(state.artLibrary[i]);drawArt()}
function artChange(k,x){artEdit[k]=x;previewArt()}
function previewArt(){
 const v=artEdit.auto?artFallback({creation:artEdit,task:draft}):artEdit
 const sample=$('artSample')
 sample.className='artSample '+v.layout
 sample.style.background=v.paper;sample.style.color=v.ink;sample.style.fontFamily=v.font
 sample.style.setProperty('--accent',v.accent);sample.style.setProperty('--reverse',brightness(v.accent)>.179?'#101010':'#ffffff')
 sample.innerHTML='<b>'+T('四季声景','Soundscapes')+'</b><div>'+T('城市音乐档案','Urban music archive')+'<div class="barLines"><i></i><i></i><i></i></div></div>'
 $('artHint').textContent=artEdit.auto?T('本地示意，主控可重新设计。','Illustration only. The team can design freely.'):!soundArt(v)?T('请检查字体及文字、主色与背景的对比度。','Check the font and foreground contrast.'):v.font+' · '+v.accent.toUpperCase()
}
async function importArt(){
 try{
  const v=await api('artRef')
  if(!v||!$('artStudio'))return
  if(!v.colors.length&&!v.font)return notify(T('未提取到可用颜色或字体','No usable colors or typeface found'))
  const paper=v.colors[0]||'#ffffff',ink=brightness(paper)>.179?'#000000':'#ffffff'
  const accent=v.colors.find(c=>ratio(c,paper)>=3&&ratio(c,ink)>1.15)||ink
  artEdit={...artEdit,auto:false,name:'',paper,ink,accent,typography:v.font||artEdit.typography,font:v.font||artEdit.font}
  drawArt();notify(T('已在本机提取近似配色，可继续调整。','Local palette sampled. Adjust as needed.'))
 }catch(e){notify(e.message)}
}
function checkedArt(){
 if(!artEdit.auto&&!soundArt(artEdit))throw Error(T('请提高对比度或检查字体名称','Increase contrast or check the font name'))
 const v=artFields(artEdit.auto?preset(0):artEdit)
 if(!artEdit.auto){
  v.typography=($('artFont')?.value??artEdit.typography??artEdit.font).trim()
  v.composition=($('artLayout')?.value??artEdit.composition??'').trim()
  if(/^[\p{L}\p{N} ._-]{1,50}$/u.test(v.typography)&&!/[用体字].{2,}/.test(v.typography))v.font=v.typography
  v.layout=fallbackLayout(v.composition,v.layout);v.flexible=true
  if(artEdit.presetId!=null)v.presetId=artEdit.presetId
 }
 return {auto:artEdit.auto,brief:artEdit.brief||'',name:$('artName').value.trim(),...v}
}
async function artSave(change){
 if(writing||busy)return false
 writing=true
 try{const s={...state,...change};s.rev=(await api('save',s)).rev;state=s;return true}
 catch(e){notify(e.message);return false}finally{writing=false}
}
async function keepArt(){
 try{
  const v=checkedArt()
  if(!v.name)return notify(T('请先命名','Enter a name'))
  const old=state.artLibrary||[]
  if(old.some(s=>s.name===v.name)&&!confirm(T('替换同名风格？','Replace existing style?')))return
  if(await artSave({artLibrary:[v,...old.filter(s=>s.name!==v.name)],...(state.defaultArt?.name===v.name?{defaultArt:v}:{})})){editingStyle=v.name;artEdit=structuredClone(v);drawArt()}
 }catch(e){notify(e.message)}
}
function visiblePalette(i){return !(state.hiddenPalettes||[]).includes(i)}
function fallbackLayout(s,old){
 if(/分栏|左右|双栏|columns?|split/i.test(s))return 'split'
 if(/居中|center/i.test(s))return 'center'
 return s?'classic':old||'classic'
}
function artMatches(v,i,custom){
 if(!v)return false
 if(custom)return v.name===state.artLibrary[i]?.name
 if(v.auto||v.name)return false
 return v.presetId===i||(v.presetId==null&&['ink','accent','paper','font','layout'].every(k=>v[k]===preset(i)[k]))
}
function manageStyles(){
 artEdit.name=$('artName')?.value.trim()??artEdit.name
 const rows=(arr,custom)=>arr.map((s,i)=>{
  if(!custom&&!visiblePalette(i))return ''
  const item=custom?s:preset(i),name=custom?s.name:styleNames()[i]
  return '<div class="bar bottom"><div style="min-width:0;overflow-wrap:anywhere">'+swatches(item)+' <b>'+esc(name)+'</b>'+(artMatches(state.defaultArt,i,custom)?'<small class="tag" style="margin-left:8px">'+T('新任务默认','Default')+'</small>':'')+'</div><div class="row">'+btn(T('编辑','Edit'),'editSaved('+i+','+custom+')','mini link')+btn(T('删除','Delete'),'deleteStyle('+i+','+custom+')','mini danger')+'</div></div>'
 }).join('')||'<small>'+T('暂无风格','No styles')+'</small>'
 $('artStudio').innerHTML='<div class="stack"><div class="bar"><h3>'+T('预设风格','Presets')+'</h3>'+(state.hiddenPalettes?.length?btn(T('恢复预设','Restore presets'),'restoreStyles()','mini line'):'')+'</div><div class="scroll">'+rows(palettes,false)+'</div><h3>'+T('我的风格','My styles')+'</h3><div class="scroll">'+rows(state.artLibrary||[],true)+'</div>'+btn(T('返回创作风格','Back to styles'),'drawArt()','line')+'</div>'
}
function editSaved(i,custom){if(custom)recallArt(i);else chooseArt(i)}
async function restoreStyles(){if(await artSave({hiddenPalettes:[]}))manageStyles()}
async function deleteStyle(i,custom){
 const name=custom?state.artLibrary[i].name:styleNames()[i]
 const isDefault=artMatches(state.defaultArt,i,custom),editing=artMatches(artEdit,i,custom),inUse=artMatches(artDraft,i,custom)
 if(!confirm(T('删除风格「'+name+'」？','Delete “'+name+'”?')+(isDefault?T(' 新任务将恢复智能创作。',' New tasks will use auto design.'):'')+T(' 历史任务不变。',' History stays intact.')))return
 const patch=custom?{artLibrary:state.artLibrary.filter((s,k)=>i!==k)}:{hiddenPalettes:[...new Set([...(state.hiddenPalettes||[]),i])]}
 if(isDefault)patch.defaultArt=null
 const manager=!$('artName')
 if(await artSave(patch)){
  if(inUse)artDraft=null
  if(editing){artEdit=structuredClone(activeArt());editingStyle=''}
  if(manager)manageStyles();else drawArt()
  if(page===0)render()
 }
}
let editingStyle=''
async function updateStyle(){
 try{
  const next=checkedArt(),old=editingStyle
  if(!next.name)return notify(T('请先命名','Enter a name'))
  if(!old||!state.artLibrary.some(v=>v.name===old))return
  if(next.name!==old&&state.artLibrary.some(s=>s.name===next.name))return notify(T('已有同名风格，请换一个名称','Choose a different name'))
  const patch={artLibrary:state.artLibrary.map(v=>v.name===old?next:v)}
  if(state.defaultArt?.name===old)patch.defaultArt=next
  if(await artSave(patch)){
   if(artDraft?.name===old)artDraft=structuredClone(next)
   editingStyle=next.name;artEdit=structuredClone(next);drawArt();notify(T('已更新风格','Style updated'))
  }
 }catch(e){notify(e.message)}
}
async function applyArt(){
 try{
  const v=checkedArt()
  if($('artDefault').checked&&!await artSave({defaultArt:v}))return
  artDraft=v;closePop();render()
 }catch(e){notify(e.message)}
}

function smartCenter(){
 return title(T('共享工具中心','Shared tools'),T('按任务分配工具，所有执行成员共用同一套服务。','Assign tools by task across the team.'))+
 '<div class="stack autoServices"><div class="bar"><b>'+T('内置工具','Built-in tools')+'</b><small>'+T('按需连接，任务结束后断开','Connect on demand and close after the task')+'</small></div>'+
 localServices().map(s=>'<div class="bar bottom"><div><b>'+esc(s.name)+'</b><small>'+esc(s.about)+'</small></div><small>'+ (permission==='ask'||interactiveTool(s)&&permission!=='full'?T('逐次确认','Ask each time'):T('按需使用','On demand'))+'</small></div>').join('')+
 '<div class="bar"><small class="outputPath">'+esc(outputDir||T('请先选择产出位置','Choose an output folder'))+'</small>'+btn(T('产出设置','Output settings'),'go(5)','mini link')+'</div><small>'+policyNames()[permission]+' · '+policyNote()+'</small></div>'
}
function localNeeds(text){
 const tests={office:/生成网页|制作网页|网页设计|写网页|网站开发|HTML|Markdown|CSV|JSON|Python|\.(?:md|txt|py|css|ts|js|svg|xml|yaml)\b|海报|poster|信息图|infographic|word|docx|xlsx|excel|ppt|powerpoint|幻灯片|演示文稿|电子表格|生成文档/i,chart:/条形图|柱状图|bar chart|png 图表/i,browser:/https?:\/\/|浏览器|打开网页|访问网站|查阅网页|browse the web|open a website/i,desktop:/操作窗口|桌面控制|控制电脑|点击按钮|窗口控件|操作桌面|desktop control|window controls/i}
 return Object.keys(tests).filter(k=>tests[k].test(text))
}
function creationRole(r,i){
 const base=originalCreationRole(r,i)
 if(r.creation?.canvasVersion!==3)return base
 const v=r.creation,en=r.locale==='en'
 const text=base.replace('Layout options: classic, split, center.','').replace('版式可选 classic、split、center。','')
 if(v.auto)return text
 return text+(en?'\nTypography and layout directions take priority over preview defaults. Use the best available native or shared tools, including custom slide elements. Disclose unavailable fonts or substitutions. ':'\n以下字体和版式原文优先于预览参数。请自主选择原生或共享工具，必要时用自由元素逐页排版。字体不可用时说明替代方案。')+JSON.stringify({typography:v.typography??v.font,layout:v.composition??v.layout})
}
function originalCreationRole(r,i){
 if(!r.creation)return ''
 const en=r.locale==='en'
 if(i===0)return (en?'\nAfter the assignments, for creative work or tool use, append one CW_PLAN line of JSON. Derive design from the brief, task and design skills. Respect explicit styles. tools maps each required service to a numbered worker. For office and chart you may also specify an array of worker numbers. Omit unused services. Assign browser and desktop to one worker. Available service IDs are office, chart, browser, desktop. Example only:\n':'\n若涉及创作或工具，在分工正文最后另起一行输出 CW_PLAN 加 JSON。结合用户要求和设计类技能定调，尊重指定风格。tools 仅列需要的服务与对应执行成员编号，office 和 chart 也可分配给编号数组，浏览器和桌面交由同一人。服务编号为 office、chart、browser、desktop。仅示例：\n')+
 'CW_PLAN {"style":{"accent":"#3156b8","ink":"#1c2638","paper":"#ffffff","font":"Microsoft YaHei","layout":"classic"},"tools":{"office":1}}'+
 (en?'\nChoose contrasting colors. Layout options: classic, split, center.':'\n颜色确保对比度，版式可选 classic、split、center。')+(r.creation.mode==='manual'?(en?' Manual selection only.':' 仅使用手动选中的工具。'):'')
 return (en?'\nFor creative output follow this shared design and the user brief. Check consistency at review.':'\n创作时统一遵循以下设计参数和用户要求，复核时检查一致性。')+JSON.stringify(r.design)+
 (r.routing?(en?' Assigned service → worker ':' 服务与执行成员编号 ')+JSON.stringify(r.routing):'')
}
function settlePlan(r,reply){
 const raw=reply.content,match=raw.match(/^CW_PLAN\s+(\{[^\r\n]*\})\s*$/m)
 let plan={}
 if(match)try{plan=JSON.parse(match[1])||{};reply.content=raw.replace(match[0],'').trim()||raw}catch{}
 const smart=r.creation.mode==='smart',automatic=r.creation.auto
 const valid=soundArt(plan.style)
 r.design=automatic?(valid?{...artFields(plan.style),flexible:true}:artFallback(r)):artFields(r.creation)
 r.designSource=automatic?valid?'lead':'local':'user'
 if(!smart)return
 const routing={},max=r.members.length-2
 for(const id of ['office','chart','browser','desktop']){
  const worker=plan.tools?.[id]
  const ids=[...new Set([worker].flat().filter(n=>Number.isInteger(n)&&n>=1&&n<=max))]
  if(ids.length)routing[id]=ids.length===1||['browser','desktop'].includes(id)?ids[0]:ids
 }
 for(const id of localNeeds(r.task))if(!routing[id])routing[id]=1
 if(routing.browser&&routing.desktop)routing.desktop=routing.browser
 r.routing=routing
}
function routeExtras(r,tools,extras){
 const slots=r.members.slice(1,-1).map((m,j)=>({i:j+1,job:(m.job||'').toLowerCase(),free:12-tools.filter(t=>[t.worker].flat().includes(j+1)).length}))
 const task=(r.task||'').toLowerCase()
 const ranked=extras.map(t=>{
  const words=[...new Set((t.name+' '+t.service+' '+(t.description||'').slice(0,250)).toLowerCase().match(/[a-z0-9]{3,}|[\u4e00-\u9fff]{2,}/g)||[])]
  const match=s=>words.reduce((n,w)=>n+(s.includes(w)?1:0),0)
  const choices=slots.map(slot=>({slot,value:match(slot.job)*3})).sort((a,b)=>b.value-a.value)
  return {t,choices,score:match(task)+(choices[0]?.value||0)}
 }).sort((a,b)=>b.score-a.score)
 for(const {t,choices} of ranked){
  const choice=choices.find(c=>c.slot.free>0)
  if(!choice)break
  choice.slot.free--
  tools.push({id:t.id,name:t.name,service:t.service,worker:choice.slot.i,external:true})
 }
 r.skippedTools=extras.length-tools.filter(t=>t.external).length
}
async function smartLoad(r,tools,ctx,only=-1){
 for(const s of localServices()){
  if((ctx?ctx.stop:stop)||!r.routing[s.id]||only>0&&![r.routing[s.id]].flat().includes(only))continue
  let c=ctx?null:connections.get(s.id)
  if(!c||c.dir!==r.outputDir){
   c=await api('toolConnect',{...s,autoTask:r.id})
   if(!ctx)connections.set(s.id,c)
  }
  for(const t of c.tools){
   if(t.name==='file_create'&&Object.keys(r.routing).length===4&&!/html|markdown|csv|json|python|网页|源码|代码|脚本/i.test(r.task))continue
   tools.push({id:s.id,name:t.name,service:s.name,worker:r.routing[s.id]})
  }
 }
 routeExtras(r,tools,connectedExtras().filter(s=>jobs.size<=1&&connections.get(s.id).dir===outputDir).flatMap(s=>connections.get(s.id).tools.map(t=>({id:s.id,name:t.name,service:s.name,description:t.description}))))
 r.sharedTools=tools
}
function styleInfo(r){
 if(!r.creation)return ''
 const v=r.design||r.creation
 const source=r.designSource==='local'?T('本地匹配','Local fallback'):r.designSource==='lead'?T('主控设计','Lead design'):artLabel(r.creation)
 return '<div class="bar artSummary"><span>'+esc(source)+' '+(r.design||!v.auto?swatches(v)+' '+esc(v.font):'')+'</span><small>'+ (r.creation.mode==='smart'?T('工具智能分配','Automatic tools'):T('手动选配','Manual tools'))+(r.skippedTools?' · '+r.skippedTools+T(' 项未分配',' omitted'):'')+'</small></div>'
}

