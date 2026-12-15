const bridge=new Map()
let seq=0
window.chrome.webview.addEventListener('message',({data})=>{
 let cb=bridge.get(data.id)
 if(!cb)return
 if(data.progress){cb.progress?.(data.progress);return}
 bridge.delete(data.id)
 if(data.value?.failure)cb.reject(Object.assign(Error(data.value.failure),{usage:data.value.usage,reason:data.value.reason,partial:data.value.partial,continued:data.value.continued}));else if(data.error)cb.reject(Error(data.error));else cb.resolve(data.value)
})
function api(path,data={},progress){
 return new Promise((resolve,reject)=>{
  let id=++seq
  bridge.set(id,{resolve,reject,progress})
  window.chrome.webview.postMessage({id,path,data})
 })
}


