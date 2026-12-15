const songNames=new Map()
function taskName(r){return r.title||r.task.split(/\r?\n/).find(x=>x.trim())?.replace(/^#+\s*/,'').trim()||T('未命名任务','Untitled task')}
function songTitle(id,v){return songNames.get(id)||(v.current?.task&&taskName(v.current))||v.draft?.trim()||T('新旋律','New melody')}
function historyGroup(pinned){
 const rows=liveOnly().filter(r=>!!r.pin===pinned)
 const list=pinned?rows.sort((a,b)=>b.pin-a.pin):rows.slice(0,recentLimit)
 return '<div class="pastSongs '+(pinned?'pins':'recent85')+'"><div class="head85"><small>'+(pinned?T('置顶','Pinned'):T('最近任务','Recent tasks'))+'</small>'+(pinned?'':btn(T('全部','All'),'go(3)','mini link'))+'</div><div class="rows85" id="'+(pinned?'pinRows':'recentRows')+'">'+list.map(r=>{
  const n=state.runs.indexOf(r),title=taskName(r)
  return '<div class="historySong" data-record="'+esc(r.id)+'"><button title="'+esc(title.slice(0,180))+'" onclick="enterThread('+n+')"><span>'+esc(title.slice(0,70))+'</span></button>'+more84()+'</div>'
 }).join('')+(!list.length?'<div class="empty84">'+(pinned?T('右键任务可置顶','Right-click to pin'):T('暂无任务','No recent tasks'))+'</div>':'')+(list.length<rows.length?btn(T('显示更多','Show more'),'moreRecent()','link more85'):'')+'</div></div>'
}
function more84(){return '<button class="more84" aria-label="'+T('更多操作','More actions')+'" onclick="menu84(event)">···</button>'}
let context84=null
function hide84(){document.getElementById('menu84')?.remove()}
function menu84(e){
 const row=e.target.closest('[data-record],[data-song]')
 if(!row)return
 e.preventDefault();hide84()
 const id=row.dataset.record,k=Number(row.dataset.song)
 const r=id?state.runs.find(r=>r.id===id):null
 if(id&&!r)return
 context84={id,k}
 const el=document.createElement('div');el.id='menu84';el.setAttribute('role','menu')
 const actions=[[T('重命名','Rename'),'rename']]
 if(r)actions.push([T('归档','Archive'),'archive'],[r.pin?T('取消置顶','Unpin'):T('置顶','Pin'),'pin'],[T('删除','Delete'),'delete'])
 else if(!jobs.has(k))actions.push([T('关闭旋律','Close melody'),'close'])
 el.innerHTML=actions.map(([s,a])=>btn(s,"act84('"+a+"')",a==='delete'?'danger':'')).join('')
 document.body.append(el);const rect=row.getBoundingClientRect()
 el.style.left=Math.max(6,Math.min(innerWidth-el.offsetWidth-8,e.clientX||rect.right))+'px'
 el.style.top=Math.max(6,Math.min(innerHeight-el.offsetHeight-8,e.clientY||rect.top))+'px'
 el.firstChild.focus({preventScroll:true})
}
document.addEventListener('contextmenu',menu84)
document.addEventListener('pointerdown',e=>{if(!e.target.closest('#menu84'))hide84()},true)
window.addEventListener('blur',hide84)
window.addEventListener('resize',hide84)
document.addEventListener('keydown',e=>{
 if(!$('menu84'))return
 if(e.key==='Escape')hide84()
 if(['ArrowUp','ArrowDown'].includes(e.key)){
  e.preventDefault();const list=[...$('menu84').children];list[(list.indexOf(document.activeElement)+(e.key==='ArrowUp'?-1:1)+list.length)%list.length].focus()
 }
})
async function act84(action){
 hide84()
 if(writing||!context84)return
 let {id,k}=context84
 const track=k===melodyId?snapshot():tracks.get(k)
 if(!id&&!track)return
 if(action==='close')return closeMelody(k)
 if(!id&&track.current)id=track.current.id
 const r=id?state.runs.find(r=>r.id===id)||track?.current:null
 if(id&&!r)return
 const i=state.runs.indexOf(r)
 if(action==='rename'){
  pop(T('重命名','Rename'),'<form class="stack" onsubmit="event.preventDefault();act84(\'commit\')"><input aria-label="'+T('名称','Name')+'" maxlength="90" id="title84" value="'+esc((r?taskName(r):songTitle(k,track)).slice(0,90))+'"><div class="row"><button type="button" onclick="closePop()">'+T('取消','Cancel')+'</button><button class="primary">'+T('保存','Save')+'</button></div></form>')
  $('title84').select();return
 }
 if(action==='archive'||action==='delete')return changeTask(i,action==='delete')
 const name=$('title84')?.value.trim()
 if(action==='commit'&&!name)return notify(T('请输入名称','Enter a name'))
 if(i>=0&&running84(r))return notify(T('请在重试结束后修改','Wait for the retry to finish'))
 writing=true
 try{
  const patch=action==='pin'?{pin:r.pin?0:Date.now()}:{title:name}
  if(i>=0){
   const next={...state,runs:state.runs.map(x=>sameThread(x,r)?{...x,...patch}:x)}
   next.rev=(await api('save',next)).rev;state=next
  }
  if(r)for(const a of [r,current,...[...tracks.values()].map(v=>v.current)])if(sameThread(a,r))Object.assign(a,patch)
  if(name){
   if(k)songNames.set(k,name)
   for(const [key,v] of tracks)if(id&&sameThread(v.current,r))songNames.set(key,name)
   if(id&&sameThread(current,r))songNames.set(melodyId,name)
   closePop()
  }
  render()
 }catch(e){notify(e.message)}finally{writing=false}
}

// A persisted run is one turn. Older records are their own root.
function threadKey(r){return r?.threadId||r?.id}
function sameThread(a,b){return !!a&&!!b&&threadKey(a)===threadKey(b)}
function roundsOf(r){return state.runs.filter(x=>sameThread(x,r)).sort((a,b)=>(a.round||1)-(b.round||1))}
function heads84(rows){
 const byId=new Map()
 for(const r of rows){
  const old=byId.get(threadKey(r))
  if(!old||(r.round||1)>(old.round||1))byId.set(threadKey(r),r)
 }
 return [...byId.values()]
}
function running84(r){return [...jobs.values()].some(j=>sameThread(j.r,r))}
function parent84(){
 if(!online||busy||!current?.online||current.format!==4)return null
 const r=roundsOf(current).at(-1)
 return r&&!r.archived&&r.id===current.id?r:null
}
function enterThread(i){
 if(writing||receiving||busy&&!online)return
 const r=state.runs[i]
 if(!r)return
 if(r.archived||!r.online||r.format!==4)return openRun(i)
 captureDesk()
 const found=[...tracks].sort((a,b)=>Number(b[1].busy)-Number(a[1].busy)).find(([id,v])=>sameThread(v.current,r))
 if(found){selectMelody(found[0]);scrollChat84();return}
 if(!busy&&!draft&&!attachments.length&&!artDraft&&!songNames.has(melodyId))tracks.delete(melodyId)
 melodyId=++serial;expanded=true;pending=null;current=roundsOf(r).at(-1);phase=-1;draft='';busy=stop=false
 active=new Set();live={};openedVoice=-1;focusSlot=0;previousRoster=arrangement=null
 roster=structuredClone(current.members);artDraft=current.creation?structuredClone(current.creation):null
 resetMaterials();songNames.set(melodyId,taskName(current));go(0);scrollChat84()
}
function scrollChat84(){
 const el=$('chat84')
 if(el)el.scrollTop=el.scrollHeight
}
function answer84(r){return r.steps.at(-1)?.findings.join('\n')||''}
function history84(r){
 const excerpt=(s,n)=>s.length<=n?s:s.slice(0,n*0.7)+" … "+s.slice(-Math.floor(n*0.3))
 return roundsOf(r).slice(-6).map(t=>({
  round:t.round||1,request:excerpt(t.task,t===r?2200:600),status:t.status,
  worker:excerpt(t.steps.slice(1,-1).map(s=>s.findings.join('\n')).join('\n'),t===r?5000:600),
  result:excerpt(answer84(t),t===r?4000:900),files:(t.files||[]).slice(0,8).map(f=>f.name.slice(0,120))
 }))
}
function chat84(r){
 if(!r)return ''
 const turns=roundsOf(r)
 return '<section class="thread84"><div class="bar"><b>'+esc(taskName(r).slice(0,80))+'</b><small>'+T('共 '+turns.length+' 轮',turns.length+' turns')+'</small></div><div id="chat84">'+turns.map(x=>{
  const i=state.runs.indexOf(x)
  return '<div class="ask84">'+esc(x.task)+'</div><div class="bar"><small>'+esc((english?'Turn '+(x.round||1):'第 '+(x.round||1)+' 轮')+' · '+statusText(x.status)+' · '+x.time)+'</small><div class="row">'+(x.outputDir?btn(T('打开产出文件夹','Open output folder'),'openFiles('+i+')','mini link'):'')+btn(T('本轮详情','Turn details'),'openRun('+i+')','mini link')+'</div></div>'+md(answer84(x))+inlineFiles86(x,i)+(x.error?'<p class="danger">'+esc(x.error)+'</p>':'')
 }).join('')+'</div></section>'
}

let recentLimit=3
function moreRecent(){
 recentLimit+=10
 syncNav()
}
function saveListOffsets(){
 const offsets=['recentRows','pinRows','liveRows'].map(id=>[$(id)?.scrollTop||0,id])
 return ()=>{for(const [y,id] of offsets)if($(id))$(id).scrollTop=y}
}
function fileShelf(){
 if(!online||busy||!attachments.length)return ''
 const n=attachments.filter(f=>f.on).length
 return '<div class="shelf85" id="fileShelf"><div class="bar"><b>'+T('附件','Attachments')+' · '+n+' / '+attachments.length+'</b><div class="row">'+btn(n===attachments.length?T('全部取消','Deselect all'):T('全选','Select all'),'checkFiles85('+(n!==attachments.length)+')','mini link')+'</div></div><div class="cards85">'+attachments.map((f,i)=>{
  const leaf=f.name.split('/').pop(),ext=leaf.includes('.')?leaf.split('.').pop().slice(0,6).toUpperCase():'TXT'
  const info=f.source?T('仅文件信息','Metadata only'):f.file?f.file.size.toLocaleString()+' B':f.text.length.toLocaleString()+T(' 字符',' chars')
  const name=esc(f.name)
  return '<div class="card85" title="'+name+'"><input type="checkbox" aria-label="'+T('共享 ','Share ')+name+'" '+(f.on?'checked':'')+' onchange="attachments['+i+'].on=this.checked;refreshFiles85()"><span class="ext85">'+esc(ext)+'</span><div class="meta85">'+(f.source?'<span>'+esc(leaf)+'</span>':'<button onclick="showSkillText(attachments['+i+'])">'+esc(leaf)+'</button>')+'<small>'+info+'</small></div>'+(f.source?'<label><input type="checkbox" '+(f.copy?'checked ':'')+(f.on?'':'disabled ')+'onchange="attachments['+i+'].copy=this.checked">'+T('本机副本','Local copy')+'</label>':'')+'<button class="remove85" aria-label="'+T('移除 ','Remove ')+name+'" onclick="attachments.splice('+i+',1);importMessage=String();refreshFiles85()">×</button></div>'
 }).join('')+'</div>'+(importMessage?'<small class="import85">'+esc(importMessage)+'</small>':'')+originalNote84()+'</div>'
}
function checkFiles85(value){attachments.forEach(f=>f.on=value);refreshFiles85()}
function refreshFiles85(last=false){
 const box=$('fileSlot')
 if(!box)return
 const y=box.querySelector('.cards85')?.scrollTop||0
 box.innerHTML=fileShelf()
 const cards=box.querySelector('.cards85')
 if(cards)cards.scrollTop=last?cards.scrollHeight:y
}
