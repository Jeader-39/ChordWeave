
let previousRoster=null,arrangement=null
const failedChecks=new Set()
function eligibleModels(includeExcluded=false){
 const metrics=historyMetrics()
 const list=[]
 for(const p of ordered()){
  if(!client(p)&&!keys[p])continue
  const ids=new Set(ranks.used[p]||[])
  const seen=verified[p]
  if(seen?.id&&(client(p)||seen.key===keys[p])&&(p!=='Qwen'||seen.ws===(state.workspace||'')))ids.add(seen.id)
  for(const model of ids){
   if(!model||failedChecks.has(regKey(p,model))||/^sk-|^AIza/.test(model)||Object.values(keys).includes(model))continue
   if(seen?.id===model&&!client(p)&&(seen.key!==keys[p]||p==='Qwen'&&seen.ws!==(state.workspace||'')))continue
   const r=record(p,model)
   const fresh=seen?.id===model
   const info={...r.info,...r.custom}
   if(!includeExcluded&&profileOf({p,model}).omit)continue
   list.push({p,model,history:metrics.get(regKey(p,model)),info,fresh,details:detailKey(p,model),strength:info.strength||''})
  }
 }
 return list
}
const specialties=[
 [/代码|编程|软件|程序|开发|调试|脚本|网页|函数|前端|python|javascript|typescript|\bcode\b|coding|debug|programming|software|web app/i,/codex|coder|codebuddy|code[- ]|antigravity/i,'编程','coding'],
 [/文案|撰写|文章|文学|翻译|写作|报告|润色|内容创作|writing|editorial|essay|translation|report/i,/claude|sonnet|opus/i,'写作','writing'],
 [/分析|数学|数据|计算|推导|逻辑|算法|推理|reasoning|math|logic|data analysis/i,/reason|thinking|(?:^|[- ])r1\b|\bo[134]\b/i,'分析','analysis'],
 [/视觉|图片|图像|设计|美术|海报|幻灯片|演示文稿|ppt|vision|visual|design|image|slides/i,/vision|multimodal|(?:^|[- ])vl\b/i,'视觉设计','visual design'],
 [/搜索|联网|调研|研究|检索|search|research|browse/i,/research|search/i,'调研','research'],
 [/办公|表格|excel|word|office|文档|spreadsheet/i,/office/i,'办公文档','office work']
]
function matchSlot(c,m,i,n,task){
 const lead=i===0,review=i===n-1,worker=!lead&&!review,info=c.info
 const hints=c.p+' '+c.details
 const ability=scoreAbility(c,i,n,(m.job||'')+' '+task)
 let points=ability.points,reasons=ability.reason?[ability.reason]:[]
 const add=(v,s)=>{points+=v;if(s)reasons.push(s)}
 if(lead&&/规划|主控|统筹|分工|协调|拆解|架构|lead|plan|orchestrat|coordinat|architect/i.test(c.strength))add(45,T('擅长规划分工','Planning strength'))
 if(review&&/复核|审查|校验|检查|纠错|审核|验证|评审|测试|review|audit|verif|critique|proofread|test/i.test(c.strength))add(45,T('擅长复核','Review strength'))
 for(const [topic,modelHint,cn,en] of specialties){
  let explicit=topic.test(m.job||'')
  if(!explicit&&!topic.test(task))continue
  const label=T(cn,en)
  if(topic.test(c.strength))add(explicit?42:worker?28:5,T('专长匹配 · ','Strength · ')+label)
  else if(modelHint.test(hints))add(explicit?7:worker?4:1,T('型号线索 · ','Name hint · ')+label)
  if(worker&&cn==='视觉设计'&&/image|vision|图片|图像/i.test(info.inputs))add(5,T('支持图像输入','Image input'))
 }
 if(!worker){
  if(info.reasoning&&!/^(false|none|no|否|无|0)$/i.test(info.reasoning)||/推理|逻辑|reasoning|thinking|reasoner|(?:^|[- ])r1\b/i.test(c.strength+' '+hints))add(2,T('推理能力标注','Reasoning metadata'))
  if(+info.context>=64000)add(Math.min(2,Math.log2(+info.context/32000)),T('较长上下文','Long context'))
  if(+info.output>=8192)add(1,T('输出上限较高','High output limit'))
 }
 if(c.fresh)add(2,T('本次会话成功','Succeeded this session'))
 if(state.models[c.p]===c.model)add(2)

 return {points,reason:reasons.join(' · ')||T('历史成功记录与平台排序','Past success and provider order')}
}
function suggestRoster(members,pool,task){
 const n=members.length,counts=new Map(),result=[],why=[],tables=[]
 const slots=members.map((m,i)=>{
  const scores=pool.map(c=>({c,...matchSlot(c,m,i,n,task)})).sort((a,b)=>b.points-a.points)
  return {i,scores,priority:scores[0].points-(scores[1]?.points||0)}
 })
 for(const [i,m] of members.entries())if(m.locked){
  result[i]={...m};why[i]=T('手动固定','Pinned');tables[i]=[]
  const c=pool.find(x=>x.p===m.p&&x.model===m.model)
  if(c)counts.set(c,(counts.get(c)||0)+1)
 }
 const workers=slots.slice(1,-1).sort((a,b)=>b.priority-a.priority)
 const group=[slots[0],slots.at(-1)]
 group.push(...workers)
 for(const {i,scores} of group){
  if(result[i])continue
  const reuse=[34,12,20,20,24][abilityDB.strategy]||18
  const optionsAll=scores.map(x=>({...x,base:x.points,points:x.points-reuse*(counts.get(x.c)||0)})).sort((a,b)=>b.points-a.points)
  let options=optionsAll
  if((i===0||i===n-1)&&pool.length>1&&(i===0?result[n-1]:result[0])){
   const other=i===0?result[n-1]:result[0]
   options=options.filter(x=>x.c.p!==other.p||x.c.model!==other.model)
  }
  const peer=i===n-1?result[0]:i===0?result[n-1]:null
  if(peer&&options.some(x=>x.c.p!==peer.p)){
   const other=options.find(x=>x.c.p!==peer.p)
   if(other.points+12>=options[0].points)options=[other]
  }
  const {c,reason}=options[0]
  counts.set(c,(counts.get(c)||0)+1)
  tables[i]=optionsAll.map(x=>({name:x.c.p+" / "+x.c.model,score:x.points.toFixed(1),base:x.base.toFixed(1),reason:x.reason,chosen:x.c===c,blocked:!!peer&&x.c.p===peer.p&&x.c.model===peer.model&&pool.length>1}))
  result[i]={...members[i],p:c.p,model:c.model,effort:changedEffort(members[i],c.p,c.model)}
  why[i]=reason
 }
 return {result,why,tables}
}
function arrangementButtons(){
 return btn(T('能力库','Capabilities'),'capabilityPage()','mini link')+strategySelect()+btn(T('智能编排','Auto-assign'),'arrangeTeam()','mini link')+btn(T('添加执行成员','Add worker'),'editMember(-1)','link mini','plus')
}
function arrangementStatus(){
 if(!arrangement||busy)return ''
 return '<div class="arranged"><small>'+T('已按专长和成功记录编排','Assigned by strengths and past success')+(arrangement.reused?T(' · 部分模型复用',' · Some models reused'):'')+'</small><div>'+btn(T('查看依据','Why these models?'),'assignmentDetails()','link mini')+btn(T('撤销','Undo'),'undoTeam()','line mini')+'</div></div>'
}
function assignmentDetails(){
 if(!arrangement)return
 pop(T('编排依据','Assignment details'),'<small>'+T('分数仅用于本次排序。展开查看基础分 → 复用扣分后的分数。主控与复核尽量使用不同模型，跨平台候选差距在 12 分内时优先。预设为可修改的估计。','Relative scores only. Base → after reuse penalty. Lead and reviewer use distinct models when possible, preferring different providers within 12 points. Presets are editable estimates.')+'</small><div class="stack">'+roster.map((m,i)=>'<details class="bottom" style="overflow-wrap:anywhere"><summary>'+esc(displayLabel(i,roster.length)+' · '+m.p+' / '+m.model)+'</summary><small>'+esc(arrangement.why[i])+'</small>'+arrangement.tables[i].map(x=>'<p><b>'+esc((x.chosen?'✓ ':'')+x.name+' · '+x.base+' → '+x.score)+'</b><br><small>'+esc(x.blocked?T('主控与复核分离','Separate lead and reviewer'):x.reason)+'</small></p>').join('')+'</details>').join('')+'</div>')
}
async function storeRoster(next){
 if(!await artSave({members:next,team:[next[0].p,next[1].p,next.at(-1).p]}))return false
 roster=next;phase=-1;focusSlot=0;active.clear();return true
}
async function arrangeTeam(){
 if(busy||writing||!online)return
 const pool=eligibleModels()
 if(!pool.length)return pop(T('暂无已验证模型','No verified models'),'<p>'+T('请在模型设置中验证一次模型调用。只拉取目录的模型不会参与编排。','Verify a model in Models first. Catalog entries alone are excluded.')+'</p>'+btn(T('模型设置','Models'),'closePop();go(4)','primary'))
 const before=roster.map(m=>({...m}))
 const {result,why,tables}=suggestRoster(before,pool,$('draft').value)
 if(arrangement&&JSON.stringify(result)===JSON.stringify(before))return notify(T('已是当前推荐编排','Already using this arrangement'))
 if(await storeRoster(result)){
  previousRoster=before;arrangement={why,tables,reused:new Set(result.map(x=>regKey(x.p,x.model))).size<result.length}
  render()
 }
}
async function undoTeam(){
 if(busy||writing||!previousRoster)return
 if(await storeRoster(previousRoster)){previousRoster=null;arrangement=null;render()}
}

