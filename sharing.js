let attachments=[],shareAllDefault=true
function resetSharing(){
 shareAllDefault=true
 chosen=state.mem.map(m=>m.id);selected=skills.map(s=>s.name)
}
function resetMaterials(){attachments=[];importMessage='';resetSharing()}
function materialBundle(){
 const b={task:draft,memories:state.mem.filter(m=>chosen.includes(m.id)).map(m=>m.text),skills:skills.filter(s=>selected.includes(s.name)).map(s=>({name:s.name,body:s.body}))}
 if(attachments.length)b.attachments=attachments.filter(a=>a.on).map(({name,text})=>({name,text}))
 return b
}
function setSharing(all,group='all'){
 if(group==='all'||group==='memory')chosen=all?state.mem.map(m=>m.id):[]
 if(group==='all'||group==='skills')selected=all?skills.map(s=>s.name):[]
 shareAllDefault=group==='all'&&all
 materials()
}
function shareSize(){
 if(!$('shareSize'))return
 const size=sharedSize()-attachments.filter(f=>f.on).reduce((n,f)=>n+(f.file?.size||f.text.length),0)
 $('shareSize').textContent=size.toLocaleString()+(size>56000?T(' · 大材料按需读取',' · On-demand reading'):T(' · 直接共享',' · Inline'))
}
function materials(){
 if(busy)return
 const header=(name,key,action)=>'<div class="bar"><b>'+name+'</b><div class="row">'+btn(T('全选','All'),"setSharing(true,'"+key+"')",'mini link')+btn(T('清空','None'),"setSharing(false,'"+key+"')",'mini link')+action+'</div></div>'
 pop(T('记忆与技能','Memory & skills'),'<div id="materialsPanel"><small>'+T('新任务默认全选。所选文字会发送给所有成员，请先检查个人信息。','New tasks select all by default. Check personal information before sharing with every member.')+'</small><div class="bar"><div class="row">'+btn(T('一键全选','Select all'),'setSharing(true)','mini line')+btn(T('全部取消','Clear all'),'setSharing(false)','mini line')+'</div><small id="shareSize"></small></div><div class="materialList">'+
 header(T('记忆','Memory'),'memory',btn(T('管理记忆','Manage'),"closePop();go(1)",'mini link'))+(choices(state.mem,true)||T('<small>暂无记忆</small>','<small>No memories</small>'))+
 header(T('技能说明','Skills'),'skills',btn(T('管理技能','Manage'),"closePop();go(2)",'mini link'))+choices(skills,false)+
 '</div>'+
 '<div class="bar"><small>'+T('不执行技能脚本','Skill scripts are not executed')+'</small>'+btn(T('完成','Done'),'closePop()','primary')+'</div></div>')
 shareSize()
}
let importMessage='',scanning84=false
const originals84=new WeakMap()
function pickContext(folder=false){
 const input=document.createElement('input');input.type='file';input.multiple=true
 if(folder)input.webkitdirectory=true
 input.onchange=()=>receiveFiles([...input.files]);input.click()
}
function dropRequest(files,path='dropContext'){
 return new Promise((resolve,reject)=>{
  const id=++seq
  bridge.set(id,{resolve,reject})
  try{window.chrome.webview.postMessageWithAdditionalObjects({id,path,data:{}},files)}
  catch(e){bridge.delete(id);reject(e)}
 })
}
function unsafe84(name){
 return name.split(/[\\/]/).some(s=>s==='..'||/^(?:\.|node_modules$|__pycache__$|id_rsa$|id_ed25519$|credentials$|secrets?(?:\.|$)|.*\.(?:key|pem|pfx|p12|dpapi|exe|cmd|bat|scr|lnk|msi|dll)$)/i.test(s))
}
async function fromDrop(dt){
 const items=[...dt.items],files=[...dt.files],entries=items.map(i=>i.webkitGetAsEntry?.())
 if(!entries.some(x=>x?.isDirectory))return receiveFiles(files)
 if(receiving||busy||writing)return
 const out=[];let skipped=0
 async function visit(entry,prefix){
  if(!entry)return
  const name=prefix+entry.name
  if(unsafe84(name)){skipped++;return}
  if(entry.isFile){
   const file=await new Promise((ok,bad)=>entry.file(ok,bad));out.push({file,path:name});return
  }
  const reader=entry.createReader()
  while(true){
   const group=await new Promise((ok,bad)=>reader.readEntries(ok,bad))
   if(!group.length)break
   for(const item of group)try{await visit(item,name+'/')}catch{skipped++}
  }
 }
 receiving=true
 try{for(const entry of entries)await visit(entry,'')}catch(e){notify(e.message)}finally{receiving=false}
 return receiveFiles(out,skipped)
}
function binary84(name,file){
 const ext=name.match(/\.([a-z0-9]{1,12})$/i)?.[1].toLowerCase()||'bin'
 return {name,source:file,copy:false,leaf:crypto.randomUUID()+'.'+ext,text:T('仅文件信息 · ','Metadata only · ')+(file.type||ext)+' · '+file.size+' B'}
}
async function decode84(name,file){
 if(!file.size)return {name,text:T('空文件','Empty file')}
 const head=await file.slice(0,24000).arrayBuffer(),b=new Uint8Array(head)
 const enc=b[0]===255&&b[1]===254?'utf-16le':b[0]===254&&b[1]===255?'utf-16be':'utf-8'
 if(/\.(png|jpe?g|webp|gif|bmp|tiff?|ico|heic|mp[34]|avi|mov|flac|ogg|m4a|wav|pdf|zip|rar|7z|docx?|xlsx?|pptx?|woff2?|ttf|bin|sqlite|db)$/i.test(name))return binary84(name,file)
 try{
  let text=new TextDecoder(enc,{fatal:true}).decode(head,{stream:true})
  if(/[\x00-\x08\x0e-\x1f]/.test(text))return binary84(name,file)
  if(file.size>1000000)return {name,text,file,enc}
  text=new TextDecoder(enc,{fatal:true}).decode(await file.arrayBuffer())
  if(text.includes('\0'))return binary84(name,file)
  return {name,text}
 }catch{return binary84(name,file)}
}
let receiving=false
async function receiveFiles(files,skipped=0){
 if(receiving||!files.length&&!skipped)return
 if(busy||writing)return notify(T('请等待当前操作完成再导入文件','Wait for the current action to finish'))
 if($('issuePicker'))return addPictures(files.filter(x=>!x.file))
 if($('skillReader')||$('modal').open&&!$('materialsPanel'))return notify(T('请先关闭当前对话框','Close the dialog first'))
 receiving=true
 const docs=[];let fallback=0
 try{
  if(files.length===1&&/^skill\.md$/i.test(files[0].name)&&!files[0].webkitRelativePath){
   const r=await dropRequest(files)
   if(r.scan){closePop();go(2);await scanLibrary(0,r.scan);return}
  }
  for(const input of files){
   const f=input.file||input,name=input.path||f.webkitRelativePath||f.name
   if((input.path||f.webkitRelativePath)&&unsafe84(name)){skipped++;continue}
   try{
    if(/\.(docx|xlsx|pptx)$/i.test(name)){
     const part=await dropRequest([f]);docs.push({name,text:part.docs[0].text})
    }else if(/\.(zip|tar|gz|tgz|txz|tbz2|tar\.xz|tar\.bz2|tar\.zst|7z|rar|pdf)$/i.test(name)){
     const part=await dropRequest([f],'preview84')
     if(part.text?.trim())docs.push({name,text:part.text})
     else if(part.docs?.length){
      skipped+=part.skipped||0
      for(const item of part.docs){
       const path=name+'/'+item.name
       if(item.text!=null)docs.push({name:path,text:item.text})
       else{
        const bytes=Uint8Array.from(atob(item.data),c=>c.charCodeAt(0))
        docs.push(await decode84(path,new File([bytes],item.name)))
       }
      }
     }else{skipped+=part.skipped||0;fallback++;docs.push(binary84(name,f))}
    }else docs.push(await decode84(name,f))
   }catch{fallback++;docs.push(binary84(name,f))}
  }
  if(busy||writing)return
  const fresh=docs.filter((d,i)=>![...attachments,...docs.slice(0,i)].some(a=>a.name===d.name&&a.text===d.text&&a.file===d.file&&a.source===d.source))
  attachments.push(...fresh.map(f=>({...f,on:true})))
  importMessage=T('新增 ','Added ')+fresh.length+(skipped?T(' · 已跳过隐藏、敏感、受限或无法读取的项目 ',' · Hidden, sensitive, limited or unreadable items skipped ')+skipped:'')+(fallback?T(' · 未提取正文 ',' · No extraction ')+fallback:'')
  if(page!==0||!online)go(0)
  if($('materialsPanel'))closePop()
  if(!skipped&&!fallback)importMessage=''
  refreshFiles85(true)
  if(fresh.length)$('fileShelf')?.scrollIntoView({block:'nearest'})
  if(!fresh.length)notify(importMessage)
 }catch(e){notify(e.message)}finally{receiving=false}
}
function originalNote84(){
 return attachments.some(a=>a.source)?'<small class="warn84">'+T('二进制文件仅共享名称和大小。勾选「本机副本」后，确认运行时复制到产出目录，客户端可读取并可能上传，普通文本 API 不接收原件。删除任务不会删除副本。','Binary files share metadata only. Local copies remain in the output folder and may be read or uploaded by clients. Text APIs receive no originals. Deleting history keeps copies.')+'</small>':''
}
function attachPlan84(bundle,id){
 const chosen=attachments.filter(x=>x.on),copies=[]
 for(const [i,f] of chosen.entries())if(f.source&&f.copy){
  bundle.attachments[i].text=T('本机文件副本 · ','Local copy · ')+'.cw-input-'+id+'/'+f.leaf+' · '+f.source.size+' B'
  copies.push(f)
 }
 return copies
}
async function stage84(ctx,files){
 for(const item of files){
  const f=item.source
  for(let offset=0;offset<f.size;offset+=393216){
   if(ctx.stop)throw Error(T('已停止','Stopped'))
   const data=await new Promise((ok,bad)=>{const r=new FileReader();r.onload=()=>ok(r.result.split(',')[1]);r.onerror=()=>bad(r.error);r.readAsDataURL(f.slice(offset,offset+393216))})
   await api('original84',{task:ctx.r.id,name:item.leaf,offset,data})
  }
 }
}

function isFileDrag(e){return Array.from(e.dataTransfer?.types||[]).includes('Files')}
let dragDepth=0
window.addEventListener('dragenter',e=>{if(isFileDrag(e)){e.preventDefault();dragDepth++;if(!busy){document.body.dataset.drop=T('松开导入文件','Drop to import');document.body.classList.add('dropping')}}},true)
window.addEventListener('dragover',e=>{if(isFileDrag(e)){e.preventDefault();e.dataTransfer.dropEffect=busy?'none':'copy'}},true)
function stopDrop(){dragDepth=0;document.body.classList.remove('dropping')}
window.addEventListener('dragleave',e=>{if(isFileDrag(e)&&--dragDepth<=0)stopDrop()},true)
window.addEventListener('drop',e=>{stopDrop();if(isFileDrag(e)){e.preventDefault();e.stopPropagation();fromDrop(e.dataTransfer)}},true)
