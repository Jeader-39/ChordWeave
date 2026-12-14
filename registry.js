let registry={},registrySave=Promise.resolve()
const facts=['name','version','context','output','inputs','outputs','reasoning','strength']
function regKey(p,id){return p+'|'+id}
function record(p,id){return registry[regKey(p,id)]||{}}
function persistRegistry(){
 const snapshot=structuredClone(registry)
 const job=registrySave.then(()=>api('infoSave',snapshot))
 registrySave=job.catch(()=>{})
 return job
}
async function updateRegistry(p,a){
 if(!a.info?.length)return
 for(const row of a.info){
  const k=regKey(p,row.id)
  const info={}
  for(const f of facts)if(row[f])info[f]=String(row[f]).slice(0,240)
  registry[k]={...registry[k],custom:registry[k]?.custom||{},info,updated:new Date().toISOString()}
 }
 try{await persistRegistry()}catch{notify(T('目录已读取，未能缓存','Catalog loaded but not cached'))}
}
function modelName(p,id){const r=record(p,id);return r.custom?.name||r.info?.name||id}
function describe(p,id){const name=modelName(p,id);return name===id?id:name+' · '+id}
function detailKey(p,id){const r=record(p,id);return [r.custom?.name,r.info?.name,id,r.custom?.version,r.info?.version].filter(Boolean).join(' ').toLowerCase()}
function origin(own,apiValue){
 return own?T('自定义','Custom'):apiValue?T('平台目录','Catalog'):T('未提供','Unknown')
}
function infoPanel(){
 const box=$('infoPanel')
 if(!box||page!==4)return
 let id=form.models[provider]||''
 if(!id){box.innerHTML='<small>'+T('选择或填写模型 ID 后可补充资料。','Select or enter an ID to edit model details.')+'</small>';return}
 const r=record(provider,id),c=r.custom||{},m=r.info||{}
 const bits=[T('名称 · ','Name · ')+origin(c.name,m.name)]
 if(c.context||m.context)bits.push(T('上下文 ','Context ')+Number(c.context||m.context).toLocaleString('en-US')+' ('+origin(c.context,m.context)+')')
 if(c.version||m.version)bits.push((c.version||m.version)+' ('+origin(c.version,m.version)+')')
 box.innerHTML='<div><b>'+esc(modelName(provider,id))+'</b><small>'+esc(bits.join(' · '))+'</small></div>'+btn(T('模型资料','Details'),'editInfo()','line mini','pencil')
}
function editInfo(){
 const p=provider,id=form.models[p]
 if(!id||/^sk-|^AIza/.test(id)||Object.values(form.keys).includes(id)||Object.values(keys).includes(id))return notify(T('请核对模型 ID','Check the model ID'))
 const r=record(p,id),custom=r.custom||{},m=r.info||{}
 const names=T(['显示名称','版本','上下文上限 · tokens','输出上限 · tokens','输入类型','输出类型','推理能力','擅长领域（用于主控分工）'],['Display name','Version','Context limit · tokens','Output limit · tokens','Input modalities','Output modalities','Reasoning','Strengths for task assignment'])
 const fields=facts.map((f,i)=>{
  let numeric=i===2||i===3
  return '<label><b>'+names[i]+' <span class="fieldSource">'+origin(custom[f],m[f])+'</span></b><input id="meta-'+f+'" autocomplete="off" '+(numeric?'type="number" min="1" step="1"':'maxlength="160"')+' value="'+esc(custom[f]||'')+'" placeholder="'+esc(m[f]||T('可选填','Optional'))+'"><small>'+T('平台目录 · ','Catalog · ')+esc(m[f]||T('未提供','Unknown'))+'</small></label>'
 }).join('')
 pop(T('模型资料','Model details'),'<div class="metaHead"><b>'+esc(p+' / '+id)+'</b><small>'+(r.updated?T('目录更新于 ','Catalog updated ')+new Date(r.updated).toLocaleString(english?'en-US':'zh-CN'):T('尚未获取目录资料','No catalog data yet'))+'</small></div><p class="quiet">'+T('擅长领域可供主控分工，其余手填值仅用于显示。留空跟随平台，更新目录不会覆盖手填值。','Strengths guide the lead. Other overrides affect display only. Leave blank to follow the catalog. Refreshing preserves your edits.')+'</p><div class="metaFields">'+fields+'</div><div class="bar bottom">'+btn(T('恢复平台值','Reset overrides'),'saveInfo(true)','link')+btn(T('保存资料','Save details'),'saveInfo(false)','primary')+'</div>')
}
async function saveInfo(reset){
 const p=provider,id=form.models[p],k=regKey(p,id),custom={}
 if(!reset)for(const f of facts){
  const input=$('meta-'+f),v=input.value.trim()
  if(input.validity.badInput||v&&['context','output'].includes(f)&&(!/^\d+$/.test(v)||!Number.isSafeInteger(+v)||+v<1))return notify(T('上限请填写正整数','Enter a positive integer limit'))
  if(v&&(/^sk-|^AIza/.test(v)||Object.values(form.keys).includes(v)||Object.values(keys).includes(v)))return notify(T('请勿填写密钥','Do not enter an API key'))
  if(v)custom[f]=v
 }
 const before=registry[k]
 registry[k]={...before,custom}
 try{await persistRegistry()}catch(e){if(before)registry[k]=before;else delete registry[k];return notify(e.message)}
 closePop();render();notify(T('模型资料已更新','Model details updated'))
}
