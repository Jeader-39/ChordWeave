let concurrency=3,stats={},live={},changing=false
function liveOnly(){return heads84(state.runs.filter(r=>!r.archived))}
function totalTokens(r){return [...r.steps,...(r.failures||[])].reduce((n,s)=>n+Number(s.usage?.total_tokens||0),0)}
function totals(r){
 const n=totalTokens(r)
 return n?T('已记录 ','Recorded ')+n.toLocaleString('en-US')+' tokens':''
}
function recent(list){
 return list.map(r=>{
  const i=state.runs.indexOf(r)
  return '<div class="entry track"><button class="trackTitle" onclick="enterThread('+i+')"><strong>'+esc(taskName(r).slice(0,100))+'</strong><small>'+esc([r.time,statusText(r.status),totals(r)].filter(Boolean).join(' · '))+'</small></button>'+actionsFor(i)+'</div>'
 }).join('')||'<p class="empty">'+(page===5?T('还没有归档的任务。','No archived tasks yet.'):T('完成的任务会出现在这里。','Completed tasks appear here.'))+'</p>'
}
function actionsFor(i){
 if(busy||i<0||!state.runs[i])return ''
 return '<div class="row">'+btn(state.runs[i].archived?T('恢复','Restore'):T('归档','Archive'),'changeTask('+i+',false)','mini line')+btn(T('删除','Delete'),'changeTask('+i+',true)','mini danger')+'</div>'
}
function openRun(i){
 const r=state.runs[i];if(!r)return
 pop(T('任务详情','Task details'),'<h3>'+esc(taskName(r).slice(0,160))+'</h3>'+result(r))
}
async function changeTask(i,remove){
 let r=state.runs[i]
 if(!r||changing||writing||running84(r))return
 if(remove&&!confirm(T('永久删除任务的全部对话轮次和共享快照？生成文件会保留。此操作无法撤销。','Permanently delete all turns and shared snapshots? Generated files will be kept. This cannot be undone.')+'\n'+taskName(r).slice(0,100)))return
 changing=writing=true
 try{
  const group=roundsOf(r)
  const next={...state,runs:remove?state.runs.filter(x=>!sameThread(x,r)):state.runs.map(x=>sameThread(x,r)?{...x,pin:0,archived:!r.archived}:x)}
  const v=await api('save',next);state={...next,rev:v.rev}
  if(remove)for(const x of group)if(x.documents)await api("forgetPages",{task:x.id}).catch(e=>notify(e.message))
  for(const [id,v] of tracks)if(sameThread(v.current,r)){tracks.delete(id);songNames.delete(id)}
  if(sameThread(current,r)){songNames.delete(melodyId);current=null;phase=-1;draft="";resetMaterials();artDraft=null}
  for(const s of sessions)if(sameThread(s.current,r)){s.current=null;s.phase=-1;if(s.draft===r.task)s.draft=''}
  closePop();render()
  notify(remove?T('已删除任务记录','Task deleted'):r.archived?T('任务已恢复','Task restored'):T('已移至设置中的已归档任务','Moved to Archived tasks in Settings'))
 }finally{changing=writing=false}
}
function archives(){
 return '<div class="finder"><input type="search" aria-label="'+T('搜索归档','Search archive')+'" placeholder="'+T('搜索归档…','Search archive…')+'" oninput="filterRows(this.value)"><small id="hits"></small></div>'+recent(heads84(state.runs.filter(r=>r.archived)))
}
function md(text){
 const inline=x=>esc(x).replace(/&#96;/g,String.fromCharCode(96)).replace(/\x60([^\x60]+)\x60/g,'<code>$1</code>').replace(/\*\*([^*]+)\*\*/g,'<strong>$1</strong>')
 let h='',pre=false,list='',code=[]
 const end=()=>{if(list)h+='</'+list+'>';list=''}
 const flush=()=>{h+='<pre><code>'+esc(code.join('\n'))+'</code></pre>';code=[]}
 for(let l of String(text).split(/\r?\n/)){
  if(/^\s*\x60{3}/.test(l)){end();if(pre)flush();pre=!pre;continue}
  if(pre){code.push(l);continue}
  let m=l.match(/^\s*([-*+]|\d+\.)\s+(.+)/)
  if(m){let k=/\d/.test(m[1])?'ol':'ul';if(k!==list){end();list=k;h+='<'+k+'>'}h+='<li>'+inline(m[2])+'</li>';continue}
  end();m=l.match(/^(#{1,6})\s+(.+)/)
  if(m){let k=Math.min(5,m[1].length+2);h+='<h'+k+'>'+inline(m[2])+'</h'+k+'>'}
  else if(/^> /.test(l))h+='<blockquote>'+inline(l.slice(2))+'</blockquote>'
  else if(l)h+='<div>'+inline(l)+'</div>'
  else h+='<div class="break"></div>'
 }
 end();if(pre)flush()
 return '<div class="markdown">'+h+'</div>'
}
function traces(events=[]){
 return events.map(e=>e.kind==='summary'?'<details><summary>'+T('推理摘要','Reasoning summary')+'</summary>'+md(e.text)+'</details>':'<div class="tool">'+esc((e.kind==='phase'?T('阶段 · ','Stage · '):T('工具 · ','Tool · '))+e.text)+'</div>').join('')
}
function retryable(r){
 return r.format===4&&!r.archived&&r.steps.length===r.members.length-1&&r.steps.every((s,i)=>s.index===i)&&r.status!=='进行中'&&r.status!=='Running'
}
function taskTools(r){
 const i=state.runs.findIndex(x=>x.id===r.id)
 return retryButtons(r)+'<div class="bar">'+actionsFor(i)+(!busy&&retryable(r)?'<div class="row">'+btn(T('仅重试复核','Retry review only'),'retryReview('+i+')','primary mini')+btn(T('更换复核模型','Change reviewer'),'chooseReviewer('+i+')','link mini')+'</div>':'')+'<small>'+esc(totals(r))+'</small></div>'+fileList(r,i)
}
function chooseReviewer(i){
 const m=state.runs[i].members.at(-1)
 pop(T('更换复核模型','Change reviewer'),'<div class="stack"><label>'+T('平台','Provider')+'<select id="reviewP" onchange="reviewDefault()">'+providers.map(p=>'<option value="'+p+'" '+(p===m.p?'selected':'')+'>'+esc(providerNames[p])+'</option>').join('')+'</select></label><label>'+T('复核模型 ID','Review model ID')+'<input id="reviewM" value="'+esc(m.model)+'"></label><small>'+T('保留原始材料和前序结果，仅重新执行复核。','Keep the original input and earlier results. Run the review only.')+'</small>'+btn(T('仅重试复核','Retry review only'),'retryReview('+i+',true)','primary')+'</div>')
}
function reviewDefault(){$('reviewM').value=state.models[$('reviewP').value]||''}
async function retryReview(i,change=false){
 if(!outputDir)return needFolder()
 if(busy||writing)return
 const original=state.runs[i]
 if(!original||jobsHas(original.id)||!retryable(original))return
 const r=structuredClone(original),m=r.members.at(-1)
 if(change){
  const id=$('reviewM').value.trim(),p=$('reviewP').value
  if(!id||!providers.includes(p)||/^sk-|^AIza/.test(id)||Object.values(keys).includes(id)||Object.values(form?.keys||{}).includes(id))return notify(T('请检查模型 ID','Check the model ID'))
  m.effort=changedEffort(m,p,id);m.p=p;m.model=id;r.team[r.team.length-1]=p
 }
 if(!client(m.p)&&!keys[m.p])return notify(T('请先保存复核平台密钥','Save the reviewer key first'))
 if(!confirm(T('仅将原始材料和已完成的结果再次发给复核成员，可能计费。','Resend the original input and completed steps to the reviewer only? Charges may apply.')+'\n'+m.p+' / '+m.model+T('\n文件将写入 ','\nOutput folder ')+outputDir+(m.p==='Antigravity'?googleWarning():'')))return
 if(r.task!==draft&&draft.trim()&&draft!==current?.task&&!confirm(T('替换协作台草稿？','Replace the workspace draft?')))return
 await verify(r,true)
 r.status=T('进行中','Running');delete r.error
 pending=r;closePop();go(0);draft=r.task
 await run(true)
}
function fileList(r,i){
 if(!r.filesEnabled||i<0)return ''
 return (r.missing?.length?'<div class="bar"><b>'+esc(T('未检测到 ','Not detected ')+r.missing.join(' / '))+'</b>'+btn(T('生成补交草稿','Draft follow-up'),'draftMissing('+i+')','mini line')+'</div>':'')+[r,...(r.earlierFiles||[])].map((group,k)=>'<div><div class="bar"><b>'+(!k?T('任务文件','Task files'):T('此前的文件','Earlier files'))+'</b>'+btn(T('打开文件夹','Open folder'),'openFiles('+i+','+k+')','mini line')+'</div><small class="outputPath">'+esc(group.outputDir||T('旧版任务目录','Legacy task folder'))+'</small>'+(group.files||[]).map((f,j)=>'<div class="bar"><small>'+esc(f.name)+' · '+Math.ceil(f.size/1024)+' KB</small>'+'<div class="row">'+viewButton86(f,i,j,k)+reviewButton(f,i,j,k)+'</div>'+'</div>').join('')+(group.overflow?T('<small>列表可能不完整，请打开文件夹查看。</small>','<small>Open the folder for the full list.</small>'):'')+'</div>').join('')
}
function openFiles(i,k=0){return api('showFolder',{task:state.runs[i].id,previous:k?k-1:undefined}).catch(e=>notify(e.message))}
async function showImage(i,j,k=0){
 const r=state.runs[i],name=(k?r.earlierFiles[k-1]:r).files[j].name
 const data=await api('image',{task:r.id,name,previous:k?k-1:undefined})
 pop(name,'<img style="width:100%;height:auto" src="'+esc(data)+'">'+btn(T('返回任务','Back to task'),'openRun('+i+')','line'))
}
function installHelp(){
 const c=provider==='WorkBuddy'?'WorkBuddy Code CLI (@tencent-ai/codebuddy-code)':provider==='Codex'?'OpenAI Codex CLI (codex.exe)':'Google Antigravity CLI (agy.exe)'
 const prompt=T('请在我的 Windows 电脑上检查并协助安装 ','Please check and help install ')+c+T('。先检查 PATH 和现有版本，使用官方来源，安装前说明改动并等我确认。由我登录，勿读取密钥。最后用版本和模型列表验证，不发对话。',' on Windows. Check PATH and versions first. Use official sources and confirm changes with me before installing. I will sign in. Do not read keys. Verify the version and catalog without sending a prompt.')
 pop(T('复制给 AI 助手','Ask your AI assistant'),'<textarea readonly rows="6" id="setupText">'+esc(prompt)+'</textarea>'+btn(T('复制安装提示词','Copy prompt'),'copySetup()','primary'))
}
async function copySetup(){await api('copyHelp',{text:$('setupText').value});notify(T('已复制','Copied'))}
function usagePanel(){
 const sums={}
 for(const r of state.runs)for(const s of [...r.steps,...(r.failures||[])]){
  let p=s.provider||r.team[s.index];if(p&&s.usage?.total_tokens)sums[p]=(sums[p]||0)+Number(s.usage.total_tokens)
 }
 return '<p class="quiet">'+T('统计保留任务中有回传的用量，含归档，不含验证调用。查询会连接对应平台。','Includes reported usage in retained and archived tasks. Tests excluded. Refresh contacts the provider.')+'</p>'+[...new Set(['Codex','Antigravity','DeepSeek',...Object.keys(sums)])].filter(p=>providers.includes(p)).map(p=>'<section class="bottom"><div class="bar"><b>'+esc(providerNames[p])+'</b><small>'+Number(sums[p]||0).toLocaleString('en-US')+' tokens</small>'+(['Codex','Antigravity','DeepSeek'].includes(p)?'<div class="row">'+btn(T('查询额度','Refresh quota'),'quota('+providers.indexOf(p)+')','line mini')+btn(T('官网','Website'),'website('+providers.indexOf(p)+')','mini link')+'</div>':'')+'</div><div class="quota" id="q'+p+'">'+esc(stats[p])+'</div></section>').join('')
}
function website(i){return api('website',{provider:providers[i]})}
async function quota(i){
 const p=providers[i];if(!p||!$('q'+p))return
 $('q'+p).textContent=T('查询中…','Checking…')
 try{stats[p]=await api('quota',{provider:p,key:p==='DeepSeek'?keys[p]:''})||T('暂无数据，请查看官网','No data. Check the website.')}catch(e){stats[p]=e.message}
 if($('q'+p))$('q'+p).textContent=stats[p]
}
function roleProfile(m){
 let id=memberModel(m)
 return ranks.used[m.p]?.includes(id)?record(m.p,id)?.custom?.strength||'':''
}
let outputDir='',selectingFolder=false
function outputSettings(){
 return '<section class="paper folderSetting"><div class="bar"><h2>'+T('默认产出位置','Default output folder')+'</h2>'+btn(outputDir?T('更改文件夹','Change folder'):T('选择文件夹','Choose folder'),'pickOutput()','line mini')+'</div><div class="outputPath">'+esc(outputDir||T('尚未选择','Not selected'))+'</div><small>'+T('只需选择一次。后续任务按日期和任务分目录保存，重启后仍有效。请选用专用文件夹，CLI 可读取和修改其中的文件。','Outputs are grouped by date and task, including after restart. Use a dedicated folder. CLI tools can read and modify its contents.')+'</small></section>'
}
async function pickOutput(){
 if(selectingFolder)return
 selectingFolder=true
 try{
  const path=await api('pickOutput')
  if(!path)return
  outputDir=path;render();notify(busy?T('已保存，将从下个任务开始使用','Saved for the next task'):T('已保存默认产出位置','Default output folder saved'))
 }catch(e){notify(e.message)}finally{selectingFolder=false}
}
function needFolder(reason){
 pending=null
 pop(T('选择产出位置','Choose output folder'),'<p>'+esc(reason||T('请先选择产出位置后才可运行。','Choose an output folder before running.'))+'</p><p class="quiet">'+T('在设置的常规页面选择一次，所有任务都会使用这个文件夹。','Select a folder once in Settings → General for all future tasks.')+'</p><div class="bar">'+btn(T('前往设置','Open settings'),'closePop();go(5)','primary')+'</div>')
}
function runControls(){
 return '<div class="outputNote"><b>'+T('产出位置','Output folder')+'</b><div class="outputPath">'+esc(outputDir)+'</div><small>'+T('按日期和任务分目录保存。外部 MCP 仍使用连接时的工作目录。CLI 事件流与工具调用已启用，工具可访问该目录。','Grouped by date and task. External MCP services keep their connected working directory. CLI events and tools are enabled. Tools can access this folder.')+'</small></div><div class="choices5"><label>'+T('执行并发数 ','Concurrent workers ')+'<select id="threads">'+[1,2,3,4,5,6].map(n=>'<option '+(n===concurrency?'selected':'')+'>'+n+'</option>').join('')+'</select></label><small>'+T('同时工作的执行成员数，主控和复核不计入。','Workers running at once, excluding lead and reviewer.')+'</small></div>'
}

