let english=false,section=0
function T(zh,en){return english?en:zh}
function uiLang(en){
 english=en
 document.documentElement.lang=en?'en':'zh-CN'
 document.title=T('和弦 ChordWeave','ChordWeave')
 navNames=T(['协作台','记忆库','技能库','任务记录'],['Workspace','Memory','Skills','History'])
 Object.assign(providerNames,T({GLM:'智谱 · GLM',Kimi:'月之暗面 · Kimi',Qwen:'百炼 · 千问'},{GLM:'Zhipu · GLM',Kimi:'Moonshot · Kimi',Qwen:'Alibaba · Qwen'}))
 const includeBuiltin=skills&&selected.includes(skills[0].name),oldBuiltin=skills?.[0].name
 if(skills)skills[0]=en?{name:'Document check',body:'Check headings, steps and expected results. Cite the source and flag missing details.',deps:[],local:true}:builtin
 if(includeBuiltin)selected=selected.map(n=>n===oldBuiltin?skills[0].name:n)
 document.querySelector('.msg')?.remove()
 notes={}
}
async function setLanguage(en){
 await api('language',{english:en})
 uiLang(en);render()
}
function sections(){
 return '<div class="tabs">'+btn(T('常规','General'),'showSection(0)',section===0?'selected':'')+btn(T('诊断','Diagnostics'),'showSection(1)',section===1?'selected':'')+btn(T('已归档任务','Archived tasks'),'showSection(2)',section===2?'selected':'')+btn(T('用量','Usage'),'showSection(3)',section===3?'selected':'')+'</div>'
}
const sessions=[{},{}]
function switchDesk(v){
 if(online===v)return
 sessions[+online]={draft,current,phase}
 online=v
 const prev=sessions[+v]
 draft=prev.draft??'';current=prev.current??null;phase=prev.phase??-1
}
function showSection(i){
 if(busy&&i===1)return notify(T('请先停止当前任务。','Stop the current task first.'))
 section=i;switchDesk(i!==1);render();window.scrollTo(0,0)
}
function preferences(){
 const top=title(T('设置','Settings'),T('更改会立即保存到这台电脑。','Changes are saved on this device immediately.'))+sections()
 if(section===2)return top+archives()
 if(section===3)return top+usagePanel()
 if(section===1)return top+'<div class="diag"><h2>'+T('离线检查','Offline check')+'</h2><p class="quiet">'+T('用示例或自己的文稿检查本地处理流程。无需密钥，不测试模型连接。','Check local processing with the sample or your own document. No key needed. This does not test model connectivity.')+'</p>'+home()+'</div>'
 return top+'<div class="paper bar language"><div><h2>'+T('语言','Language')+'</h2><small>'+T('选择和弦的显示语言。','Choose the display language.')+'</small></div><select id="language" aria-label="'+T('语言','Language')+'" onchange="setLanguage(this.value===\'en\')"><option lang="zh-CN" value="zh" '+(!english?'selected':'')+'>简体中文</option><option lang="en" value="en" '+(english?'selected':'')+'>English</option></select></div>'+outputSettings()+general()+permissionPanel()+acpSettings()
}
function displayLabel(i,n){return english?(i===0?'Lead':i===n-1?'Reviewer':'Worker '+i):label(i,n)}
function stepName(r,s){
 if(!english)return s.agent_id
 const i=s.index??r.steps.indexOf(s)
 return (r.format===4?displayLabel(i,r.team.length):['Lead','Worker','Reviewer'][i])+' / '+(r.online?r.team[i]:['Local parser','Source scan','Rule check'][i])
}
function statusText(v){
 const names={'复核完成':'Review complete','已停止':'Stopped','检查完成':'Check complete','模型已返回':'Responses received','进行中':'Running'}
 if(english)return names[v]||v
 return Object.keys(names).find(k=>names[k]===v)||v
}
const englishSample='# Log summary\n\nA sample project for offline diagnostics.\n\n## Setup\n\nRun `python summarize.py` in the project folder.\n\n## Acceptance\n\nThe output should show the total count. The expected count is not specified.'


let permission='smart'
function policyNames(){return {ask:T('逐次确认','Ask each time'),smart:T('智能授权','Smart authorization'),full:T('完全授权','Full authorization')}}
function policyNote(){
 return ({
  ask:T('每次共享工具调用均需确认。ACP 执行成员使用计划或只读模式，直接写入可能受限。','Confirm each shared action. ACP workers use plan or read-only mode, limiting direct writes.'),
  smart:T('允许在工作区编辑并生成文档。浏览器、桌面、外部工具和客户端额外授权请求需确认。','Allow workspace edits and document creation. Confirm browser, desktop, external tools and additional client permissions.'),
  full:T('自动允许共享工具和 ACP 发来的单次授权请求，包括桌面、浏览器和外部操作。仅用于可信任务。','Allow shared tools and ACP single-use requests automatically, including desktop, browser and external actions. Use trusted tasks only.')
 })[permission]
}
async function changePolicy(value){
 if(acpBusy||busy){render();return}
 acpBusy=true
 try{permission=await api('policy',{value});acpChecks={}}catch(e){notify(e.message)}finally{acpBusy=false;render()}
}
function permissionPanel(){
 return '<div class="paper stack" style="margin-top:16px"><div class="bar"><h2>'+T('工具权限','Tool permissions')+'</h2><select id="policy" onchange="changePolicy(this.value)">'+Object.entries(policyNames()).map(([key,value])=>'<option value="'+key+'" '+(permission===key?'selected':'')+'>'+value+'</option>').join('')+'</select></div><small>'+policyNote()+'</small><small>'+T('仅管理和弦收到的请求。客户端自行执行的操作、系统权限和沙箱仍由各自控制。','Covers requests received by ChordWeave. Client-side actions, OS permissions and sandbox rules remain independent.')+'</small></div>'
}
let acpFlags={},acpBusy=false,acpChecks={}
function acpSettings(){
 return '<div class="paper stack" style="margin-top:16px"><h2>'+T('智能体连接','Agent connections')+'</h2><small>'+T('默认使用 ACP。主控和复核负责文本，执行成员可调用共享工具。检查连接只创建空会话。失败时可手动切回原客户端。','ACP by default. Leads and reviewers handle text. Workers can use shared tools. Checks open an empty session. Switch to Native manually if needed.')+'</small>'+
 ['Antigravity','Codex'].map((p,i)=>'<div class="bar"><div><b>'+p+'</b><br><small>'+esc(acpChecks[p]||(i?T('需 Node.js 24+ 和 Codex 登录','Requires Node.js 24+ and signed-in Codex'):'agy acp'))+'</small></div><div class="row" style="flex-wrap:nowrap">'+btn(T('检查连接','Check'),'checkAcp('+i+')','mini line')+'<select style="width:125px" aria-label="'+p+'" onchange="setAcp('+i+',this.value)"><option value="native">'+T('原客户端','Native')+'</option><option value="acp" '+(acpFlags[p]?'selected':'')+'>ACP</option></select></div></div>').join('')+'</div>'
}
async function checkAcp(i){
 if(busy||acpBusy)return
 const provider=['Antigravity','Codex'][i]
 acpBusy=true;acpChecks[provider]=T('检查中…','Checking…');render()
 try{
  const a=await api('acpCheck',{provider})
  acpChecks[provider]='✓ '+a.accepted+' · '+a.mode+' · v'+a.version
 }catch(e){acpChecks[provider]=e.message}finally{acpBusy=false;if(page===5)render()}
}
async function setAcp(i,v){
 const provider=['Antigravity','Codex'][i],enabled=v==='acp'
 if(busy||acpBusy){render();return}
 acpBusy=true
 try{await api('acpSet',{provider,enabled});acpFlags[provider]=enabled}
 catch(e){notify(e.message)}finally{acpBusy=false;if(page===5)render()}
}
