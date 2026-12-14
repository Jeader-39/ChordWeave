
'use strict'
const icons={"audio-lines":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M2 10v3\" />\n  <path d=\"M6 6v11\" />\n  <path d=\"M10 3v18\" />\n  <path d=\"M14 8v7\" />\n  <path d=\"M18 5v13\" />\n  <path d=\"M22 10v3\" />\n</svg>\n","layers":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M12.83 2.18a2 2 0 0 0-1.66 0L2.6 6.08a1 1 0 0 0 0 1.83l8.58 3.91a2 2 0 0 0 1.66 0l8.58-3.9a1 1 0 0 0 0-1.83z\" />\n  <path d=\"M2 12a1 1 0 0 0 .58.91l8.6 3.91a2 2 0 0 0 1.65 0l8.58-3.9A1 1 0 0 0 22 12\" />\n  <path d=\"M2 17a1 1 0 0 0 .58.91l8.6 3.91a2 2 0 0 0 1.65 0l8.58-3.9A1 1 0 0 0 22 17\" />\n</svg>\n","book-open":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M12 5v16\" />\n  <path d=\"M20.001 19A2 2 0 0 0 22 17V5a2 2 0 0 0-1.999-2L16 3.002A5 5 0 0 0 12 5a5 5 0 0 0-4-2H4a2 2 0 0 0-2 2v12a2 2 0 0 0 1.999 2H8a5 5 0 0 1 4 2 5 5 0 0 1 4-2z\" />\n</svg>\n","settings-2":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M14 17H5\" />\n  <path d=\"M19 7h-9\" />\n  <circle cx=\"17\" cy=\"17\" r=\"3\" />\n  <circle cx=\"7\" cy=\"7\" r=\"3\" />\n</svg>\n","plus":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M5 12h14\" />\n  <path d=\"M12 5v14\" />\n</svg>\n","power":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M12 2v10\" />\n  <path d=\"M18.4 6.6a9 9 0 1 1-12.77.04\" />\n</svg>\n","file-text":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M6 22a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h8a2.4 2.4 0 0 1 1.704.706l3.588 3.588A2.4 2.4 0 0 1 20 8v12a2 2 0 0 1-2 2z\" />\n  <path d=\"M14 2v5a1 1 0 0 0 1 1h5\" />\n  <path d=\"M10 9H8\" />\n  <path d=\"M16 13H8\" />\n  <path d=\"M16 17H8\" />\n</svg>\n","check":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M20 6 9 17l-5-5\" />\n</svg>\n","download":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M12 15V3\" />\n  <path d=\"M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4\" />\n  <path d=\"m7 10 5 5 5-5\" />\n</svg>\n","x":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M18 6 6 18\" />\n  <path d=\"m6 6 12 12\" />\n</svg>\n","refresh-cw":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M3 12a9 9 0 0 1 9-9 9.75 9.75 0 0 1 6.74 2.74L21 8\" />\n  <path d=\"M21 3v5h-5\" />\n  <path d=\"M21 12a9 9 0 0 1-9 9 9.75 9.75 0 0 1-6.74-2.74L3 16\" />\n  <path d=\"M8 16H3v5\" />\n</svg>\n","play":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M5 5a2 2 0 0 1 3.008-1.728l11.997 6.998a2 2 0 0 1 .003 3.458l-12 7A2 2 0 0 1 5 19z\" />\n</svg>\n","pencil":"<svg\n  xmlns=\"http://www.w3.org/2000/svg\"\n  class=\"icon\" width=\"24\"\n  height=\"24\"\n  viewBox=\"0 0 24 24\"\n  fill=\"none\"\n  stroke=\"currentColor\"\n  stroke-width=\"2\"\n  stroke-linecap=\"round\"\n  stroke-linejoin=\"round\"\n>\n  <path d=\"M21.174 6.812a1 1 0 0 0-3.986-3.987L3.842 16.174a2 2 0 0 0-.5.83l-1.321 4.352a.5.5 0 0 0 .623.622l4.353-1.32a2 2 0 0 0 .83-.497z\" />\n  <path d=\"m15 5 4 4\" />\n</svg>\n"}, licenseText="ISC License\n\nCopyright (c) 2026 Lucide Icons and Contributors\n\nPermission to use, copy, modify, and/or distribute this software for any\npurpose with or without fee is hereby granted, provided that the above\ncopyright notice and this permission notice appear in all copies.\n\nTHE SOFTWARE IS PROVIDED \"AS IS\" AND THE AUTHOR DISCLAIMS ALL WARRANTIES\nWITH REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF\nMERCHANTABILITY AND FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR\nANY SPECIAL, DIRECT, INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES\nWHATSOEVER RESULTING FROM LOSS OF USE, DATA OR PROFITS, WHETHER IN AN\nACTION OF CONTRACT, NEGLIGENCE OR OTHER TORTIOUS ACTION, ARISING OUT OF\nOR IN CONNECTION WITH THE USE OR PERFORMANCE OF THIS SOFTWARE.\n\n---\n\nThe following Lucide icons are derived from the Feather project:\n\nairplay, alert-circle, alert-octagon, alert-triangle, aperture, arrow-down-circle, arrow-down-left, arrow-down-right, arrow-down, arrow-left-circle, arrow-left, arrow-right-circle, arrow-right, arrow-up-circle, arrow-up-left, arrow-up-right, arrow-up, at-sign, calendar, cast, check, chevron-down, chevron-left, chevron-right, chevron-up, chevrons-down, chevrons-left, chevrons-right, chevrons-up, circle, clipboard, clock, code, columns, command, compass, corner-down-left, corner-down-right, corner-left-down, corner-left-up, corner-right-down, corner-right-up, corner-up-left, corner-up-right, crosshair, database, divide-circle, divide-square, dollar-sign, download, external-link, feather, frown, hash, headphones, help-circle, info, italic, key, layout, life-buoy, link-2, link, loader, lock, log-in, log-out, maximize, meh, minimize, minimize-2, minus-circle, minus-square, minus, monitor, moon, more-horizontal, more-vertical, move, music, navigation-2, navigation, octagon, pause-circle, percent, plus-circle, plus-square, plus, power, radio, rss, search, server, share, shopping-bag, sidebar, smartphone, smile, square, table-2, tablet, target, terminal, trash-2, trash, triangle, tv, type, upload, x-circle, x-octagon, x-square, x, zoom-in, zoom-out\n\nThe MIT License (MIT) (for the icons listed above)\n\nCopyright (c) 2013-present Cole Bemis\n\nPermission is hereby granted, free of charge, to any person obtaining a copy\nof this software and associated documentation files (the \"Software\"), to deal\nin the Software without restriction, including without limitation the rights\nto use, copy, modify, merge, publish, distribute, sublicense, and/or sell\ncopies of the Software, and to permit persons to whom the Software is\nfurnished to do so, subject to the following conditions:\n\nThe above copyright notice and this permission notice shall be included in all\ncopies or substantial portions of the Software.\n\nTHE SOFTWARE IS PROVIDED \"AS IS\", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR\nIMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,\nFITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE\nAUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER\nLIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,\nOUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE\nSOFTWARE.\n", sample="# 日志汇总示例\n\n这是一份虚构项目的公开测试样本。\n\n## 安装\n\n在项目目录执行 `python summarize.py`。\n\n## 验收\n\n程序应输出汇总条数。样本未说明预期条数。\n"
const $=id=>document.getElementById(id),esc=x=>String(x??'').replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;').replaceAll('"','&quot;').replaceAll("'","&#39;")
const ico=n=>icons[n]||'',btn=(s,action,cl='',ic='')=>'<button class="'+cl+'" onclick="'+action+'">'+ico(ic)+s+'</button>'
icons.plug='<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M8 3v5m8-5v5M5 8h14v3a7 7 0 0 1-14 0zM12 18v3"/></svg>'
icons.gear='<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8"><path d="M9 3h6l.7 3 2 1.1 3-.5 2 5-2.5 2v2.1l.5 1.8-4 3-2.6-1.6H10L7.4 20.5l-4-3 .6-2v-2L1.5 11l2.2-4.6 2.8.8L8.4 6Z" stroke-linejoin="round"/><circle cx="12" cy="12" r="3.4"/></svg>'
let navNames=[T('协作台','Workspace'),T('记忆库','Memory'),T('技能库','Skills'),T('任务记录','History'),T('模型设置','Models')]
let state,skills,page=0,busy=false,online=true,chosen=[],selected=[],draft='',current=null,phase=-1,keys={},timer,stop=false
const builtin={name:'文稿检查',body:'定位文稿的结构、可执行步骤和可验证的预期结果。给出原文证据和待补内容，禁止虚构数据。',deps:[],local:true}
const logo='<div class="logo"><svg viewBox="0 0 40 40"><rect width="40" height="40" rx="12" fill="#105b51"/>'+[10,19,28].map((x,i)=>'<g fill="'+['white','#b1edcf','#ffbf8c'][i]+'"><ellipse cx="'+x+'" cy="'+[25,18,23][i]+'" rx="3.6" ry="2.8"/><rect x="'+(x+2)+'" y="'+[12,5,10][i]+'" width="1.6" height="13"/></g>').join('')+'</svg>ChordWeave</div>'
function notify(s){document.querySelector('.msg')?.remove();let b=document.createElement('div');b.className='msg';b.textContent=s;($('modal').open?$('modal'):document.body).append(b);setTimeout(()=>b.remove(),4200)}
window.onunhandledrejection=e=>notify(e.reason.message)
async function save(){let r=await api('save',state);state.rev=r.rev}
function pop(title,body){$('modal').innerHTML='<header><h2>'+esc(title)+'</h2>'+btn(T('关闭','Close'),"closePop()",'mini','x')+'</header>'+body;if(!$('modal').open)$('modal').showModal()}
function closePop(){$('modal').close();$('modal').innerHTML=''}
function title(s,desc,action=''){return '<header><div><h1>'+s+'</h1><small>'+desc+'</small></div>'+action+'</header>'}
async function init(){
 let a=await api('init');outputDir=a.outputDir||'';state=a.state;if(!window.ranksReady){try{keys=await api('loadKeys')}catch(e){vaultError=true;notify(e.message)}
 recipientAddress=a.feedbackAddress||"";permission=a.policy||"smart";acpFlags=a.acp||{};abilityDB=a.abilities||abilityDB;registry=a.registry||{};readRanks(a.ranks);window.ranksReady=true;}skills=[builtin,...a.skills.items];skills.root=a.skills.root
 state.models??={};state.team??=['DeepSeek','DeepSeek','Kimi'];restoreTeam();if(!window.prefsReady){closeToTray=a.closeToTray;uiLang(a.english);window.prefsReady=true}else uiLang(english)
 if(shareAllDefault)resetSharing();chosen=chosen.filter(n=>state.mem.some(m=>m.id===n));selected=selected.filter(n=>skills.some(s=>s.name===n));render()
}
function go(i){document.querySelector('.msg')?.remove();if(!state)return;if(writing)return;if(busy&&!online)return;if(i===5)section=0;switchDesk(true);page=i;render();window.scrollTo(0,0)}
function memory(){return title(T('记忆库','Memory'),T('选择要共享的记忆。每次任务开始前可预览发送内容。','Choose what to share. Preview the contents before each task.'),btn(T('新建记忆','New memory'),'edit(-1)','primary','plus'))+'<div class="stack">'+memorySwitch()+(state.mem.map((m,i)=>'<article class="paper"><div class="bar"><small>'+(m.auto?T("自动提取 · ","Automatic · "):"")+esc(m.time)+'</small><div>'+btn(T('编辑','Edit'),'edit('+i+')','mini','pencil')+btn(T('删除','Delete'),'removeMem('+i+')','danger')+'</div></div><pre>'+esc(m.text)+'</pre></article>').join('')||T('<p class="empty">试着写下第一条记忆，例如「每条结论附原文依据」。</p>','<p class="empty">Add a preference such as “Cite a source for each conclusion.”</p>'))+'</div>'}
function edit(i){if(busy)return;pop(i<0?T('新建记忆','New memory'):T('编辑记忆','Edit memory'),T('<div class="stack"><textarea id="memo" rows="6" maxlength="2000" placeholder="希望团队记住什么？">','<div class="stack"><textarea id="memo" rows="6" maxlength="2000" placeholder="What should the team remember?">')+esc(state.mem[i]?.text)+T('</textarea><small>记忆以明文保存在本机，请勿写入密钥。修改不会改变历史任务快照。</small>','</textarea><small>Memories are stored in plain text on this device. Keep secrets out. Edits do not change previous task snapshots.</small>')+btn(T('保存记忆','Save memory'),'storeMem('+i+')','primary')+'</div>')}
async function storeMem(i){let text=$('memo').value.trim();if(!text)return notify(T('请填写记忆','Enter a memory first.'));let m={id:state.mem[i]?.id||crypto.randomUUID(),text,time:new Date().toLocaleString(english?'en-US':'zh-CN')};if(i<0)state.mem.unshift(m);else state.mem[i]=m;if(shareAllDefault)resetSharing();await save();closePop();render()}
async function removeMem(i){if(busy)return notify(T("请稍后删除","Wait for the task to finish"));if(!confirm(T('删除这条记忆？历史任务中的快照需单独删除。','Delete this memory? Previous task snapshots must be deleted separately.')))return;chosen=chosen.filter(id=>id!==state.mem[i].id);state.mem.splice(i,1);await save();render()}
function historyView(){return title(T('任务记录','History'),T('输入、共享内容和各步结果以明文保存在本机。','Inputs, shared material and step results are stored locally in plain text.'),btn(T('核验 JSON','Verify JSON'),'chooseRecord()','line','check'))+recent(liveOnly())}
let pending
function offline(i,r){
 let lines=r.task.split(/\r?\n/),find=re=>lines.flatMap((x,j)=>re.test(x)?[T('第 ','Line  ')+(j+1)+T(' 行　',' : ')+x.trim().slice(0,160)]:[]).slice(0,4)
 let heads=find(/^#{1,6}\s/),cmd=find(/(?:python|npm|dotnet|pip|node|git|cargo|java|go run)\s+\S|点击|运行|执行|\brun\b|\binstall\b/i),test=find(/预期|应输出|验收|期望|expected|acceptance|should/i)
 if(!i)return [T('共 ','Total ')+lines.length+T(' 行，按 Markdown 标题、执行步骤、验收依据三项检查。','  lines. Check Markdown headings, steps and expected results.'),...heads]
 if(i===1)return [T('按主控清单提取执行和验收原文。','Source excerpts for steps and acceptance criteria'),...(cmd.length?cmd:[T('未找到常见执行步骤。','No recognizable steps found.')]),...(test.length?test:[T('未找到验收描述。','No acceptance criteria found.')])]
 let issues=[];if(!heads.length)issues.push(T('补充 Markdown 标题以标明用途。','Add a Markdown heading that describes the purpose.'));if(!cmd.length)issues.push(T('补充可复现的执行步骤。','Add reproducible steps.'))
 if(!test.some(x=>!/(未说明|缺少|尚未|未给出|待补|not specified|missing)/i.test(x)&&/(\d|成功|失败|返回空|true|false)/i.test(x.slice(x.indexOf(english?': ':T('行　',': '))+2))))issues.push(T('未识别到明确的验收值。请提供一组已知输入及对应的预期结果。','No specific expected value was found. Give a sample input and the expected output.'))
 return [T('已核对上一步的 ','Checked  ')+(r.steps[1].findings.length-1)+T(' 条提取记录。','  excerpts from the previous step.'),...issues.length?issues:[T('基础规则未发现缺项，仍需人工复核。','Basic checks passed. Review the document manually.')],T('仅按文本规则检查，未执行文中命令。','Text checks only. No commands were run.')]
}
async function hash(s){return [...new Uint8Array(await crypto.subtle.digest('SHA-256',new TextEncoder().encode(s)))].map(x=>x.toString(16).padStart(2,'0')).join('')}
function cancelRun(){stop=true;if(online){api('toolStop');refreshBoard()}notify(T('当前步骤结束后将停止，已发送的请求可能计费。','Stopping after active requests finish. Charges may still apply.'))}
async function legacyRun(){
 if(busy||!pending)return
 closePop();let r=current=pending;pending=null;busy=true;api("busy",{on:true});stop=false;phase=0;render();$('draft').disabled=true
 try{
  r.digest=await hash(r.input)
  for(let i=0;i<3;i++){
   if(stop)throw Error(T('用户停止','Stopped by user'))
   phase=i;$('score').innerHTML=score()
   let p=r.team[i],agent_id=roleNames[i]+' / '+p
   let prompt=r.input+r.steps.map((s,j)=>'\n\n'+roleNames[j]+'交接内容\n'+s.findings.join('\n')).join('')
   let step={task_id:r.id,agent_id,input_sha256:await hash(r.input)}
   step.findings=offline(i,r)
   if(step.input_sha256!==r.digest||step.task_id!==r.id||step.agent_id!==agent_id||!step.findings.length||step.findings.some(x=>typeof x!=='string'||!x.trim()))throw Error(T('结果校验未通过','Result validation failed'))
   step.handoff_sha256=await hash(prompt)
   step.output_sha256=await hash(JSON.stringify(step.findings))
   r.steps.push(step);$('result').innerHTML=result(r)
  }
  await verify(r);phase=3;r.status=online?T('模型已返回','Responses received'):T('检查完成','Check complete')
 }catch(e){r.status=T('已停止','Stopped');r.error=(english?['Lead','Worker','Reviewer'][phase]:roleNames[phase])+' · '+e.message}
 finally{busy=false;api("busy",{on:false});state.runs.unshift(r);if(shareAllDefault)resetSharing();render();$('result').scrollIntoView({behavior:'smooth',block:'start'});try{await save()}catch(e){pop(T('记录未保存','Record not saved'),esc(e.message)+result(r))}}
}
function result(r){
 return '<div class="stack"><div class="bar"><h2>'+esc(statusText(r.status))+'</h2>'+(!busy?btn(T('导出 JSON','Export JSON'),"downloadRun('"+encodeURIComponent(r.id)+"')",'line mini','download'):'')+'</div>'+styleInfo(r)+taskTools(r)+(r.error?'<p class="danger">'+esc(r.error)+'</p>':'')+(r.format===4?[...r.steps].reverse():r.steps).map((s,i)=>'<article class="paper"><div class="bar"><b>'+esc(stepName(r,s)+(s.displayName&&s.displayName!==s.requestedModel?' · '+s.displayName:''))+'</b></div>'+(s.requestedModel?modelReceipt(s.requestedModel,s.model,s.evidence,s.usage):'<small>'+esc(s.model||T('离线规则','Local rules'))+'</small>')+traces(s.events)+md((!r.online&&r.steps.length===3?offline(i,r):s.findings).join('\n'))+'</article>').join('')+T('<details><summary>查看共同输入和 SHA-256 摘要</summary><small>','<details><summary>Shared input and SHA-256 digest</summary><small>')+esc(r.digest)+'</small><pre>'+esc(r.input)+'</pre></details></div>'
}
// Verify structure, the common context and every handoff without loading records into the workspace.
async function legacyVerify(r){
 const fail=msg=>{throw Error(msg)}
 if(!r||typeof r.task!=='string'||typeof r.id!=='string'||!Array.isArray(r.team)||r.team.length!==3||!Array.isArray(r.steps)||r.steps.length!==3)fail(T('需要完整的三步记录。','A complete three-step record is required.'))
 let original=JSON.stringify({task:r.task,memories:r.memories,skills:r.skills},null,2)
 if(original!==r.input||await hash(original)!==r.digest)fail(T('共同输入与摘要不一致。','The input does not match its digest.'))
 let prompt=original
 for(let i=0;i<3;i++){
  let s=r.steps[i]
  if(s.task_id!==r.id||s.agent_id!==roleNames[i]+' / '+r.team[i]||s.input_sha256!==r.digest)fail(T('任务编号、角色或输入不一致。','Task ID, role or input mismatch.'))
  if(!Array.isArray(s.findings)||!s.findings.length||s.findings.some(x=>typeof x!=='string'||!x.trim()))fail(T('输出格式不符。','Unexpected output format.'))
  if(s.handoff_sha256!==await hash(prompt)||s.output_sha256!==await hash(JSON.stringify(s.findings)))fail((english?['Lead','Worker','Reviewer'][i]:roleNames[i])+T('的交接内容或输出与摘要不一致。',' handoff or output does not match the digest.'))
  prompt+='\n\n'+roleNames[i]+'交接内容\n'+s.findings.join('\n')
 }
 return true
}
function chooseRecord(){
 pop(T('核验已导出的任务','Verify exported task'),T('<div class="stack"><p>仅在本地读取文件，核对任务编号、角色、共同输入和各步交接的 SHA-256。不导入数据，不验证来源或答案正确性。</p><input type="file" accept=".json" id="file"><b id="verdict"></b></div>','<div class="stack"><p>Checks task IDs, roles, shared input and handoff hashes locally. No import. This does not verify authorship or accuracy.</p><input type="file" accept=".json" id="file"><b id="verdict"></b></div>'))
 $('file').onchange=async e=>{
  const out=$('verdict'),f=e.target.files[0];if(!f)return
  try{if(f.size>20000000)throw Error(T('文件过大。','File too large.'));await verify(JSON.parse(await f.text()));out.textContent=T('通过 · 记录相互一致。','Passed · Records are consistent.')}
  catch(err){out.textContent=T('未通过 · ','Failed · ')+err.message}
 }
}
async function downloadRun(id){
 let r=state.runs.find(x=>x.id===id)||current
 if(await api('export',{body:JSON.stringify(r,(k,v)=>k==='outputDir'?undefined:v,2)}))notify(T('已导出任务记录','Record exported'))
}
function about(){
 const keys=T(['搜索记忆、技能或历史','新建任务','预览分工或运行离线检查','打开文本文件','切换页面','关闭对话框'],['Search memory, skills or history','New task','Preview team or run offline check','Open a text file','Switch pages','Close dialog'])
 const shortcuts=['Ctrl + F','Ctrl + N','Ctrl + Enter','Ctrl + O','Ctrl + 1–6','Esc']
 pop(T('关于和弦','About ChordWeave'),'<div class="stack" id="aboutProject"><div class="bar"><b style="font-size:22px;color:var(--a)">ChordWeave</b><span class="tag">v0.8.2 · Alpha</span></div>'+
 '<p>'+T('和弦是一款多智能体协作桌面应用。你可以为主控、执行和复核分别选择 AI 模型，也可以让和弦按任务自动分工。','ChordWeave is a desktop app for coordinating AI agents. Choose models to plan, carry out and review a task, or let ChordWeave assign the roles.')+'</p>'+
 '<p>'+T('团队共享你选中的记忆、技能和工具，生成的文件保存在你指定的文件夹。','The team shares the memories, skills and tools you select. Files are saved in your chosen folder.')+'</p>'+
 '<details><summary>'+T('键盘快捷键','Keyboard shortcuts')+'</summary>'+keys.map((s,i)=>'<div class="shortcutRow"><span><kbd>'+shortcuts[i].split(' + ').join('</kbd> + <kbd>')+'</kbd></span>'+s+'</div>').join('')+'</details>'+
 '<details><summary>'+T('本机数据与第三方许可','Local data and third-party licenses')+'</summary><p>%LOCALAPPDATA%&#92;ChordWeave</p><small>'+T('第三方许可随程序提供，详见 THIRD-PARTY.md。','See THIRD-PARTY.md in the app folder for third-party notices.')+'</small><pre class="scroll">'+esc(licenseText)+'</pre></details></div>')
}
$('modal').addEventListener('close',()=>{issuePictures=[];$('modal').onpaste=null;if(page===0&&!busy)render()})
document.addEventListener('keydown',e=>{
 if(!state||busy&&!/^Digit[1-6]$/.test(e.code)||e.isComposing||!e.ctrlKey||$('modal').open||$('skillReader'))return
 let k=e.key.toLowerCase()
 if(k==='f'&&$('hits'))document.querySelector('.finder input').focus()
 else if(k==='n')newTask()
 else if(/^[1-6]$/.test(k))go(+k-1)
 else if((!page||!online)&&k==='enter')start()
 else if((!page||!online)&&k==='o')pickFile()
 else return
 e.preventDefault()
})
init().catch(e=>$('main').textContent=T('无法读取本地工作区。','Could not load workspace. ')+e.message)