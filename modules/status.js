// SPDX-License-Identifier: MIT
// Adapted from T3 Code, packages/client-runtime/src/state/subagentDisplay.ts
// Copyright (c) 2026 T3 Tools Inc. See T3-LICENSE.txt.
// Return counts so hosts can localize the labels and choose their presentation.
function countMemberStates(statuses) {
  const counts = { working: 0, done: 0, failed: 0, stopped: 0, idle: 0 }
  for (const status of statuses) {
    if (status === 'pending' || status === 'running' || status === 'waiting') counts.working++
    else if (status === 'completed') counts.done++
    else if (status === 'failed') counts.failed++
    else if (status === 'idle') counts.idle++
    else counts.stopped++
  }
  return counts
}
if (typeof module !== 'undefined') module.exports = { countMemberStates }
