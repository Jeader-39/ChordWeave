
let abilityDB={profiles:{},strategy:0,weights:[5,2,1]},abilityList=[],abilityIndex=0
const dimensions=['quality','speed','economy','planning','review','coding','writing','analysis','creative','tools','vision']
function dimTitles(){return T(['综合质量','速度','省成本','任务规划','审查','编程','写作','分析','创意','工具调用','视觉理解'],['Quality','Speed','Economy','Planning','Review','Coding','Writing','Analysis','Creativity','Tool use','Vision'])}
function policies(){return T(['智能均衡','质量优先','效率优先','成本优先','自定义'],['Balanced','Quality','Speed','Cost','Custom'])}
function policyWeights(){return [[5,2,1],[10,0,0],[2,10,0],[2,1,10],abilityDB.weights][abilityDB.strategy]||[5,2,1]}
function profileOf(c){return abilityDB.profiles[regKey(c.p,c.model)]||{}}
function historyMetrics(){
 const stats=new Map()
 for(const run of state.runs.filter(r=>r.online)){
  for(const step of [...run.steps,...(run.failures||[])]){
   const p=step.provider||run.members?.[step.index]?.p||step.agent_id?.split(' / ').pop()
   const key=regKey(p,step.requestedModel||step.model),s=stats.get(key)||{ok:0,all:0,times:[],tool:0}
   s.all++
   if(step.findings){s.ok++;if(step.ms>0)s.times.push(step.ms);if(step.events?.some(x=>x.kind==='tool'))s.tool++}
   stats.set(key,s)
  }
 }
 for(const s of stats.values())s.ms=s.times.sort((a,b)=>a-b)[Math.floor(s.times.length/2)]
 return stats
}
// Local priors for exact model IDs. Never infer a benchmark score or a price.
const presets=new Map([
 ['gpt-6.3-astra',{quality:4,planning:5,review:4,coding:4,analysis:4}],
 ['kimi-k3.1-pro',{quality:4,planning:4,writing:4,analysis:4}],
 ['gemini-4-hydrogen-medium',{quality:4,vision:4,creative:4}],
 ['deepseek-flash',{speed:4}]
])
function autoRatings(c){
 const id=c.model.trim().toLowerCase(),base=presets.get(id)
 const parts=id.split(/[^a-z0-9]+/)
 const tier=parts.some(x=>['ultra','pro','opus','max'].includes(x))
 const fast=parts.some(x=>['flash','fast','mini','lite','highspeed','turbo','nano'].includes(x))
 const observed=c.history?.times?.length>=3
 let ratings={quality:tier?4:3,speed:fast?4:3,economy:3,...base,observed}
 if(observed)ratings.speed=c.history.ms<5000?5:c.history.ms<15000?4:c.history.ms<45000?3:2
 ratings.source=base?T('和弦预设 · 完整型号','ChordWeave preset · exact ID'):tier||fast?T('型号关键词估计','Name estimate'):T('无预设 · 中性值','No preset · neutral')
 return ratings
}
function scoreAbility(c,i,n,topic){
 const pr=profileOf(c),auto=autoRatings(c),w=policyWeights()
 const val=k=>pr[k]||auto[k]||3
 const role=i===0?['planning']:i===n-1?['review']:['coding','writing','analysis','creative','analysis','tools'].filter((k,j)=>specialties[j][0].test(topic))
 if(i>0&&i<n-1&&/海报|创作|艺术|视觉|创意|poster|artwork|design/i.test(topic))role.push('creative')
 if(/看图|图像识别|视觉复核|vision|image review/i.test(topic))role.push('vision')
 if(i>0&&i<n-1&&/MCP|操作|工具|automation|tools/i.test(topic))role.push('tools')
 const factors=dimensions.slice(0,3),roles=[...new Set(role)]
 const weighted=factors.reduce((v,k,j)=>v+w[j]*(val(k)-3),0)*32/Math.max(1,w.reduce((a,b)=>a+b,0))
 const fit=(abilityDB.strategy===2?0.5:1)*roles.reduce((v,k)=>v+(val(k)-3)*(pr[k]?20:10),0)/Math.max(1,roles.length)
 const h=c.history, reliability=h?.all>=3?Math.round(8*(h.ok/h.all-.75)):0
 const reasons=[auto.source]
 for(const k of [...roles,...factors])if(pr[k]||val(k)!==3)
  reasons.push(dimTitles()[dimensions.indexOf(k)]+' '+val(k)+'/5'+(pr[k]?T(' 手动',' manual'):k==='speed'&&auto.observed?T(' 实测',' observed'):''))
 if(!pr.economy&&abilityDB.strategy===3)reasons.push(T('成本未知','Cost unknown'))
 if(reliability)reasons.push(T('历史修正 ','History ')+reliability)
 return {points:weighted+fit+reliability,reason:reasons.join(' · ')}
}
async function saveAbility(next){
 if(writing||busy)return false
 writing=true
 try{await api('abilitySave',next);abilityDB=next;arrangement=null;previousRoster=null;return true}
 catch(e){notify(e.message);return false}finally{writing=false}
}
async function setStrategy(i){
 if(i===4)return capabilityPage(true)
 await saveAbility({...abilityDB,strategy:i});render()
}
function strategySelect(){
 return '<select class="policy" aria-label="'+T('编排策略','Assignment strategy')+'" onchange="setStrategy(+this.value)">'+policies().map((s,i)=>'<option value="'+i+'" '+(i===abilityDB.strategy?'selected':'')+'>'+s+'</option>').join('')+'</select>'
}
function capabilityPage(custom=false){
 if(busy||writing)return notify(T('任务结束后可修改','Edit after the current task'))
 const seen=new Map(eligibleModels(true).map(c=>[regKey(c.p,c.model),c]))
 for(const p of providers){
  for(const model of [state.models[p],...(cache[p]?.ids||[]),...Object.keys(registry).filter(k=>k.startsWith(p+'|')).map(k=>k.slice(p.length+1)),...Object.keys(abilityDB.profiles).filter(k=>k.startsWith(p+'|')).map(k=>k.slice(p.length+1))]){
   if(model&&!seen.has(regKey(p,model)))seen.set(regKey(p,model),{p,model,unready:true})
  }
 }
 abilityList=[...seen.values()];abilityIndex=0
 pop(T('模型能力库','Model capabilities'),'<div class="stack" id="abilities"><div class="bar"><b>'+T('编排策略','Strategy')+'</b><select class="policy" id="strategyEdit" onchange="weightView()">'+policies().map((s,i)=>'<option value="'+i+'" '+(i===(custom?4:abilityDB.strategy)?'selected':'')+'>'+s+'</option>').join('')+'</select></div><div id="weights"></div>'+
 (abilityList.length?'<label>'+T('平台与具体型号','Provider and model')+'<select id="profileModel" onchange="switchProfile(+this.value)">'+abilityList.map((c,i)=>'<option value="'+i+'">'+esc(c.p+' / '+c.model)+(c.unready?T(' · 暂不可编排',' · Ineligible'):'')+'</option>').join('')+'</select></label><div id="profileValues"></div>':'<small>'+T('请先在模型设置中添加型号。','Add a model in Models first.')+'</small>')+
 '<small>'+T('5 分最高。自动值参考和弦预设、型号和本机历史，未提供的项按中性处理。省成本分越高越省，需自行填写。只保存到本机。','5 is best. Automatic estimates use presets, names and local history. Unknowns are neutral. Set economy manually, higher means cheaper. Stored locally.')+'</small><div class="bar">'+btn(T('恢复此型号自动值','Reset model'),'resetProfile()','link mini')+btn(T('保存设置','Save changes'),'commitCapabilities()','primary')+'</div></div>')
 window.abilityDraft=structuredClone(abilityDB)
 weightView();profileView()
}
function weightView(){
 $('weights').innerHTML=+$('strategyEdit').value===4?'<div class="capGrid">'+dimTitles().slice(0,3).map((s,i)=>'<label>'+s+'<input id="cwW'+i+'" type="number" min="0" max="10" value="'+abilityDB.weights[i]+'"></label>').join('')+'</div>':''
}
function profileView(){
 const c=abilityList[abilityIndex];if(!c)return
 const v=abilityDraft.profiles[regKey(c.p,c.model)]||{},h=c.history,auto=autoRatings(c)
 $('profileValues').innerHTML='<small>'+esc(auto.source+T('（估计值，可手动覆盖）',' (estimate, editable)'))+'<br>'+esc(h?T('历史成功 ','Successful ')+h.ok+' / '+h.all+' · '+T('含工具事件 ','With tools ')+h.tool+(h.ms?' · '+T('中位耗时 ','Median ')+(h.ms/1000).toFixed(1)+' s':''):T('暂无本地任务样本','No local task samples'))+'</small><div class="capGrid">'+dimensions.map((k,i)=>'<label>'+dimTitles()[i]+'<select id="rating'+i+'"><option value="0">'+T('自动','Auto')+(auto[k]&&(auto[k]!==3||k==='speed'&&auto.observed)?' ≈ '+auto[k]:'')+'</option>'+[1,2,3,4,5].map(x=>'<option '+(v[k]===x?'selected':'')+'>'+x+'</option>').join('')+'</select></label>').join('')+'<label class="row"><input type="checkbox" id="omitModel" '+(v.omit?'checked':'')+'>'+T('排除编排','Exclude')+'</label></div>'
}
function stashProfile(){
 const c=abilityList[abilityIndex];if(!c)return
 const pr={omit:$('omitModel').checked}
 dimensions.forEach((k,i)=>pr[k]=+$('rating'+i).value)
 abilityDraft.profiles[regKey(c.p,c.model)]=pr
}
function switchProfile(i){stashProfile();abilityIndex=i;profileView()}
function resetProfile(){const c=abilityList[abilityIndex];if(c){delete abilityDraft.profiles[regKey(c.p,c.model)];profileView()}}
async function commitCapabilities(){
 stashProfile();abilityDraft.strategy=+$('strategyEdit').value
 if(abilityDraft.strategy===4){
  const w=[0,1,2].map(i=>+$('cwW'+i).value)
  if(!w.every(v=>Number.isInteger(v)&&v>=0&&v<=10)||!w.some(Boolean))return notify(T('请设置 0–10 的权重，至少一项大于 0','Use 0–10, with at least one positive weight'))
  abilityDraft.weights=w
 }
 if(await saveAbility(abilityDraft)){closePop();render();notify(T('能力库已保存，点击智能编排应用','Saved. Use Auto-assign to apply.'))}
}

