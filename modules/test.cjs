const assert = require('node:assert/strict')
const { countMemberStates } = require('./status.js')
const { skipFolderEntry } = require('./pathFilter.js')
assert.deepEqual(countMemberStates(['running','pending','waiting','completed','failed','idle','stopped']),
 {working:3,done:1,failed:1,idle:1,stopped:1})
for(const path of ['folder/.env','../doc.txt','nested/id_rsa','dir\\x.dpapi'])assert.equal(skipFolderEntry(path),true)
assert.equal(skipFolderEntry('示例/notes.md'),false)
console.log('Public JS modules PASS')
