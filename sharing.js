let attachments=[],shareAllDefault=true
function resetSharing(){
 shareAllDefault=true
 chosen=state.mem.map(m=>m.id);selected=skills.map(s=>s.name)
}
function resetMaterials(){attachments=[];resetSharing()}
function materialBundle(){
 const b={task:draft,memories:state.mem.filter(m=>chosen.includes(m.id)).map(m=>m.text),skills:skills.filter(s=>selected.includes(s.name)).map(s=>({name:s.name,body:s.body}))}
 if(attachments.length)b.attachments=attachments.filter(a=>a.on).map(({name,text})=>({name,text}))
 return b
}
function setSharing(all,group='all'){
 if(group==='all'||group==='memory')chosen=all?state.mem.map(m=>m.id):[]
 if(group==='all'||group==='skills')selected=all?skills.map(s=>s.name):[]
 if(group==='all')attachments.forEach(a=>a.on=all)
 shareAllDefault=group==='all'&&all
 materials()
}
function shareSize(){
 if(!$('shareSize'))return
 const size=JSON.stringify({...materialBundle(),creation:{...activeArt(),canvasVersion:3,mode:'smart'}},null,2).length
 $('shareSize').textContent=size.toLocaleString()+' / 56,000'+(size>56000?T(' · 请减少材料',' · Reduce selection'):'')
 $('shareSize').style.color=size>56000?'#ad3724':''
}
function materials(){
 if(busy)return
 const header=(name,key,action)=>'<div class="bar"><b>'+name+'</b><div class="row">'+btn(T('全选','All'),"setSharing(true,'"+key+"')",'mini link')+btn(T('清空','None'),"setSharing(false,'"+key+"')",'mini link')+action+'</div></div>'
 pop(T('共享材料','Shared context'),'<div id="materialsPanel"><small>'+T('新任务默认全选。所选文字会发送给所有成员，请先检查个人信息。','New tasks select all by default. Check personal information before sharing with every member.')+'</small><div class="bar"><div class="row">'+btn(T('一键全选','Select all'),'setSharing(true)','mini line')+btn(T('全部取消','Clear all'),'setSharing(false)','mini line')+'</div><small id="shareSize"></small></div><div class="materialList">'+
 header(T('记忆','Memory'),'memory',btn(T('管理记忆','Manage'),"closePop();go(1)",'mini link'))+(choices(state.mem,true)||T('<small>暂无记忆</small>','<small>No memories</small>'))+
 header(T('技能说明','Skills'),'skills',btn(T('管理技能','Manage'),"closePop();go(2)",'mini link'))+choices(skills,false)+
 '</div><div class="bar"><b>'+T('文件','Files')+'</b>'+btn(T('添加文件','Add files'),'pickContext()','line mini','plus')+'</div>'+
 (attachments.length?'<div class="fileRows">'+attachments.map((f,i)=>'<div class="bar"><label class="choice"><input type="checkbox" '+(f.on?'checked':'')+' onchange="attachments['+i+'].on=this.checked;shareSize()"><span>'+esc(f.name)+' · '+f.text.length+'</span></label><div class="row">'+btn(T('查看','View'),'showSkillText(attachments['+i+'])','link mini')+btn(T('移除','Remove'),'attachments.splice('+i+',1);materials()','mini danger')+'</div></div>').join('')+'</div>':'<small>'+T('拖入文本、代码、Word、Excel 或 PPT 文件，仅读取文字。','Drop text, code, Word, Excel or PowerPoint files. Text only.')+'</small>')+
 '<div class="bar"><small>'+T('不执行技能脚本','Skill scripts are not executed')+'</small>'+btn(T('完成','Done'),'closePop()','primary')+'</div></div>')
 shareSize()
}
function pickContext(){
 const input=document.createElement('input');input.type='file';input.multiple=true
 input.onchange=()=>receiveFiles([...input.files]);input.click()
}
function dropRequest(files){
 return new Promise((resolve,reject)=>{
  const id=++seq
  bridge.set(id,{resolve,reject})
  try{window.chrome.webview.postMessageWithAdditionalObjects({id,path:'dropContext',data:{}},files)}
  catch(e){bridge.delete(id);reject(e)}
 })
}
let receiving=false
async function receiveFiles(files){
 if(!files.length||receiving)return
 if(busy||writing)return notify(T('请等待当前操作完成再导入文件','Wait for the current action to finish'))
 if($('issuePicker'))return addPictures(files)
 if($('skillReader')||$('modal').open&&!$('materialsPanel'))return notify(T('请先关闭当前对话框','Close the dialog first'))
 receiving=true
 try{
  if(files.length>20)throw Error(T('一次最多导入 20 个文件','Up to 20 files at once'))
  const needsHost=f=>/^skill\.md$|\.(docx|xlsx|pptx)$/i.test(f.name)||!f.size&&!f.name.includes('.')
  const docs=[]
  for(const f of files.filter(x=>!needsHost(x))){
   if(f.size>500000||!/\.(md|txt|markdown|json|csv|html?|js|ts|py|xml|yml|yaml|css|c|cpp|h|java|log|rs|go|sql|tex|vue|jsx|tsx)$/i.test(f.name))
    throw Error(T('不支持的文件或超过 500 KB · ','Unsupported or over 500 KB · ')+f.name)
   const text=new TextDecoder('utf-8',{fatal:true}).decode(await f.arrayBuffer())
   if(!text.trim()||text.includes('\0'))throw Error(T('空文件或非文本 · ','Empty or binary file · ')+f.name)
   docs.push({name:f.name,text})
  }
  const native=files.filter(needsHost)
  const result=native.length?await dropRequest(native):{}
  if(busy||writing)return
  if(result.docs)docs.push(...result.docs)
  const fresh=docs.filter((d,i)=>![...attachments,...docs.slice(0,i)].some(a=>a.name===d.name&&a.text===d.text))
  if([...attachments,...fresh].reduce((n,d)=>n+d.text.length,0)>500000)throw Error(T('文件文字合计超过 50 万字符','Total file text exceeds 500,000 characters'))
  if(docs.length){
   attachments.push(...fresh.map(f=>({...f,on:true})))
   if(page!==0||!online)go(0)
   render()
  }
  if(result.scan){if($('modal').open)closePop();go(2);await scanLibrary(0,result.scan)}
  else materials()
 }catch(e){notify(e.message)}finally{receiving=false}
}
function isFileDrag(e){return Array.from(e.dataTransfer?.types||[]).includes('Files')}
let dragDepth=0
window.addEventListener('dragenter',e=>{if(isFileDrag(e)){e.preventDefault();dragDepth++;if(!busy){document.body.dataset.drop=T('松开导入文件','Drop to import');document.body.classList.add('dropping')}}},true)
window.addEventListener('dragover',e=>{if(isFileDrag(e)){e.preventDefault();e.dataTransfer.dropEffect=busy?'none':'copy'}},true)
function stopDrop(){dragDepth=0;document.body.classList.remove('dropping')}
window.addEventListener('dragleave',e=>{if(isFileDrag(e)&&--dragDepth<=0)stopDrop()},true)
window.addEventListener('drop',e=>{stopDrop();if(isFileDrag(e)){e.preventDefault();e.stopPropagation();receiveFiles([...e.dataTransfer.files])}},true)
