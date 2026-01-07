
-- One time update of data in the CaseSet table causing users to 
-- not be able to access their working sets. Need to investigate
-- the underlying problem further.

select w.*
from WorkingSet w
  left join CaseSet c
    on w.ReferenceId = c.Id
where WorkingSetType = 'normal'
  and c.Id is null


insert into CaseSet
select w.ReferenceId Id
from WorkingSet w
  left join CaseSet c
    on w.ReferenceId = c.Id
where WorkingSetType = 'normal'
  and c.Id is null
  
