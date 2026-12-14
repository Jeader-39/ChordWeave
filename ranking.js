// Persistent order is independent of transient credentials and the workspace revision.
let ranks={order:[],first:true,used:{}}, drag=null, suppressClick=false
function readRanks(saved){
 let v=saved||{}
 ranks={first:v.first!==false,order:[...new Set([...(v.order||[]),...providers])].filter(p=>providers.includes(p)),used:v.used||{}}
 for(let r of state.runs){
  if(!r.online)continue
  for(let s of r.steps){
   let p=s.agent_id.split(' / ').pop()
   if(providers.includes(p)&&s.requestedModel&&s.findings?.[0])markUsed(p,s.requestedModel,false)
  }
 }
 if(!form&&ranks.first)provider=ordered()[0]
}
let savingRanks=Promise.resolve()
function persistRanks(){
 const snapshot=JSON.parse(JSON.stringify(ranks))
 savingRanks=savingRanks.then(()=>api('rankSave',snapshot)).catch(()=>notify(T('排序保存失败','Could not save order')))
 return savingRanks
}
function markUsed(p,id,save=true){
 if(!id||!providers.includes(p)||/^sk-|^AIza/.test(id)||Object.values(keys).includes(id)||Object.values(form?.keys||{}).includes(id))return
 if(save)failedChecks.delete(regKey(p,id))
 const list=ranks.used[p]??=[]
 if(!list.includes(id)){list.push(id);if(save)persistRanks()}
}
function used(p){return !!ranks.used[p]?.length}
function ordered(){
 const list=ranks.order.slice()
 return ranks.first?list.sort((a,b)=>Number(used(b))-Number(used(a))):list
}
function rankedIds(ids,p){
 if(!ranks.first)return ids
 const set=new Set(ranks.used[p]||[])
 return [...ids].sort((a,b)=>Number(set.has(b))-Number(set.has(a)))
}
function sourceRows(){
 let prev=null
 return ordered().map(n=>{
  const group=used(n)
  const heading=ranks.first&&group!==prev?'<div class="tier">'+(group?T('调用成功过','Previously used'):T('暂无成功记录','No successful calls'))+'</div>':''
  prev=group
  const status=group?T('有成功调用记录，不代表当前密钥有效','Past success does not validate the current key'):T('尚无成功调用记录','No successful calls yet')
  return heading+'<button type="button" class="vendor '+(n===provider?'picked':'')+'" data-source="'+n+'" title="'+status+'" onpointerdown="beginHold(event)" onkeydown="shiftSource(event)" onclick="if(!suppressClick)selectProvider('+providers.indexOf(n)+')"><span class="handle" aria-hidden="true">⠿</span><span class="vendorName">'+esc(providerNames[n])+'</span>'+(group?'<span class="prior" aria-hidden="true">✓</span>':'')+'<i id="dot'+n+'" title="'+T('已填密钥','Key entered')+'" '+(form.keys[n]?'':'hidden')+'></i></button>'
 }).join('')
}
function sourcePane(){
 return '<div class="rankHead"><label><input type="checkbox" id="priority" onchange="setPriority(this.checked)" '+(ranks.first?'checked':'')+'>'+T('成功优先','Success first')+'</label>'+btn(T('重置','Reset'),'resetRanks()','mini link')+'</div><div id="sourcesList">'+sourceRows()+'</div>'
}
function redrawSources(){
 if(page===4&&$('sourcesList')&&!drag)$('sourcesList').innerHTML=sourceRows()
}
function setPriority(on){
 ranks.first=on;persistRanks();redrawSources();searchIds()
}
function resetRanks(){
 ranks.order=[...providers];$('priority').checked=true;setPriority(true)
}
function groupOf(n){return ordered().filter(x=>!ranks.first||used(x)===used(n))}
function reorder(from,to){
 const list=groupOf(from),a=list.indexOf(from),b=list.indexOf(to)
 if(a<0||b<0||a===b)return
 list.splice(b,0,list.splice(a,1)[0])
 let idx=0
 ranks.order=ranks.order.map(x=>list.includes(x)?list[idx++]:x)
 persistRanks();redrawSources()
 document.querySelector('[data-source="'+from+'"]')?.focus({preventScroll:true})
}
function shiftSource(e){
 if(!e.altKey||!['ArrowUp','ArrowDown'].includes(e.key))return
 e.preventDefault()
 const p=e.currentTarget.dataset.source,list=groupOf(p)
 reorder(p,list[list.indexOf(p)+(e.key==='ArrowUp'?-1:1)])
}
function beginHold(e){
 if(drag||e.button!==0||!e.isPrimary)return
 const el=e.currentTarget
 if(e.isTrusted&&el.setPointerCapture)el.setPointerCapture(e.pointerId)
 const d=drag={el,p:el.dataset.source,x:e.clientX,y:e.clientY,id:e.pointerId}
 d.timer=setTimeout(()=>{
  if(!el.isConnected||drag!==d)return finishHold(false)
  d.active=true;suppressClick=true
  d.box=el.getBoundingClientRect()
  d.grab=d.y-d.box.top
  d.rows=groupOf(d.p).map(p=>document.querySelector('[data-source="'+p+'"]'))
  d.el.classList.add('moving')
  document.body.classList.add('sorting')
  moveHeld(d,d.y)
 },360)
}
function moveHeld(d,y){
 d.lastY=y
 const boxes=d.rows.map(x=>x===d.el?d.box:x.getBoundingClientRect())
 const delta=Math.max(boxes[0].top,Math.min(boxes.at(-1).top,y-d.grab))-d.box.top
 d.el.style.transform='translateY('+delta+'px)'
 let i=boxes.findIndex(b=>b.top+b.height>y)
 if(i<0)i=boxes.length-1
 d.to=d.rows[i].dataset.source
 d.rows.forEach((x,j)=>{x.classList.toggle('before',j===i&&x!==d.el&&d.rows.indexOf(d.el)>i);x.classList.toggle('after',j===i&&x!==d.el&&d.rows.indexOf(d.el)<i)})
}
function finishHold(commit){
 const d=drag;if(!d)return
 drag=null;clearTimeout(d.timer)
 if(!d.active)return
 document.body.classList.remove('sorting')
 d.el.style.transform=''
 d.rows.forEach(x=>x.classList.remove('moving','before','after'))
 if(commit)reorder(d.p,d.to)
 setTimeout(()=>suppressClick=false,0)
}
document.addEventListener('pointermove',e=>{
 const d=drag;if(!d||e.pointerId!==d.id)return
 if(!d.active){if(Math.hypot(e.clientX-d.x,e.clientY-d.y)>7)finishHold(false);return}
 moveHeld(d,e.clientY)
})
document.addEventListener('pointerup',e=>{if(drag?.id===e.pointerId)finishHold(true)},true)
document.addEventListener('pointercancel',()=>finishHold(false))
document.addEventListener('keydown',e=>{if(e.key==='Escape')finishHold(false)})
window.addEventListener('blur',()=>finishHold(false))
window.addEventListener('scroll',()=>{if(drag?.active){drag.el.style.transform='';drag.box=drag.el.getBoundingClientRect();moveHeld(drag,drag.lastY)}})

