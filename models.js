let vaultError=false
const providerNames={OpenAI:'OpenAI · GPT',Gemini:'Google · Gemini',GLM:'智谱 · GLM',Claude:'Anthropic · Claude',DeepSeek:'DeepSeek',Kimi:'月之暗面 · Kimi',Qwen:'百炼 · 千问',MiniMax:'MiniMax',Grok:'xAI · Grok',Mistral:'Mistral',Codex:'ChatGPT · Codex',Antigravity:'Google · Antigravity',WorkBuddy:'WorkBuddy Code'}
const hosts={OpenAI:'api.openai.com',Gemini:'generativelanguage.googleapis.com',GLM:'open.bigmodel.cn',Claude:'api.anthropic.com',DeepSeek:'api.deepseek.com',Kimi:'api.moonshot.cn',Qwen:'dashscope.aliyuncs.com',MiniMax:'api.minimax.cn',Grok:'api.x.ai',Mistral:'api.mistral.ai'}
const providers=Object.keys(providerNames),roleNames=['主控','执行','复核']
let provider='OpenAI',form=null,cache={},verified={},loading={},notes={}
function draftConfig(){
 return {models:{...state.models},ws:state.workspace||'',keys:{...keys}}
}
function selectProvider(i){
 syncCredentials()
 provider=providers[i];render()
}
function settings(){
 form??=draftConfig()
 const p=provider,ids=cache[p]?.ids||[],m=form.models[p]||''
 const left=sourcePane()
 let html=title(T('模型设置','Models'),T('长按平台拖动排序，松手自动保存。开启成功优先后可在组内排序。','Hold and drag to reorder. Success first keeps sorting within groups.'),'<div class="row">'+btn(T('能力库','Capabilities'),'capabilityPage()','line')+btn(T('保存设置','Save settings'),'setModels()','primary','check')+'</div>')
 return html+'<div class="modelsGrid"><div class="sources">'+left+'</div><div class="panel">'+
 (client(p)?clientPanel(p):( '<div class="bar"><h2>'+esc(providerNames[p])+'</h2>'+btn(T('清除此密钥','Clear key'),'clearKey()','mini link')+'</div><small id="hostname">'+esc(host(p))+'</small>'+
 (p==='Qwen'?T('<label>北京工作空间 ID（可选）<input id="ws" value="','<label>Beijing workspace ID (optional)<input id="ws" value="')+esc(form.ws)+T('" placeholder="旧版 DashScope 可留空" oninput="syncCredentials()"></label>','" placeholder="Leave blank for legacy DashScope" oninput="syncCredentials()"></label>'):'')+
 T('<label>API Key<div class="inputline"><input type="password" id="secret" autocomplete="off" spellcheck="false" placeholder="粘贴 ','<label>API Key<div class="inputline"><input type="password" id="secret" autocomplete="off" spellcheck="false" placeholder="Paste ')+esc(p)+T(' 的 API Key" value="','  API key" value="')+esc(form.keys[p])+'" oninput="syncCredentials()">'+btn(T('拉取模型','Fetch models'),'pull()','line','refresh-cw')+'</div></label>'+
 '<small>'+ (vaultError?T('无法读取密钥。请先检查 Windows 账户，清空所有密钥会删除原文件。','Keys unavailable. Check your Windows account. Clearing all keys deletes the original file.'):T('拉取或验证成功后自动加密保存。也可点击「保存设置」。仅限本机当前 Windows 账户。','Successful fetches, tests and Save settings encrypt keys locally for this Windows account.'))+'</small>'))+
 T('<label>默认模型 ID<input id="modelId" value="','<label>Default model ID<input id="modelId" value="')+esc(m)+T('" placeholder="从下方选择，或直接输入模型 ID" spellcheck="false" autocomplete="off" oninput="modelInput()"></label>','" placeholder="Select below or enter a model ID" spellcheck="false" autocomplete="off" oninput="modelInput()"></label>')+
 T('<div class="inputline"><input id="idFilter" type="search" aria-label="搜索模型" placeholder="搜索候选…" oninput="searchIds()" ','<div class="inputline"><input id="idFilter" type="search" aria-label="Search models" placeholder="Filter…" oninput="searchIds()" ')+(ids.length?'':'hidden')+T('><select aria-label="候选模型" id="candidates" onchange="chooseId(this.value)" ','><select aria-label="Model list" id="candidates" onchange="chooseId(this.value)" ')+(ids.length?'':'disabled')+'>'+listOptions(ids)+'</select></div>'+
 '<div id="infoPanel"></div><div id="feedback" aria-live="polite"></div><div class="bar">'+btn(T('验证调用','Test request'),'probe()','line','play')+T('<small>单次文本请求，可能计费</small></div>','<small>One text request. Charges may apply.</small></div>')+
 T('<div class="bottom sub">拉取只查询模型目录，不发送对话。候选可能包含无法调用的模型。','<div class="bottom sub">Fetching loads the catalog only. Some models may be unavailable.')+(['GLM','MiniMax'].includes(p)?T(' 此平台尝试兼容目录接口，失败时可直接手填。',' If the compatible endpoint fails, enter the ID manually.'):'')+T(' 每个成员可单独指定模型。</div></div></div>',' Each member can use a different model.</div></div></div>')+
 T('<div class="bar section"><small>✓ 曾调用成功　蓝点表示已填密钥　Alt + ↑ / ↓ 调整顺序</small>','<div class="bar section"><small>✓ Past success · Blue dot: key entered · Alt + ↑ / ↓ to move</small>')+btn(T('清空所有密钥','Clear all keys'),'clearKeys()','mini danger')+'</div>'
}
function searchIds(){
 let term=$('idFilter').value.trim().toLowerCase()
 let ids=(cache[provider]?.ids||[]).filter(x=>detailKey(provider,x).includes(term))
 $('candidates').innerHTML=ids.length?listOptions(ids):T('<option value="">未找到匹配项</option>','<option value="">No matches</option>')
 $('candidates').disabled=!ids.length
}
function host(p){if(client(p))return p+" CLI";return p==='Qwen'&&form.ws?form.ws+'.cn-beijing.maas.aliyuncs.com':hosts[p]}
function listOptions(ids,p=provider){
 ids=rankedIds(ids,p)
 return '<option value="">'+(ids.length?T('从 ','From ')+ids.length+T(' 个候选中选择',' models'):T('拉取后在此选择','Fetch models to select one'))+'</option>'+ids.map(id=>'<option value="'+esc(id)+'">'+esc(describe(p,id))+(ranks.used[p]?.includes(id)?' ✓':'')+'</option>').join('')
}
function feedback(){
 if(page!==4||!$('feedback'))return
 infoPanel()
 const p=provider,id=form.models[p],v=verified[p],c=cache[p],ok=v&&v.id===id&&v.key===form.keys[p]&&v.ws===(p==='Qwen'?form.ws:'')
 let msg=loading[p]||notes[p]||''
 if(c&&p==='WorkBuddy')msg+=T('仅检查到 CLI，未验证账户。','CLI found. Sign-in unverified. ')
 if(c&&p==='Codex')msg+=T('ChatGPT 已登录 · 客户端内置目录。','ChatGPT signed in · Bundled models. ')
 if(c)msg+=(msg?'　':'')+(c.ids.length?T('已列出 ','Listed ')+c.ids.length+T(' 个候选',' models')+(c.more?T('（首批）',' (first page)'):'')+(id&&!c.ids.includes(id)?T('，保留原 ID。','. Original ID kept.'):T('。','.')):T('未找到文本候选，请手填。','No text models found. Enter an ID manually.'))
 let last=client(p)&&record(p,id)?.receipt
 let status=ok?T('调用成功 · ','Test passed · ')+v.time:T('尚未验证当前配置','Not tested yet')
 let details=ok?modelReceipt(id,v.actual,v.evidence,v.usage):last?'<small>'+esc(T('上次成功记录 · ','Previous success · ')+new Date(last.date).toLocaleString(english?'en-US':'zh-CN'))+'</small>'+modelReceipt(id,last.actual,last.evidence,last.usage):''
 $('feedback').innerHTML='<small>'+esc(msg)+'</small><div class="'+(ok?'verified':'quiet')+'">'+esc(status)+'</div>'+details
 document.querySelectorAll('.panel .line').forEach(b=>b.disabled=!!loading[p])
}
// Read the current panel explicitly. Inside inline handlers "form" is an HTMLInputElement property.
function syncCredentials(){
 const field=$('secret')
 if(!field||page!==4||!form)return
 const key=field.value.trim()
 const ws=provider==='Qwen'&&$('ws')?$('ws').value.trim():form.ws
 if((form.keys[provider]||'')===key&&form.ws===ws)return
 form.keys[provider]=key
 form.ws=ws
 changed()
}
function changed(){
 const p=provider
 delete cache[p];delete notes[p];delete verified[p]
 $('dot'+p).hidden=!form.keys[p];$('hostname').textContent=host(p)
 $('idFilter').value='';$('idFilter').hidden=true;$('candidates').innerHTML=listOptions([]);$('candidates').disabled=true;feedback()
}
function modelInput(){form.models[provider]=$('modelId').value.trim();$('candidates').value='';;feedback()}
function chooseId(id){if(!id)return;$('modelId').value=id;modelInput();$('idFilter').value='';searchIds()}
async function clearKey(){
 if(busy)return notify(T("请先停止任务","Stop the task first"))
 const job=api('storeKeys',{[provider]:''})
 
 const p=provider;delete keys[p];delete form.keys[p];$('secret').value='';changed();await job;notify(T('已清除此密钥','Key cleared'))
}
async function clearKeys(){
 if(busy)return notify(T("请先停止任务","Stop the task first"))
 if(!confirm(T('删除本机保存的所有平台密钥？此操作无法撤销。','Delete all saved provider keys on this PC? This cannot be undone.')))return
 await api('forgetKeys');vaultError=false
 keys={};form.keys={};verified={};cache={};notes={};render();notify(T('已清空本机密钥','Saved keys cleared'))
}
async function pull(){await requestModel(false)}
async function probe(){
 syncCredentials()
 if(!client(provider)&&!form.keys[provider]||!form.models[provider])return notify(T('请先填写密钥和模型 ID','Enter an API key and model ID first.'))
 if(client(provider)){if(!confirm(provider+' / '+form.models[provider]+T(' 发送一次 OK 测试，将消耗客户端额度，可能计费。',' will send an OK test. Client quota or charges may apply.')+(provider==='Antigravity'?googleWarning():'')))return}else if(!confirm(T('向 ','Send to ')+host(provider)+T(' 发送 1 次文本请求？\n模型：','  — one text request?\nModel: ')+form.models[provider]+T('\n内容：Reply only OK.\n最多 256 个输出 token，可能计费，不会发送记忆或技能。','\nPrompt: Reply only OK.\nUp to 256 output tokens. Charges may apply. No memories or skills are sent.')))return
 await requestModel(true)
}
async function requestModel(test){
 syncCredentials()
 const p=provider,f=form,key=f.keys[p],model=f.models[p],workspace=p==='Qwen'?f.ws:''
 if(!client(p)&&!key)return notify(T('请先输入该平台的 API Key','Enter the provider API key first.'))
 if(loading[p])return
 const same=()=>form===f&&f.keys[p]===key&&(p!=='Qwen'||f.ws===workspace)
 loading[p]=test?T('正在验证文本调用…','Testing text request…'):T('正在查询模型目录…','Fetching models…');notes[p]='';if(test)delete verified[p];feedback()
 try{
  let a=await api(test?'ask':'catalog',{provider:p,key,workspace,model,approved:test,probe:test})
  if(!same())return
  if(!client(p))try{await api('storeKeys',{[p]:key});if(same())keys[p]=key}catch(e){notify(e.message)}
  if(!same())return
  if(test&&client(p)&&a.evidence){
   const k=regKey(p,model)
   registry[k]={...registry[k],receipt:{date:new Date().toISOString(),actual:a.model,evidence:a.evidence,usage:a.usage}}
   try{await persistRegistry()}catch{notify(T('本次记录未保存','Receipt not saved'))}
  }
  if(test){failedChecks.delete(regKey(p,model));markUsed(p,model);redrawSources();if(page===4&&provider===p&&cache[p])searchIds();verified[p]={id:model,actual:a.model,evidence:a.evidence,usage:a.usage,key,ws:workspace,time:new Date().toLocaleTimeString(english?'en-US':'zh-CN'),tokens:a.usage?.total_tokens}}
  else{
   cache[p]=a;await updateRegistry(p,a)
   if(a.ids.length===1&&!f.models[p])f.models[p]=a.ids[0]
   if(provider===p&&page===4){
    $('idFilter').value='';$('idFilter').hidden=!a.ids.length;$('modelId').value=f.models[p]||'';$('candidates').innerHTML=listOptions(a.ids);$('candidates').disabled=!a.ids.length;
   }
  }
 }catch(e){if(same()){if(test)failedChecks.add(regKey(p,model));notes[p]=e.message;if(!test&&cache[p])notes[p]+=T(' 显示上次结果。',' Showing previous results.')}}
 finally{delete loading[p];feedback()}
}
async function setModels(){
 if(busy)return notify(T('任务完成后再保存模型配置','Save models after the active task finishes'))
 syncCredentials()
 if(Object.keys(loading).length)return notify(T('请等待模型请求结束','Wait for the request to finish.'))
 const f=form
 if(Object.values(f.models).some(x=>x&&(/^sk-|^AIza/.test(x)||Object.values(f.keys).includes(x))))return notify(T('模型 ID 疑似包含密钥，请核对。','The model ID looks like a secret. Check it first.'))
 if(f.ws&&!/^[a-zA-Z0-9][a-zA-Z0-9-]{0,61}[a-zA-Z0-9]$/.test(f.ws))return notify(T('请检查百炼工作空间 ID','Check the workspace ID.'))
 let next={...state,models:{...f.models},workspace:f.ws}
 const snapshot={...f.keys};await api('storeKeys',snapshot);keys=snapshot
 const r=await api('save',next);state={...next,rev:r.rev};form=draftConfig()
 render();notify(T('设置已保存，密钥已在本机加密','Settings saved. Keys encrypted locally.'))
}
function rememberSuccess(p,a){
 if(form&&form.keys[p]!==keys[p])return
 verified[p]={id:state.models[p],actual:a.model,evidence:a.evidence,usage:a.usage,key:keys[p],ws:p==='Qwen'?state.workspace||'':'',time:new Date().toLocaleTimeString(english?'en-US':'zh-CN'),tokens:a.usage?.total_tokens}
}
function client(p){return p==='Codex'||p==='Antigravity'||p==='WorkBuddy'}
function googleWarning(){return T('\n请确认 agy 已用个人 Google 账户登录，未开启按量付费或额外消费。和弦无法核验 Google 的扣费来源。','\nConfirm a personal Google sign-in in agy with pay-as-you-go and extra spending off. ChordWeave cannot verify Google billing.')}
function clientPanel(p){
 if(p==='WorkBuddy')return '<div class="bar"><h2>WorkBuddy Code</h2>'+btn(T('检查 CLI','Check CLI'),'pull()','line')+'</div><div class="paper stack">'+T('实验性 · 需单独安装并登录官方 codebuddy 命令行。使用 default 跟随客户端，或手填 ID。可通过文本请求共享工具，计费及账户以客户端为准。','Experimental · Install and sign in to the official codebuddy CLI. Use default or enter an ID. Shared tools use text requests. Check client billing first.')+btn(T('让 AI 帮忙安装','Get AI setup help'),'installHelp()','link mini')+'</div>'
 const g=p==='Antigravity'
 return '<div class="bar"><h2>'+esc(providerNames[p])+'</h2>'+btn(T('检查并列出模型','Check & list models'),'pull()','line','refresh-cw')+'</div><div class="paper stack"><b>'+
 (g?T('实验性 · Antigravity CLI','Experimental · Antigravity CLI'):T('ChatGPT 订阅 · Codex CLI','ChatGPT plan · Codex CLI'))+'</b><small>'+
 (g?T('先在终端运行 agy 登录。需安装官方 agy.exe，可用 agy models 查看模型。','Install the official agy.exe and sign in with agy. Run agy models for model names.')+googleWarning():T('在终端运行 codex login 并选择 ChatGPT。内置目录仅供选择，实际权限以账户为准。','Run codex login and select ChatGPT. Bundled models may differ from account access.'))+
 '</small><small>'+T('使用本机客户端登录，失败时停止，不切换 API。','Uses local sign-in. Stops on failure without switching to API.')+'</small>'+btn(T('让 AI 帮忙安装','Get AI setup help'),'installHelp()','link mini')+'</div>'
}

function modelReceipt(id,actual,e,u,effort){
 const rows=[T('请求模型 ','Requested ')+id]
 if(effort&&e?.source!=='acp')rows.push(T('请求强度 · ','Requested effort · ')+effort+T('（未独立确认）',' (unconfirmed)'))
 if(e?.source==='acp'){rows.push('ACP · '+e.accepted+' · '+e.mode,T('会话配置已确认，最终后端型号未披露','Session confirmed. Final backend model undisclosed'))}else if(e?.provider==='Antigravity'){
  rows.push(T('Antigravity 会话模型 ','Antigravity session ')+(e.accepted||T('未披露','Undisclosed')))
  rows.push(actual?T('最终返回 ','Final response ')+actual:T('最终响应未披露模型 ID','Final model ID undisclosed'))
  if([e.accepted,actual].some(x=>x&&x!==id))rows.push(T('请核对模型名称与请求 ID 的差异','Check the difference from the requested ID'))
 }else if(e?.accepted){
  rows.push(T('Codex 会话模型 ','Codex session ')+e.accepted)
  rows.push(e.routes?.length?T('服务端改道 ','Service reroute ')+[e.accepted,...e.routes].join(' → '):T('未收到改道通知 · 后端版本未披露','No reroute reported · Backend version undisclosed'))
 }else rows.push(actual?T('平台返回 ','Returned ')+actual:T('未取得返回模型 ID','No returned model ID'))
 const usage=[]
 for(const [k,label] of [['input_tokens',T('输入','Input')],['output_tokens',T('输出','Output')],['total_tokens',T('合计','Total')]])if(Number.isFinite(u?.[k]))usage.push(label+' '+u[k].toLocaleString('en-US'))
 if(usage.length)rows.push(usage.join(' · ')+' tokens')
 if(Number.isFinite(u?.thinking_tokens))rows.push(T('输出中含思考用量 ','Thinking tokens included in output ')+u.thinking_tokens)
 return '<div class="receipt">'+rows.map(x=>'<div>'+esc(x)+'</div>').join('')+(e?.turnId?'<details><summary>'+T('查看本轮标识','Turn details')+'</summary>Thread · '+esc(e.threadId)+'<br>Turn · '+esc(e.turnId)+'</details>':'')+'</div>'
}
