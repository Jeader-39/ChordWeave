function showSkillText(item){
 if(!item||$('skillReader'))return
 const dialog=document.createElement('dialog')
 dialog.id='skillReader'
 dialog.setAttribute('aria-labelledby','skillHeading')
 const text=item.body??item.text??item.preview??''
 dialog.innerHTML='<div><small>'+T(item.body?'技能说明':'导入预览','Skill '+(item.body?'instructions':'preview'))+'</small><h2 id="skillHeading">'+esc(item.name)+'</h2></div><pre tabindex="0" autofocus></pre><div class="bar"><small>'+text.length.toLocaleString()+T(' 字符 · Esc 关闭',' characters · Esc to close')+'</small><button type="button" class="primary" id="closeReader">'+ico('x')+T('关闭','Close')+'</button></div>'
 dialog.querySelector('pre').textContent=text
 dialog.querySelector('button').onclick=()=>dialog.close()
 dialog.onclose=()=>dialog.remove()
 document.body.append(dialog)
 dialog.showModal()
}
function chooseAllSkills(overwrite){
 importPlan.forEach(({old,rows},i)=>{
  if(old?.local)return
  const choices=document.getElementsByName('conflict'+i)
  if(!choices.length)return
  const checked=Array.from(choices).find(c=>c.checked&&c.value!=='-1')
  const next=overwrite?(checked||choices[1]):choices[0]
  next.checked=true
 })
 syncImportCount()
}
function syncImportCount(){
 const selected=[...document.querySelectorAll('#skillPlan input:checked')].filter(c=>c.value!=='-1')
 const count=selected.filter(c=>importPlan[Number(c.name.slice(8))].old).length
 const added=selected.length-count+importPlan.filter(g=>!g.old&&g.rows.length===1).length
 $('planTotals').textContent=T('新增 '+added+' · 覆盖 '+count,added+' new · '+count+' replacements')
}
let foundSkills=[]
function library(){
 const actions='<div class="row">'+btn(T('刷新','Reload'),'init()','line mini')+btn(T('扫描本机','Scan PC'),'scanLibrary(0)','line mini')+btn(T('导入','Import'),'scanLibrary(1)','primary mini','plus')+'</div>'
 return title(T('技能库','Skills'),T('导入 SKILL.md 说明副本。脚本和依赖不会自动运行。','Import SKILL.md instructions. Scripts and dependencies never run automatically.'),actions)+
 '<div class="library">'+skills.map((s,i)=>'<article class="paper" data-skill="'+i+'"><div class="bar"><h3>'+esc(s.name)+'</h3><span class="tag">'+(i?s.imported?T('已导入','Imported'):'Skills Manager':T('内置','Built-in'))+'</span></div><p class="quiet section">'+T('依赖 · ','Dependencies · ')+esc(s.deps?.join('、')||T('未核验','Unverified'))+'</p><div class="skillButtons">'+btn(T('查看说明','View instructions'),'showSkillText(skills['+i+'])','link mini')+(i?btn(T('从和弦删除','Remove from ChordWeave'),'removeSkill('+i+')','danger mini'):'')+'</div></article>').join('')+'</div>'
}
async function scanLibrary(mode,scan=null){
 if(busy||writing)return
 writing=true
 try{
  const r=scan||await api('scanSkills',{mode})
  if(!r)return
  foundSkills=r.items
  pop(T('导入技能','Import skills'),'<div class="stack"><small>'+T('扫描常见技能目录，或自行选择文件夹。仅导入可信说明，每份最多 150 KB。','Scan common skills locations or choose a folder. Import trusted instructions only, up to 150 KB each.')+'</small><div class="bar">'+btn(T('选择文件夹','Choose folder'),'scanLibrary(2)','line mini')+btn(T('全选可用项','Select available'),"document.querySelectorAll('.skillPick:not(:disabled)').forEach(x=>x.checked=true)",'link mini')+'</div><div class="scroll">'+
   (r.items.map((s,i)=>'<div class="bottom"><label class="choice"><input class="skillPick" type="checkbox" value="'+i+'" '+(r.items.length===1?'checked':'')+'><span><b>'+esc(s.name)+'</b><small class="outputPath">'+esc(s.path)+'</small></span></label>'+btn(T('预览','Preview'),'showSkillText(foundSkills['+i+'])','link mini')+'</div>').join('')||T('未发现可用的 SKILL.md','No readable SKILL.md files found'))+
   '</div><small>'+r.items.length+T(' 项',' found')+(r.limited?T(' · 扫描达到上限，请选更具体的目录',' · Scan limit reached. Choose a narrower folder.'):'')+'</small>'+btn(T('导入所选','Import selected'),'importSkills()','primary')+'</div>')
 }finally{writing=false}
}
async function updateLibrary(q){
 if(busy||writing)return
 writing=true
 try{
  const lib=await api('changeSkills',q)
  skills=[builtin,...lib.items];skills.root=lib.root
  selected=selected.filter(s=>skills.some(v=>v.name===s)&&!q.names?.includes(s))
  if(shareAllDefault)resetSharing();foundSkills=[];closePop();render()
 }finally{writing=false}
}
let importPlan=[]
async function importSkills(){
 if(busy||writing)return
 const groups=new Map()
 for(const x of document.querySelectorAll('.skillPick:checked')){
  const row=foundSkills[+x.value],key=row.name.toLowerCase()
  if(!groups.has(key))groups.set(key,{rows:[],old:skills.find(s=>s.name.toLowerCase()===key)})
  groups.get(key).rows.push(row)
 }
 if(!groups.size)return notify(T('请选择技能','Choose skills'))
 importPlan=[...groups.values()]
 const conflicts=importPlan.map(({rows,old},i)=>{
  if(!old&&rows.length===1)return ''
  const label=old?T('保留现有版本','Keep existing'):T('跳过此项','Skip this skill')
  return '<section class="paper stack skillConflict"><b>'+esc(old?.name||rows[0].name)+'</b>'+
   (old?btn(T('查看现有说明','View existing instructions'),'showSkillText(importPlan['+i+'].old)','link mini'):'')+
   (old?.local?'<small>'+T('内置技能受保护，将跳过。','Built-in skill protected. Skipped.')+'</small>':
    '<label class="choice"><input type="radio" name="conflict'+i+'" value="-1" checked>'+label+'</label>'+
    rows.map((r,j)=>'<div><label class="choice"><input type="radio" name="conflict'+i+'" value="'+j+'"><span><b>'+(old?T('用此版本覆盖','Overwrite with this version'):T('导入此版本','Import this version'))+'</b><small class="outputPath">'+esc(r.path)+'</small></span></label>'+btn(T('预览新说明','Preview incoming instructions'),'showSkillText(importPlan['+i+'].rows['+j+'])','link mini')+'</div>').join(''))+'</section>'
 }).filter(Boolean)
 if(!conflicts.length)return confirmSkillImport()
 const multi=importPlan.some(g=>g.rows.length>1)
 pop(T('处理同名技能','Resolve duplicate skills'),'<div id="skillPlan" onchange="syncImportCount()"><small>'+T('仅替换和弦中的副本，原文件保持不变。','Only ChordWeave copies change. Original files stay intact.')+(multi?T(' 多个来源时，全部覆盖优先使用已选来源，否则选第一项。',' For multiple sources, use the selected source or the first one.'):'')+'</small><div class="bar"><div class="row">'+btn(T('全部保留','Keep all'),'chooseAllSkills(false)','line mini')+btn(T('全部覆盖','Overwrite all'),'chooseAllSkills(true)','line mini')+'</div><small id="planTotals" aria-live="polite"></small></div><div class="conflictList">'+conflicts.join('')+'</div><div class="bar">'+btn(T('取消','Cancel'),'closePop()','line')+btn(T('确认导入','Confirm import'),'confirmSkillImport()','primary')+'</div></div>')
 syncImportCount()
}
async function confirmSkillImport(){
 const tokens=[],names=[],overwrite=[]
 for(const [i,{rows,old}] of importPlan.entries()){
  if(old?.local)continue
  const j=!old&&rows.length===1?0:Number(document.querySelector('input[name="conflict'+i+'"]:checked')?.value??-1)
  if(!rows[j])continue
  tokens.push(rows[j].token);names.push(rows[j].name)
  if(old)overwrite.push(rows[j].token)
 }
 if(!tokens.length){closePop();return notify(T('未更改技能库','No changes made'))}
 await updateLibrary({tokens,names,overwrite})
}
async function removeSkill(i){
 if(i>0&&confirm(T('从和弦移除这项技能？原文件和历史快照将保留，可重新导入。','Remove this skill? Source files and historical snapshots remain. You can import it again.')+'\n'+skills[i].name))await updateLibrary({remove:skills[i].name})
}
function memorySwitch(){
 return '<div class="paper bar"><div><b>'+T('自动记忆','Automatic memory')+'</b><small>'+T('仅在本机从每轮任务原文提取明确偏好和自述信息。明文保存。新任务默认勾选，可在共享材料中取消。','Extract stated preferences and personal facts locally from each task. Stored in plain text. Selected for new tasks unless you deselect them.')+'</small></div><input id="learnToggle" type="checkbox" '+(state.autoLearn!==false?'checked':'')+' onchange="toggleLearning(this.checked)"></div>'
}
async function toggleLearning(value){
 if(busy||writing){render();return}
 writing=true
 try{const next={...state,autoLearn:value};next.rev=(await api('save',next)).rev;state=next}finally{writing=false;render()}
}
function learnFromTask(target,text){
 if(target.autoLearn===false||/不要记|别记|不保存|do not (remember|save)|don't (remember|save)/i.test(text))return
 const rules=[
 ['name',/^(?:我叫|我的名字是|请叫我|my name is |call me )/i],
 ['location',/^(?:我住在|我来自|我目前住在|I live in |I am from )/i],
 ['study',/^(?:我就读于|我的专业是|我是.{0,18}(?:学生|大[一二三四]|设计师|工程师|摄影师|程序员|老师)|I study |I am (?:a |an )|I'm (?:a |an ))/i],
 ['preference',/^(?:我(?:平时|一般|更|比较|一直)?(?:喜欢|偏好|习惯|不喜欢|希望以后)|以后请|今后请|请记住|记住我|每次请|I (?:usually |always )?(?:prefer|like|use) |please remember |always (?:use|write) )/i]]
 const known=new Set(target.mem.map(m=>m.text.trim().toLowerCase()))
 let count=0
 for(const original of text.replace(/\x60\x60\x60[\s\S]*?(?:\x60\x60\x60|$)/g,'').split(/[\r\n。！？；!?;]|\.\s+/)){
  if(/密码|口令|助记词|私钥|密钥|银行卡|身份证|手机号|邮箱|地址|验证码|病史|诊断|token|secret|password|passphrase|credential|authorization|api.?key|sk-|AIza|@|https?:|[\\\/]|\d(?:[ -]*\d){5}|[A-Za-z0-9_-]{24}|[“”「」"{}<>]|例如|示例|假设|扮演|example|pretend/i.test(original))continue
  for(const clause of original.split(/[，,]/)){
   let t=clause.trim().replace(/^(请记住|please remember)\s*[:：]?\s*/i,'').trim()
   if(t.length<3||t.length>100||known.has(t.toLowerCase()))continue
   const rule=rules.find(([,re])=>re.test(t))
   if(!rule||/^(我喜欢|我叫|我习惯|我的名字是|call me)$/i.test(t))continue
   const kind=rule[0]
   const prior=kind!=='preference'&&target.mem.find(m=>m.auto&&m.kind===kind)
   const m={text:t,id:crypto.randomUUID(),time:new Date().toLocaleString(english?'en-US':'zh-CN'),auto:true,kind}
   if(prior){const i=target.mem.indexOf(prior);target.mem.splice(i,1)}
   target.mem.unshift(m);known.add(t.toLowerCase())
   if(++count>=5)return
  }
 }
}

function missingOutputs(task,files){
 if(!/生成|制作|创建|写出|导出|保存|做[一份个张套]|create|generate|export|save as|build|make /i.test(task))return []
 const tests=[['MD',/markdown|\.md\b/i],['JSON',/\bjson\b/i],['SVG',/svg/i],['TXT',/\.txt\b/i],['PPTX',/pptx?|powerpoint|幻灯片|演示文稿/i],['DOCX',/docx|word文档|\bword\b/i],['XLSX',/xlsx|excel/i],['PDF',/pdf/i],['PNG',/png/i],['HTML',/html/i],['CSV',/csv/i]]
 return tests.filter(([ext,re])=>re.test(task)&&!files.some(f=>f.size>0&&f.name.toLowerCase().endsWith('.'+ext.toLowerCase()))).map(([ext])=>ext)
}

function draftMissing(i){
 const r=state.runs[i]
 if(busy||writing||!r?.missing?.length)return
 if(draft.trim()&&draft!==current?.task&&!confirm(T('替换当前草稿？','Replace the current draft?')))return
 const need=r.missing.join(', ')
 draft=(T('只补充尚未交付的文件，格式为 ','Create only the missing files in these formats: ')+need+T('。不要覆盖已有文件。原始要求如下。\n',' . Keep existing files intact. Original request follows.\n')+r.task).slice(0,18000)
 artDraft=null;resetMaterials();current=null;phase=-1;go(0)
 $('draft')?.focus()
}
