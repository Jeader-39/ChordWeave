
let inspection=null,reviewSerial=0
function reviewButton(f,i,j,k){
 if(!f.image&&!/\.(docx|xlsx|pptx)$/i.test(f.name))return ''
 const checked=state.runs[i].checks?.[k+'-'+j]
 return btn(checked?.approved?T('已通过 ✓','Approved ✓'):T('视觉复核','Visual review'),'inspectFile('+i+','+j+','+k+')','mini link')
}
function visionCandidates(){
 return eligibleModels(true).filter(c=>!client(c.p)).sort((a,b)=>Number(/image|vision|图像/i.test(b.info.inputs))-Number(/image|vision|图像/i.test(a.info.inputs)))
}
async function inspectFile(i,j,k=0,page=0,prior=null){
 if(busy||writing)return notify(T('请等任务结束','Wait for completion'))
 const r=state.runs[i],f=(k?r.earlierFiles[k-1]:r).files[j],key=k+'-'+j,id=++reviewSerial
 const check=prior||structuredClone(r.checks?.[key]||{pages:{}})
 const q={task:r.id,name:f.name,previous:k?k-1:undefined,page}
 try{
  const data=f.image?{image:await api('image',q),total:1,text:''}:await api('previewPage',q)
  if(id!==reviewSerial)return
  const models=visionCandidates(),note=check.pages[page]||{}
  inspection={i,j,k,key,r,f,check,page,data,models}
  const txt=f.image?T('原图','Image'):f.name.toLowerCase().endsWith('.pptx')?T('幻灯片近似预览 · 主要支持内置文字与图形','Approximate slide preview · built-in text and shapes'):T('内容预览 · 分页与样式以原文件为准','Content preview · original pagination and styles may differ')
  pop(f.name,'<div class="reviewDesk"><section><div class="bar"><small>'+txt+'</small><div class="row">'+(page?btn('‹','flipReview(-1)','mini line'):'')+'<small>'+(page+1)+' / '+data.total+'</small>'+(page+1<data.total?btn('›','flipReview(1)','mini line'):'')+'</div></div><div class="proof"><img id="proofImage" alt="'+esc(f.name)+'" src="'+esc(data.image)+'" onclick="this.classList.toggle(\'magnify\')"></div><small>'+T('点图放大。换页自动保留批注。','Click to zoom. Page notes are kept on navigation.')+'</small></section>'+
  '<section class="stack">'+tweakControls(inspection)+'<label>'+T('本页批注','Page notes')+'<textarea rows="4" maxlength="1800" id="proofNote" placeholder="'+T('希望保留或调整什么？','What should change or stay?')+'">'+esc(note.text)+'</textarea></label>'+
  '<div class="bar">'+btn(T('存批注','Save notes'),'persistReview(false)','mini line')+btn(T('文件通过','Approve file'),'persistReview(true)','mini line')+'</div>'+
  '<details '+(note.advice?'open':'')+'><summary>'+T('请 AI 看这一页','Ask AI about this page')+'</summary><div class="stack">'+(models.length?'<select id="proofModel">'+models.map((c,x)=>'<option value="'+x+'">'+esc(c.p+' / '+c.model)+'</option>').join('')+'</select><small>'+T('请选择支持图片的 API 型号。只发送当前预览图和检查指令，可能计费。','Choose an image-capable API. Only the current preview and review instructions are sent. Charges may apply.')+'</small>'+btn(T('确认后发送','Review with confirmation'),'aiProof()','mini line'):'<small>'+T('需先验证支持图片的 API 模型。','Verify a vision API model first.')+'</small>')+'<div id="proofAdvice"></div></div></details>'+
  btn(T('按批注起草修改任务','Draft revision from notes'),'draftRevision()','primary')+btn(T('返回任务','Back to task'),'leaveProof()','mini link')+'</section></div>')
  showAdvice();elementForm()
 }catch(e){notify(e.message)}
}
function showAdvice(){
 const p=inspection.check.pages[inspection.page]
 $('proofAdvice').innerHTML=p?.advice?'<small>'+esc(p.model)+' · '+esc(p.tokens??'?')+' tokens</small><pre>'+esc(p.advice)+'</pre>'+btn(T('加入批注','Add to notes'),'useAdvice()','mini link'):''
}
function useAdvice(){const box=$('proofNote');box.value=[box.value,inspection.check.pages[inspection.page].advice].filter(Boolean).join('\n').slice(0,1800)}
async function persistReview(pass,quiet=false){
 const v=inspection
 if(!v||!$('proofNote')||busy||writing||state.runs[v.i]?.id!==v.r.id)return false
 const prev=v.check.pages[v.page]||{},value=$('proofNote').value.trim()
 v.check.pages[v.page]={...prev,text:value}
 if(pass!=null)v.check.approved=pass
 else if(value!==(prev.text||''))v.check.approved=false
 const checks={...v.r.checks,[v.key]:v.check}
 const updated={...v.r,checks}
 if(!await artSave({runs:state.runs.map(r=>r.id===v.r.id?updated:r)}))return false
 if(current?.id===updated.id)current=updated
 v.r=updated;v.check=structuredClone(v.check)
 render()
 if(!quiet)notify(pass?T('文件已通过','File approved'):T('批注已保存','Notes saved'))
 return true
}
async function flipReview(by){const v=inspection;if(v.saving||v.asking)return
 if(v.data.objects?.some(o=>o.changed)&&!confirm(T('换页会丢弃未另存的元素修改，继续吗？','Discard unsaved element edits and turn the page?')))return
 if(await persistReview(null,true))inspectFile(v.i,v.j,v.k,v.page+by,v.check)}
async function leaveProof(){if(await persistReview(null,true))openRun(inspection.i)}
async function aiProof(){
 const v=inspection,c=v.models[+$('proofModel').value]
 if(!c||v.asking||!keys[c.p])return
 if(!confirm(T('把当前页的预览图发送给以下 API 模型进行一次视觉复核？可能计费。','Send this page preview for one potentially billable review?')+'\n'+c.p+' / '+c.model))return
 const img=$('proofImage')
 v.asking=true;$('proofAdvice').textContent=T('正在复核…','Reviewing…')
 try{
  await img.decode()
  const canvas=document.createElement('canvas'),s=Math.min(1,1520/Math.max(img.naturalWidth,img.naturalHeight))
  canvas.width=Math.max(1,Math.round(img.naturalWidth*s));canvas.height=Math.max(1,Math.round(img.naturalHeight*s));canvas.getContext('2d').drawImage(img,0,0,canvas.width,canvas.height)
  const reviewImage=canvas.toDataURL('image/png')
  const answer=await api('ask',{provider:c.p,model:c.model,approved:true,probe:true,workspace:c.p==='Qwen'?state.workspace||'':'',key:keys[c.p],reviewImage})
  if(v!==inspection||!$('proofAdvice'))return
  v.check.pages[v.page]={...v.check.pages[v.page],advice:answer.content,model:c.p+' / '+(answer.model||c.model),tokens:answer.usage?.total_tokens}
  showAdvice();await persistReview(null,true)
 }catch(e){if(v===inspection&&$('proofAdvice'))$('proofAdvice').textContent=e.message}finally{v.asking=false}
}
async function draftRevision(){
 const v=inspection
 if(!await persistReview(false,true))return
 const lines=Object.entries(v.check.pages).filter(([,p])=>p.text).map(([i,p])=>T('第 ','Page ')+(+i+1)+T(' 页  ','  ')+p.text)
 if(!lines.length)return notify(T('请先写下修改要求','Add revision notes first'))
 if(draft.trim()&&draft!==v.r.task&&!confirm(T('替换协作台草稿？','Replace workspace draft?')))return
 const proposal=[T('根据以下批注生成新版本，保留旧文件，禁止覆盖。','Create a new version without overwriting existing files.'),v.f.name, ...lines,T('原任务','Original task'),v.r.task].join('\n\n')
 if(proposal.length>18000)return notify(T('请缩短批注或原任务','Shorten notes or task'))
 closePop();go(0);current=null;resetMaterials();phase=-1;draft=proposal
 artDraft=v.r.creation?{...v.r.creation}:null;render()
 notify(T('已生成草稿，核对后再运行。','Draft ready. Review before running.'))
}

function canvasRole(r,i){
 if(!r.creation?.canvasVersion)return ''
 if(r.creation.canvasVersion>=2){
  const en=r.locale==='en'
  if(i===0)return en?'\nAssign concrete filenames and formats per worker. Use Office tools when helpful.':'\n明确每名执行者的交付格式与独立文件名，按需分配 Office 工具。'
  if(i===r.members.length-1)return en?'\nCheck actual deliverables and flag missing formats.':'\n核对实际交付文件，指出缺少的格式。'
  return (en?'\nFor web pages and source files use native tools or file_create with complete contents. Use available native or shared tools to produce the requested files and check them. Report exact relative filenames. Use editable elements for slides. ':'\n网页与源码可用原生工具或 file_create 写入完整内容。使用可用的客户端或共享工具实际创建并检查文件，返回相对文件名。演示文稿优先制作可编辑元素。')+(r.creation.auto?(en?'Choose an original visual direction for the brief. Design parameters are optional.':'按内容自主决定视觉风格，设计参数仅作参考。'):(en?'Follow the chosen style.':'遵循用户指定风格。'))
 }
 const en=r.locale==='en'
 if(!i)return en?'\nUse service office for posters and presentations. Give art direction based on the brief, not the app branding.':'\n海报和演示文稿使用 office 服务。根据创作目的设计，勿套用应用品牌。'
 if(i===r.members.length-1)return en?'\nReview coverage. Do not claim to see rendered files without image input.':'\n检查交付完整性，未收到图片时不要声称已看过成品。'
 return (en?'\nWhen creating posters use poster_create. For PowerPoint prefer ppt_create with original elements on each slide. Use your own typography, grid, colors, whitespace and shapes. Include ALL text as elements and use 0–100 percent positions.':'\n制作海报用 poster_create，制作 PPT 优先为 ppt_create 每页提供独立 elements 数组。自主设计网格、字体层次、色彩、留白和图形，所有可见文字均作为元素，坐标按 0 到 100 的百分比。')+(r.creation.auto?(en?' Treat design parameters as optional inspiration; do not limit yourself to layouts or defaults.':' 设计参数仅供参考，可自主决定布局与配色，不受示例和基础版式限制。'):(en?' Respect the selected colors, typeface, brief and layout.':' 请尊重用户选择的字体、配色、版式和设计要求。'))
}

function tweakControls(v){
 if(!v.data.objects?.length||v.k||!v.r.outputDir||v.r.outputDir!==outputDir&&!v.r.outputDir.startsWith(outputDir.replace(/[\\/]$/,'')+'\\')||/[\\/]/.test(v.f.name))return ''
 return '<details class="tweak"><summary>'+T('直接调整这一页','Edit this slide')+'</summary><small>'+T('位置和尺寸均为百分比。每个文本框使用统一格式。','Position and size are percentages. One style per text box.')+'</small><select id="elementChoice" onchange="elementForm()">'+v.data.objects.map((o,i)=>'<option value="'+i+'">'+(i+1)+' · '+esc(o.text?.slice(0,24)||o.kind)+'</option>').join('')+'</select><div id="elementFields"></div>'+btn(T('另存 PPT 副本','Save PPT copy'),'saveSlideCopy()','line mini')+'</details>'
}
function elementForm(){
 if(!$('elementChoice'))return
 const o=inspection.data.objects[+$('elementChoice').value]
 const labels=T(['左边距','上边距','宽度','高度','字号'],['Left','Top','Width','Height','Points'])
 $('elementFields').innerHTML=(o.kind==='text'?'<textarea rows="2" maxlength="3000" id="changeText" oninput="editField(\'text\',this.value)">'+esc(o.text)+'</textarea>':'')+'<div class="elementGrid">'+['x','y','width','height','size'].slice(0,o.kind==='text'?5:4).map((k,i)=>'<label>'+labels[i]+'<input type="number" step="0.01" value="'+Number(o[k].toFixed(2))+'" oninput="editField(\''+k+'\',this.valueAsNumber)"></label>').join('')+'<label>'+T('颜色','Color')+'<input type="color" value="'+o.color+'" oninput="editField(\'color\',this.value)"></label></div>'
}
function editField(k,value){
 const v=inspection,o=v.data.objects[+$('elementChoice').value]
 o[k]=value;o.changed=true
}
async function saveSlideCopy(){
 const v=inspection
 if(busy||writing||v.saving)return
 const changes=v.data.objects.filter(o=>o.changed)
 if(!changes.length)return notify(T('先调整一个元素','Change an element first'))
 if(changes.some(o=>![o.x,o.y,o.width,o.height,o.size].every(Number.isFinite)||o.kind==='text'&&(!o.text.trim()||o.size<6||o.size>120)))return notify(T('请核对文字和数值，字号为 6–120','Check text and numbers. Type size must be 6–120'))
 v.saving=true
 try{
  if(!await persistReview(null,true))return
  const file=await api('adjustSlide',{task:v.r.id,expected:outputDir,name:v.f.name,page:v.page,digest:v.data.digest,changes})
  const updated={...v.r,files:[...v.r.files,file]}
  if(!await artSave({runs:state.runs.map(r=>r.id===updated.id?updated:r)}))return notify(T('副本已写入产出文件夹，记录未更新','Copy saved in output folder. History update failed.'))
  if(current?.id===updated.id)current=updated
  render()
  await inspectFile(v.i,updated.files.length-1,0,v.page)
  notify(T('已另存副本，原稿保留','Saved a copy. Original retained.'))
 }catch(e){notify(e.message)}finally{v.saving=false}
}

// Read-only local viewer. Keep output text out of model prompts.
function viewButton86(f,i,j,k=0){
 if(!/\.(docx|pptx|xlsx|md|markdown)$/i.test(f.name))return ''
 return btn(T('查看','View'),'view86('+i+','+j+','+k+')','mini line')
}
function inlineFiles86(r,i){
 if(!r.files?.length)return ''
 return '<div class="files86">'+r.files.map((f,j)=>'<div class="bar"><span>'+esc(f.name)+'</span>'+viewButton86(f,i,j)+'</div>').join('')+'</div>'
}
let open86=0
async function view86(i,j,k=0,page=0){
 const r=state.runs[i],f=(k?r.earlierFiles[k-1]:r).files[j],ticket=++open86
 try{
  const data=await api('previewPage',{task:r.id,name:f.name,previous:k?k-1:undefined,page})
  if(ticket!==open86||r.id!==state.runs[i]?.id)return
  const target='view86('+i+','+j+','+k+','
  const note=data.image?(/\.xlsx$/i.test(f.name)?T('首张工作表 · 简化预览','First worksheet · simplified preview'):T('简化预览 · 点击放大','Simplified preview · click to zoom')):T('Markdown · 本地只读','Markdown · local read-only')
  pop(f.name,'<div id="viewer86"><div class="bar"><small>'+note+'</small><div class="row">'+(page?btn('‹',target+(page-1)+')','line mini'):'')+'<small>'+(page+1)+' / '+data.total+'</small>'+(page+1<data.total?btn('›',target+(page+1)+')','line mini'):'')+'</div></div><section>'+(data.image?'<img alt="'+esc(f.name)+'" src="'+esc(data.image)+'" onclick="this.classList.toggle(\'large86\')">':md(data.text))+'</section><div class="bar">'+btn(T('打开产出文件夹','Open output folder'),'openFiles('+i+','+k+')','link mini')+btn(T('返回任务','Back to task'),'openRun('+i+')','line mini')+'</div></div>')
 }catch(e){notify(T('无法预览 · ','Preview unavailable · ')+e.message)}
}
function limits86(p,id){
 const r=record(p,id)
 return {outputLimit:r.info?.output||r.custom?.output,contextLimit:r.info?.context||r.custom?.context}
}
