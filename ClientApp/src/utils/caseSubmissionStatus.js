// Presentation only: a submitted later version is a resubmission, not a new server state.
export const caseSubmissionState=item=>item?.status==='submitted'&&item.version>1?'resubmitted':item?.status||'missing'
export const caseSubmissionLabel=item=>({submitted:'已繳交 · 待審閱',resubmitted:'重新繳交 · 待審閱',returned:'已退回',accepted:'已確認完成',missing:'未交'}[caseSubmissionState(item)]||item?.status||'未交')
