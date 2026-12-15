// Only the selected melody owns the editor. In-flight calls keep their own run context.
const lateRuns=[]
document.getElementById('modal').addEventListener('close',()=>{
 if(!lateRuns.length||$('modal').open)return
 while(lateRuns.length){
  const id=lateRuns.pop(),k=state.runs.findIndex(x=>x.id===id)
  if(k>=0)state.runs.unshift(...state.runs.splice(k,1))
 }
 syncNav()
 if(page===3||page===5&&section===2)render()
})
let melodyId=1,serial=1,expanded=true,tracks=new Map(),jobs=new Map(),finishing=Promise.resolve()
function snapshot(){
 return {draft,current,phase,busy,roster,active,live,stop,chosen,selected,attachments,importMessage,shareAllDefault,artDraft,arrangement,previousRoster,focusSlot,openedVoice}
}
function captureDesk(){
 if(!online)switchDesk(true)
 tracks.set(melodyId,snapshot())
}
function selectMelody(id){
 if(writing||receiving||busy&&!online)return
 captureDesk()
 const v=tracks.get(id)
 if(!v)return
 melodyId=id
 ;({draft,current,phase,busy,roster,active,live,stop,chosen,selected,attachments,importMessage,shareAllDefault,artDraft,arrangement,previousRoster,focusSlot,openedVoice}=v)
 if(shareAllDefault&&!busy)resetSharing()
 pending=null;expanded=true;go(0)
}
function addMelody(){
 if(writing||receiving||busy&&!online)return
 captureDesk()
 if(!songNames.has(melodyId)&&!busy&&!draft&&!current&&!attachments.length&&page===0&&!artDraft){resetMaterials();render();return}
 if(!busy&&current&&(!draft||draft===current.task)&&!attachments.length)tracks.delete(melodyId)
 melodyId=++serial;expanded=true;pending=null;current=null;phase=-1;draft='';busy=stop=false
 active=new Set();live={};openedVoice=-1;focusSlot=0;previousRoster=arrangement=artDraft=null
 roster=structuredClone(roster);resetMaterials();go(0)
}
function closeMelody(id){
 const a=id===melodyId?snapshot():tracks.get(id)
 if(!a||a.busy||writing||receiving||!online)return
 if((a.attachments.length||a.draft&&a.draft!==a.current?.task)&&!confirm(T('关闭并丢弃这条旋律的草稿？','Discard this melody draft?')))return
 if(id===melodyId){
  const next=[...tracks.keys()].find(k=>k!==id)
  if(next)selectMelody(next)
  else{current=null;draft='';resetMaterials();artDraft=null;phase=-1;melodyId=++serial}
 }
 tracks.delete(id);songNames.delete(id);render()
}
let reopen85
function deskMenu(){
 if(writing||busy&&!online)return
 const next=page!==0||!expanded
 if(!next)reopen85=saveListOffsets()
 const restore=next&&!expanded?reopen85:null
 expanded=next;go(0);restore?.()
}
function sideList(){
 if(!expanded)return ''
 const all=new Map(tracks)
 all.set(melodyId,online?snapshot():{...sessions[1],busy:false})
 return '<div class="songs" id="liveRows">'+[...all].sort((a,b)=>Number(!!b[1].busy)-Number(!!a[1].busy)||b[0]-a[0]).map(([id,s])=>{
 const title=songTitle(id,s)
 const c=s.current
 const hasWarning=s.busy&&Object.values(s.live||{}).some(a=>a.warn)
 return '<div data-song="'+id+'" class="song '+(id===melodyId&&!page?'here':'')+'"><button title="'+esc(title.slice(0,160))+'" onclick="selectMelody('+id+')"><i class="'+(s.busy?'beat':'')+'">♪</i><span>'+esc(title.slice(0,50))+'</span>'+(s.busy?'<small>'+(hasWarning?'! ': '')+c.steps.length+'/'+c.team.length+'</small>':'')+'</button>'+more84()+'</div>'
 }).join('')+'</div>'+historyGroup(true)+historyGroup(false)
}
function openById(id){const k=state.runs.findIndex(r=>r.id===id);if(k>=0)openRun(k)}
let navMarkup=''
function syncNav(){
 const box=$('songsBox');if(!box)return
 const html=sideList()
 if(box.dataset.current==='yes'&&navMarkup===html)return
 const restore=saveListOffsets()
 box.innerHTML=navMarkup=html;box.dataset.current='yes';restore()
}
function paintJob(ctx){
 if(ctx.id!==melodyId||!online||page!==0){syncNav();return}
 refreshBoard();syncNav()
}
setInterval(()=>{
 for(const ctx of jobs.values()){
  let changed=false
  for(const a of Object.values(ctx.live)){
   if(a.warn||Date.now()-a.last<60000)continue
   a.warn=true;changed=true
   notify('♪ '+ctx.r.task.slice(0,18)+T(' · 60 秒未收到新事件，可展开成员检查',' · No new events for 60s. Inspect the member.'))
  }
  if(changed)paintJob(ctx)
 }
},2000)
function waitingBanner(){
 return Object.entries(live).filter(([,a])=>a.warn).map(([i,a])=>'<div class="stalled">'+esc(displayLabel(+i,current.team.length))+T(' · 超过 60 秒没有新事件，客户端可能仍在运行。',' · No events for 60s. The client may still be running.')+btn(T('查看','Inspect'),'showVoice('+i+')','mini link')+'</div>').join('')
}
function stopPart(i){
 const ctx=jobs.get(melodyId),a=ctx?.live[i]
 if(!a||a.stopping||!confirm(T('仅停止这位成员？已发送的请求可能计费，已写入的文件会保留。','Stop just this member? Charges may apply. Existing files will remain.')))return
 a.stopping=true;a.action=T('正在停止','Stopping');api('toolStop',{task:ctx.r.id,index:i});paintJob(ctx)
}
function failureHistory(r){
 const rows=r.failures||[]
 if(!rows.length)return ''
 return '<details class="failLog"><summary>'+T('查看失败与停止记录','Failures and stops')+' · '+rows.length+'</summary>'+rows.map(f=>'<article><b>'+esc(displayLabel(f.index,r.team.length)+' · '+f.provider+' / '+f.model)+'</b><p class="danger">'+esc(f.error)+'</p>'+(f.partial?'<details><summary>'+T('查看已保留的部分内容','View partial output')+'</summary><pre>'+esc(f.partial)+'</pre></details>':'')+traces(f.events)+'</article>').join('')+'</details>'
}
function retryButtons(r){
 if(busy||!r.online||r.format!==4||r.archived||!r.steps.some(s=>s.index===0)||jobsHas(r.id))return ''
 return r.members.map((m,i)=>!i||i===r.members.length-1||r.steps.some(s=>s.index===i)?'':'<div class="bar recover"><span>'+esc(displayLabel(i,r.members.length)+' · '+m.p)+'</span><div class="row">'+btn(T('单独重试','Retry worker'),"recoverPart('"+r.id+"',"+i+")",'mini line')+btn(T('更换模型','Replace model'),"recoverPart('"+r.id+"',"+i+",true)",'mini link')+'</div></div>').join('')
}
function jobsHas(id){return [...jobs.values()].some(x=>x.r.id===id)}
function recoverPart(id,i,change=false){
 const r=state.runs.find(x=>x.id===id)
 if(!r||busy||writing||jobsHas(id)||i<1||i>=r.members.length-1||r.steps.some(x=>x.index===i))return
 const m=r.members[i]
 if(change){
  pop(T('更换执行成员','Replace worker'),'<div class="stack"><select id="reviewP" onchange="reviewDefault()">'+providers.map(p=>'<option '+(p===m.p?'selected':'')+' value="'+p+'">'+esc(providerNames[p])+'</option>').join('')+'</select><input id="reviewM" value="'+esc(m.model)+'">'+btn(T('确认重试','Retry'),"recoverPart('"+id+"',"+i+")",'primary')+'</div>');return
 }
 const next=structuredClone(r),p=$('reviewP')?.value||m.p,model=($('reviewM')?.value??m.model).trim()
 if(!model||!providers.includes(p)||!client(p)&&!keys[p]||/^sk-|^AIza/.test(model)||Object.values(keys).includes(model))return notify(T('请检查模型与密钥','Check model and credentials'))
 const review=r.steps.length===r.members.length-2
 if(!confirm(T('向该成员发送原始共享材料和分工，可能计费。已有文件会保留，请检查重复输出。','Send original shared context and plan to this worker. Charges may apply. Check for duplicate files.')+'\n'+p+' / '+model+(review?'\n'+T('成功后自动复核 · ','Review after success · ')+r.members.at(-1).p+' / '+r.members.at(-1).model:'')))return
 next.team[i]=p;Object.assign(next.members[i],{p,model,effort:changedEffort(m,p,model)});delete next.error
 next.status=T('进行中','Running')
 closePop();if(current?.id!==id)addMelody()
 draft=r.task;pending=next;go(0);return run(true,i)
}
let dragNote=-1
function moveNote(from,to){
 if(busy||writing||from===to||Math.min(from,to)<0||Math.max(from,to)>=roster.length)return
 const next=roster.slice(),edge=[from,to].some(i=>i===0||i===next.length-1)
 if(edge)[next[from],next[to]]=[next[to],next[from]]
 else next.splice(to,0,next.splice(from,1)[0])
 return storeRoster(next).then(ok=>{if(ok){arrangement=previousRoster=null;focusSlot=to;render();if(edge)notify(T("已交换角色，请核对成员职责","Roles swapped. Check assignments."))}})
}
function noteOver(e,i){
 if(dragNote<0||isFileDrag(e))return
 e.preventDefault();e.dataTransfer.dropEffect='move'
 e.currentTarget.classList.add('dropNote')
 const rail=$('rail'),rect=rail.getBoundingClientRect()
 if(e.clientX<rect.left+45)rail.scrollLeft-=20
 if(e.clientX>rect.right-45)rail.scrollLeft+=20
}
function noteAttrs(i,n){
 if(busy)return ''
 return 'draggable="true" ondragstart="dragNote='+i+';event.dataTransfer.setData(\'text/plain\',\'♪\');event.dataTransfer.effectAllowed=\'move\'" ondragover="noteOver(event,'+i+')" ondragleave="this.classList.remove(\'dropNote\')" ondrop="event.preventDefault();this.classList.remove(\'dropNote\');moveNote(dragNote,'+i+')" ondragend="dragNote=-1" onkeydown="if(event.altKey&&[\'ArrowLeft\',\'ArrowRight\'].includes(event.key)){event.preventDefault();moveNote('+i+','+i+'+(event.key===\'ArrowLeft\'?-1:1))}" '
}

const pageDrafts=new WeakMap()
function sharedSize(){
 return materialBundle().memories.reduce((n,s)=>n+s.length,0)+skills.filter(s=>selected.includes(s.name)).reduce((n,s)=>n+s.body.length,0)+attachments.filter(a=>a.on).reduce((n,x)=>n+(x.file?.size||x.text.length),0)
}
function prepareContext(bundle){
 const items=[]
 if(!attachments.some(f=>f.file&&f.on)&&JSON.stringify(bundle).length<=56000)return items
 function ref(name,text,file,enc){
  const doc=items.push({name,text,file,enc})-1
  return {doc,name,...(file?{bytes:file.size}:{characters:text.length}),preview:text.slice(0,Math.min(300,Math.floor(26000/Math.max(1,bundle.skills.length+bundle.memories.length+(bundle.attachments?.length||0))))),tool:'read_shared'}
 }
 bundle.memories=bundle.memories.map((text,i)=>ref('Memory '+(i+1),text))
 bundle.skills=bundle.skills.map(({name,body})=>ref(name,body))
 if(bundle.attachments)bundle.attachments=attachments.filter(f=>f.on).map((f,i)=>ref(f.name,bundle.attachments[i].text,f.file,f.enc))
 return items
}
async function publishPages(ctx,items){
 for(const [doc,item] of items.entries()){
  let append=false
  async function push(text){
   if(ctx.stop)throw Error(T('已停止','Stopped'))
   if(text.includes('\0'))throw Error(T('非文本文件 · ','Binary file · ')+item.name)
   await api('sharedPage',{task:ctx.r.id,doc,text,append});append=true
  }
  if(item.file){
   const reader=item.file.stream().pipeThrough(new TextDecoderStream(item.enc||'utf-8',{fatal:true})).getReader()
   try{while(true){const {done,value}=await reader.read();if(done)break;await push(value)}}finally{reader.releaseLock()}
  }else{
   for(let off=0;off<item.text.length;){
    let end=Math.min(off+200000,item.text.length)
    if(/[\uD800-\uDBFF]/.test(item.text[end-1])&&end<item.text.length)end--
    await push(item.text.slice(off,end));off=end
   }
  }
  if(!append)await push('')
 }
}

function workerActions(i){
 const j=jobs.get(melodyId),a=j?.live[i]
 if(!a||i<=0||i>=j.r.members.length-1||j.stop)return ''
 if(a.stopping)return '<small>'+T('等待原调用结束…','Waiting for the previous call…')+'</small>'
 return '<div class="row">'+btn(T('停止此成员','Stop worker'),'stopPart('+i+')','mini danger')+btn(T('停止并重试','Restart'),'restartPart('+i+')','mini line')+btn(T('更换模型','Replace model'),'restartPart('+i+',true)','mini line')+'</div>'
}
function restartPart(i,change=false){
 const j=jobs.get(melodyId),a=j?.live[i]
 if(!a||a.stopping||j.stop||i<=0||i>=j.r.members.length-1)return
 const m=j.r.members[i]
 if(change){
  pop(T('更换执行成员','Replace worker'),'<div class="stack"><select id="reviewP" onchange="reviewDefault()">'+providers.map(p=>'<option '+(p===m.p?'selected':'')+' value="'+p+'">'+esc(providerNames[p])+'</option>').join('')+'</select><input id="reviewM" value="'+esc(m.model)+'">'+btn(T('停止并更换','Stop and replace'),"if(jobs.get(melodyId)?.live["+i+"]?.start==="+a.start+")restartPart("+i+");else closePop()",'primary')+'</div>');return
 }
 const p=$('reviewP')?.value||m.p,model=($('reviewM')?.value??m.model).trim()
 if(!model||!providers.includes(p)||!client(p)&&!j.keys[p]||/^sk-|^AIza/.test(model)||Object.values(j.keys).includes(model))return notify(T('请检查模型与密钥','Check model and credentials'))
 if(!confirm(T('停止原调用，向以下成员重新发送材料与分工？可能重复计费，已有文件将保留。','Stop the active call and resend context and instructions? Both attempts may be billed. Files will be kept.')+'\n'+p+' / '+model))return
 if($('reviewP'))closePop()
 a.restart={p,model,effort:changedEffort(m,p,model)};a.stopping=true;a.action=T('等待原调用结束','Waiting for previous call')
 api('toolStop',{task:j.r.id,index:i});paintJob(j)
}
