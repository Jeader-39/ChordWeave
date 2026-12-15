// SPDX-License-Identifier: MIT
function skipFolderEntry(name){
 return name.split(/[\\/]/).some(s=>s==='..'||/^(?:\.|node_modules$|__pycache__$|id_rsa$|id_ed25519$|credentials$|secrets?(?:\.|$)|.*\.(?:key|pem|pfx|p12|dpapi|exe|cmd|bat|scr|lnk|msi|dll)$)/i.test(s))
}
if(typeof module !== 'undefined')module.exports={skipFolderEntry}
