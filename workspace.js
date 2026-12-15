function filterRows(term){
 const rows=[...document.querySelectorAll('#main .library article,#main .entry,#main .stack article')]
 let count=0
 for(let r of rows){
  r.hidden=!(r.textContent+(r.hasAttribute("data-skill")?skills[+r.dataset.skill].body:"")).toLowerCase().includes(term.trim().toLowerCase())
  if(!r.hidden)count++
 }
 $('hits').textContent=count+' / '+rows.length
}
function render(){
 const restoreOffsets=saveListOffsets()
 $('nav').innerHTML=logo+btn(T('新建旋律','New melody'),'newTask()','new','plus')+
 navNames.slice(0,3).map((n,i)=>i===0?'<button id="deskToggle" class="'+(!page?'on':'')+'" aria-expanded="'+expanded+'" aria-controls="songsBox" onclick="deskMenu()">'+ico('audio-lines')+n+'<span aria-hidden="true"></span></button>'+'<div id="songsBox">'+sideList()+'</div>':btn(i===0&&busy&&online?n+' · '+current.steps.length+'/'+current.team.length:n,'go('+i+')',i===page?'on':'',['audio-lines','book-open','layers','file-text'][i])).join('')+
 btn(T('工具中心','Tools'),'go(6)',page===6?'on':'','plug')+'<div class="push"></div>'+btn(T('模型设置','Models'),'go(4)',page===4?'on':'','settings-2')+
 btn(T('设置','Settings'),'go(5)',page===5?'on':'','gear')+'<div class="foot">'+btn(T('关于和弦','About'),'about()','mini')+btn(T('问题反馈','Feedback'),'openFeedback()','mini')+'</div>'
 restoreOffsets()
 $('main').innerHTML=[home,memory,library,historyView,settings,preferences,toolCenter][page]()
 if(page===4)feedback();if(page===5&&section===2)filterRows('');if(!page&&online&&!busy)centerVoice(focusSlot)
 if([1,2,3].includes(page)){
  const label=['',T('记忆内容','memories'),T('技能名称或说明','skills or descriptions'),T('任务标题或日期','tasks or dates')][page]
  $('main').firstElementChild.insertAdjacentHTML('afterend',T('<div class="finder"><input type="search" aria-label="搜索','<div class="finder"><input type="search" aria-label="Search ')+label+T('" placeholder="搜索','" placeholder="Search ')+label+'…" oninput="filterRows(this.value)"><small id="hits"></small></div>')
  filterRows('')
 }
 if(!page&&online)scrollChat84()
 if((!page||!online)&&!busy&&!current)$('draft').focus({preventScroll:true})
}
function newTask(){return addMelody()}
function offlineScore(){
 const labels=[T('提取结构','Structure'),T('定位证据','Evidence'),T('核对缺项','Gaps')]
 // All three voices follow the same staff.
 const lines=Array.from({length:9},(_,i)=>{
  let y=42+i*4
  return '<path d="M0 '+(10+i*9)+' C130 '+(12+i*8)+' 177 '+(105-i*7)+' 315 '+(59-i*3)+' S505 '+(1+i*6)+' 630 '+(46+i*4)+' S817 '+(95-i*7)+' 924 '+(8+i*9)+'" fill="none" stroke="url(#fade)" stroke-width="1.25"/>'
 }).join('')
 const points=[[154,55],[462,32],[770,77]]
 let notes=points.map(([x,y],i)=>{
  let tone=phase===i?'#c45b26':phase>i?'#097562':['#1e7267','#16725a','#397a84'][i]
  return '<g transform="translate('+x+' '+y+')" fill="'+tone+'">'+(phase===i?'<circle r="21" opacity=".12"/>':'')+'<ellipse rx="10" ry="7" transform="rotate(-24)"/><path d="M8 0v-28h2V0z"/></g>'
 }).join('')
 return '<svg class="music" viewBox="0 0 924 96" aria-hidden="true"><defs><linearGradient id="fade">'+
 '<stop stop-color="#8ab4ae" stop-opacity="0"/><stop offset=".18" stop-color="#7cb8ab"/><stop offset=".54" stop-color="#9ac9b6"/><stop offset=".83" stop-color="#80b4bd"/><stop offset="1" stop-color="#95b9ce" stop-opacity="0"/></linearGradient></defs>'+lines+notes+'</svg>'+
 '<div class="roles">'+(english?['Lead','Worker','Reviewer']:roleNames).map((s,i)=>'<div class="'+(phase===i?'active':'')+'"><b>'+s+(phase>i?' ✓':'')+'</b> <span>'+esc(labels[i])+'</span></div>').join('')+'</div>'
}
function home(){
 const parent=parent84()
 let modebar=''
 let tools=online?btn(T('文件夹','Folder'),'pickContext(true)','link')+btn(T('记忆与技能 · ','Memory & skills · ')+(chosen.length+selected.length),'materials()','link','layers'):btn(T('填入示例','Use sample'),'example()','link','file-text')
 return (online?T('<header class="top"><h2>协作台</h2><small>模型协作</small></header>','<header class="top"><h2>Workspace</h2><small>Team mode</small></header>'):'')+'<div class="desk"><div id="score">'+score()+'</div>'+chat84(parent)+
 '<section class="pad"><div id="fileSlot">'+fileShelf()+'</div><div class="bar"><h1>'+(online?(busy?T('当前任务','Current task'):parent?(english?'Continue · Turn '+((parent.round||1)+1):'继续修改 · 第 '+((parent.round||1)+1)+' 轮'):T('把任务交给团队','What should the team work on?')):T('检查一份项目说明','Check a project document'))+'</h1><small id="count">'+draft.length+' / 18000</small></div>'+
 T('<textarea id="draft" aria-label="任务内容" maxlength="18000" spellcheck="false" rows="5" ','<textarea id="draft" aria-label="Task" maxlength="18000" spellcheck="false" rows="5" ')+(busy?'readonly':'')+' placeholder="'+(online?parent?T('想改哪里？需要原件时请重新添加文件。','What would you like to change? Reattach source files as needed.'):T('描述目标、提供材料，写下你期望的结果…','Describe your goal, include source material and specify the expected result…'):T('粘贴 README 或操作说明，检查标题、执行步骤和验收依据…','Paste a README or instructions to check headings, steps and expected results…'))+'" oninput="updateDraft()">'+esc(draft)+'</textarea>'+
 '<div class="bar"><div class="row actions">'+(busy?T('<span class="quiet">正在处理…</span>','<span class="quiet">Working…</span>'):btn(T('打开文件','Open file'),'pickFile()','link','plus')+tools+(online?styleButton():''))+'</div>'+
 (busy?btn(T('停止后续步骤','Stop remaining steps'),'cancelRun()','line'):btn((online?T('预览分工','Preview team'):T('开始检查','Run check'))+'<kbd>Ctrl ↵</kbd>','start()','primary','play'))+'</div></section>'+
 '<div class="bar hint"><span>'+(online?T('可拖入文件或文件夹。发送前请核对选中的附件、记忆与技能。','Drop files or folders. Check attachments, memory and skills before sending.'):T('仅用本地规则，不会发送内容或调用模型。','Runs locally. No uploads or model calls.'))+'</span>'+(online?'<div class="row">'+btn(T('智能分配','Auto tools'),'go(6)','mini link')+btn(T('配置模型','Model settings'),'go(4)','mini link')+'</div>':btn(T('已读取 ','Loaded ')+(skills.length-1)+T(' 个本地技能',' local skills'),'go(2)','mini link','layers'))+'</div>'+
 '<div id="result">'+(busy&&online||parent&&!parent.error&&parent.steps.length===parent.team.length?'':current?result(current):'')+'</div></div>'
}
function updateDraft(){
 draft=$('draft').value;syncNav()
 $('count').textContent=draft.length+' / 18000'
}
function replaceText(s){
 if(busy||(page!==0&&online))return
 if(s.length>18000)return notify(T('文件超过 18000 字符，请截取需要的部分。','Limit the document to 18,000 characters.'))
 if(draft.trim()&&!confirm(T('替换当前输入内容？','Replace the current draft?')))return
 $('draft').value=s;updateDraft();$('draft').focus()
}
function pickFile(){
 if(online)return pickContext()
 let file=document.createElement('input');file.type='file';file.accept='.txt,.md,.markdown'
 file.onchange=async()=>{
  let f=file.files[0];if(!f)return
  if(f.size>100000||!/[.](md|markdown|txt)$/i.test(f.name))return notify(T('请选择 100 KB 以内的 Markdown 或文本文件。','Choose a Markdown or text file under 100 KB.'))
  replaceText(await f.text())
 };file.click()
}
function example(){replaceText(english?englishSample:sample)}

function toggle(a,n,v){shareAllDefault=false;if(v)a.push(n);else if(a.includes(n))a.splice(a.indexOf(n),1);shareSize()}
function choices(arr,isMem){return arr.map((a,i)=>'<label class="choice"><input type="checkbox" '+((isMem?chosen:selected).includes(isMem?a.id:a.name)?'checked':'')+' onchange="toggle('+(isMem?'chosen,state.mem['+i+'].id':'selected,skills['+i+'].name')+',this.checked)"><span>'+esc(isMem?a.text:a.name)+'</span></label>').join('')}

