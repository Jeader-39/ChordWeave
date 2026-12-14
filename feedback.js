let issuePictures=[],recipientAddress='',feedbackWorking=false
function openFeedback(){
 issuePictures=[]
 pop(T('问题反馈','Feedback'),'<div class="stack" style="gap:9px">'+
 '<label>'+T('反馈方式','Channel')+'<select id="sendVia" onchange="showDestination()"><option value="issues">'+T('GitHub Issues · 公开','GitHub Issues · Public')+'</option><option value="email">'+T('邮件 · 私密','Email · Private')+'</option></select></label><small id="destination"></small><input type="email" hidden id="draftTo" placeholder="name@example.com" aria-label="Email">'+
 '<label>'+T('标题','Title')+'<input id="issueTitle" maxlength="90" placeholder="'+T('遇到了什么问题？','What went wrong?')+'"></label><label>'+T('详细描述','Details')+'<textarea id="issueText" rows="3" style="min-height:78px;height:84px" maxlength="3000" placeholder="'+T('操作步骤、预期结果和实际情况。请勿填写密钥或隐私信息。','Steps, expected and actual result. Omit secrets and personal data.')+'"></textarea></label>'+
 '<input type="file" hidden id="issuePicker" accept="image/png,image/jpeg,image/webp" multiple onchange="addPictures(this.files)"><div class="bar">'+btn(T('添加图片','Add images'),"document.getElementById('issuePicker').click()",'line mini','plus')+'<small>'+T('支持粘贴，最多 3 张 · 请遮盖敏感信息','Paste up to 3 images · Redact private data')+'</small></div><div class="row" id="issueImages" style="gap:8px;flex-wrap:wrap"></div><small id="feedbackResult"></small><button class="primary" id="prepareIssue" onclick="prepareIssue()"></button></div>')
 $('modal').onpaste=e=>{if($('issuePicker')&&e.clipboardData.files.length){e.preventDefault();addPictures(e.clipboardData.files)}}
 showDestination()
}
function showDestination(){
 if(!$('destination'))return
 const issue=$('sendVia').value==='issues'
 $('draftTo').hidden=issue||!!recipientAddress
 $('destination').textContent=issue?T('公开至 Jeader-39/ChordWeave。文字将带入浏览器，图片合并复制到剪贴板。请在 GitHub 正文中按 Ctrl+V，再确认发布。','Public on Jeader-39/ChordWeave. Text opens in your browser. Images are copied together. Paste with Ctrl+V in the issue before submitting.'):recipientAddress?T('收件人 · ','To · ')+recipientAddress+T('。保存含图片的邮件草稿，用本机邮件客户端确认发送。',' · Save a draft with attachments and send in your email app.'):T('未预设邮箱，请填写已核实的收件地址。','Enter a verified recipient address.')
 $('prepareIssue').textContent=issue?T('打开 GitHub 草稿','Open GitHub draft'):T('保存并打开邮件草稿','Save and open email draft')
 $('prepareIssue').disabled=feedbackWorking
 $('feedbackResult').textContent=''
}
function redrawPictures(){
 $('issueImages').innerHTML=issuePictures.map((v,i)=>'<div style="display:flex;align-items:center"><img alt="" style="height:46px;max-width:78px;object-fit:contain;display:block" src="'+v+'">'+btn(T('移除','Remove'),'issuePictures.splice('+i+',1);redrawPictures()','mini link')+'</div>').join('')
}
async function readPicture(file){
 if(!['image/png','image/jpeg','image/webp'].includes(file.type)||file.size>12000000)throw Error(T('请选择 12 MB 以内的 PNG、JPEG 或 WebP','Use PNG, JPEG or WebP up to 12 MB'))
 const b=await createImageBitmap(file),canvas=document.createElement('canvas'),scale=Math.min(1,1800/Math.max(b.width,b.height))
 canvas.width=Math.max(1,Math.round(b.width*scale));canvas.height=Math.max(1,Math.round(b.height*scale))
 const c=canvas.getContext('2d');c.fillStyle='#fff';c.fillRect(0,0,canvas.width,canvas.height);c.drawImage(b,0,0,canvas.width,canvas.height);b.close()
 return canvas.toDataURL('image/jpeg',.88)
}
async function addPictures(list){
 if(feedbackWorking)return
 const dest=issuePictures
 feedbackWorking=true;showDestination()
 try{for(const f of [...list]){if(dest.length>=3)break;dest.push(await readPicture(f))}}
 catch(e){notify(e.message)}
 finally{feedbackWorking=false;if($('issuePicker')){$('issuePicker').value='';redrawPictures();showDestination()}}
}
async function collage(pics){
 if(pics.length<2)return pics[0]||''
 const imgs=await Promise.all(pics.map(async src=>{let x=new Image();x.src=src;await x.decode();return x}))
 const canvas=document.createElement('canvas'),scale=Math.min(1,2000/imgs.reduce((sum,x)=>sum+x.height+8,0))
 canvas.width=Math.ceil(Math.max(...imgs.map(i=>i.width))*scale)
 canvas.height=Math.ceil(imgs.reduce((sum,x)=>sum+x.height+8,0)*scale)
 let y=0;const ctx=canvas.getContext('2d');ctx.fillStyle='#fff';ctx.fillRect(0,0,canvas.width,canvas.height)
 for(const x of imgs){ctx.drawImage(x,0,y,x.width*scale,x.height*scale);y+=(x.height+8)*scale}
 return canvas.toDataURL('image/jpeg',.9)
}
async function prepareIssue(){
 if(feedbackWorking)return
 const channel=$('sendVia').value,title=$('issueTitle').value.trim(),body=$('issueText').value.trim(),issue=channel==='issues',images=[...issuePictures]
 const address=recipientAddress||$('draftTo').value.trim()
 if(!issue&&!address)return notify(T('请填写收件邮箱','Enter the recipient email'))
 if(!title||!body)return notify(T('请填写标题和描述','Add a title and description'))
 if(!confirm(issue?T('文字将通过网址交给 GitHub，可能留在浏览器历史中。提交后任何人可见。继续？','Send text to GitHub in the URL? This may appear in browser history. Submitted issues are public.'):T('保存本地邮件草稿并尝试打开？仍需自行确认发送。','Save and open a draft? You confirm sending in your email app.')))return
 feedbackWorking=true;showDestination()
 let message=''
 try{
  const ok=await api('prepareFeedback',{channel,title,body,recipient:address,images:issue?[]:images,image:issue?await collage(images):''})
  if(ok)message=issue?T('请在 GitHub 确认提交。有图片时先在正文按 Ctrl+V。','Paste any images into the body with Ctrl+V and submit on GitHub.'):T('草稿已保存，尚未发送。若客户端只读，请转发至 ','Draft saved, not sent. If read-only, forward it to ')+address
 }catch(e){message=e.message}finally{feedbackWorking=false;showDestination();if($('feedbackResult'))$('feedbackResult').textContent=message}
}
