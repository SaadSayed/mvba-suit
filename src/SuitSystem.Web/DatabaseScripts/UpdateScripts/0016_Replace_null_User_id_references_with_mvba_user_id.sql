update CaseEvent
set
CreatedBy_id = (select id from [user] where LoginName = 'MVBA')
where CreatedBy_id is null

update Statistic
set
Operator_id = (select id from [user] where LoginName = 'MVBA')
where Operator_id is null

