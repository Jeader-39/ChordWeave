let bundled84={}
const knownLevels=['none','minimal','low','medium','high','xhigh','max','ultra','persistent']
function levels84(p,id){
 const advertised=(bundled84[id]&&p==='Codex'?bundled84[id]:record(p,id).info?.reasoning||'').toLowerCase().split(/[ ,/]+/).filter(x=>knownLevels.includes(x))
 if(p==='Antigravity'){
  const base=id.replace(/-(minimal|low|medium|high|xhigh|max|ultra|persistent)$/i,'')
  const variants=[...new Set([id,...(cache[p]?.ids||[]),...Object.keys(registry).filter(k=>k.startsWith(p+'|')).map(k=>k.slice(p.length+1))])]
  return knownLevels.filter(x=>variants.includes(base+'-'+x))
 }
 if(p==='Codex')return advertised.length?advertised:['low','medium','high','xhigh']
 if(p==='DeepSeek')return ['none',...(advertised.length?advertised.filter(x=>['low','high','max'].includes(x)):['low','high','max'])]
 if(p==='OpenAI')return advertised.length?advertised:['none','minimal','low','medium','high','xhigh','max']
 if(p==='Claude')return ['low','medium','high','xhigh','max']
 if(p==='Gemini')return /gemini-4/.test(id)?['low','medium','high',...(/hydrogen|neon/.test(id)?['xhigh']:[])]:['minimal','low','medium','high']
 return []
}
function effort84(value=''){
 const el=$('effort84');if(!el||!$('memberId'))return
 const p=editing.p,id=$('memberId').value.trim()||state.models[p]||''
 const levels=levels84(p,id)
 const names=T(['关闭','极低','低','中','高','极高','最高','超强','持续'],['Off','Minimal','Low','Medium','High','Extra high','Max','Ultra','Persistent'])
 el.innerHTML='<label>'+T('思考强度','Reasoning effort')+'<select id="effortLevel" '+(!levels.length?'disabled':'')+'><option value="">'+(p==='Antigravity'?T('跟随型号','Use model variant'):T('跟随客户端或平台默认','Client or provider default'))+'</option>'+levels.map(x=>'<option value="'+x+'" '+(x===value?'selected':'')+'>'+names[knownLevels.indexOf(x)]+(english?'':' · '+x)+'</option>').join('')+'</select></label><small>'+(!levels.length?T('此通道暂无可指定的档位。','No selectable levels for this connection.'):p==='Antigravity'?T('按已拉取的同系列型号切换。','Uses discovered model variants.'):T('可用档位取决于型号和账户。较高档位可能增加用时和费用。','Availability depends on the model and account. Higher effort can cost more.'))+'</small>'
}
function mountEffort(){
 const item=editing
 $('memberFields').insertAdjacentHTML('beforeend','<div id="effort84"></div>')
 $('slotList').addEventListener('change',()=>effort84())
 $('memberId').addEventListener('input',()=>effort84())
 effort84(item.effort)
 if(item.p==='Codex'&&!Object.keys(bundled84).length)api('codexLevels').then(rows=>{
  bundled84=rows
  if(editing===item&&item.p==='Codex'&&$('effortLevel'))effort84($('effortLevel').value||item.effort)
 }).catch(()=>{})
}
function effortLabel(m){return m.effort?' · '+m.effort:''}
function changedEffort(m,p,model){return m.p===p&&m.model===model?m.effort||'':''}
