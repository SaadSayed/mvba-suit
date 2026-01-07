IF not EXISTS (
	select * from WorkingSetCase
	where id > 0
)

begin

select wsc.WorkingSet_id, wsc.Case_id, row_number() over(order by WorkingSet_id, Case_id ) as Id
from WorkingSetCase wsc
order by WorkingSet_id, Case_id  

update a
  set a.Id = b.Id
from WorkingSetCase a
  join ( select wsc.WorkingSet_id, wsc.Case_id, row_number() over(order by WorkingSet_id, Case_id ) as Id
		 from WorkingSetCase wsc ) b
  on a.WorkingSet_id = b.WorkingSet_id
  and a.Case_id = b.Case_id


select wsc.WorkingSet_id, wsc.Case_id, Id
from WorkingSetCase wsc
order by WorkingSet_id, Case_id  



select wsc.WorkingSet_id, cs.ControlNumber, row_number() over(partition by WorkingSet_id order by cs.ControlNumber) as DisplayOrderNumber
from WorkingSetCase wsc
  join [Case] cs
    on wsc.Case_id = cs.Id
order by wsc.WorkingSet_id, cs.ControlNumber    
  


update a
  set a.DisplayOrderNumber = b.DisplayOrderNumber
from WorkingSetCase a
  join ( select wsc.WorkingSet_id, wsc.Case_id, row_number() over(partition by WorkingSet_id order by cs.ControlNumber) as DisplayOrderNumber
		 from WorkingSetCase wsc
		   join [Case] cs
			 on wsc.Case_id = cs.Id ) b
    on a.WorkingSet_id = b.WorkingSet_id
    and a.Case_id = b.Case_id

select wsc.WorkingSet_id, cs.ControlNumber, DisplayOrderNumber
from WorkingSetCase wsc
  join [Case] cs
    on wsc.Case_id = cs.Id
order by wsc.WorkingSet_id, cs.ControlNumber   
 
end