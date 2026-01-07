

delete
from CaseEvent
where Case_id = 50350322
  and Event = 'suitremoved'
  and CreatedBy_id = 7154

delete
from Statistic
where Case_id = 50350322
  and CaseEventType = 'suitremoved'
  and Operator_id = 7154
