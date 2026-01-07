IF not EXISTS (
	select * from BatchBatchPropertyAccount
	where id > 0
)

begin

select bbpa.Batch_id, bbpa.BatchPropertyAccount_id, row_number() over(order by Batch_id, BatchPropertyAccount_id ) as Id
from BatchBatchPropertyAccount bbpa
order by Batch_id, BatchPropertyAccount_id  

update a
  set a.Id = b.Id
from BatchBatchPropertyAccount a
  join ( select bbpa.Batch_id, bbpa.BatchPropertyAccount_id, row_number() over(order by Batch_id, BatchPropertyAccount_id ) as Id
		 from BatchBatchPropertyAccount bbpa ) b
  on a.Batch_id = b.Batch_id
  and a.BatchPropertyAccount_id = b.BatchPropertyAccount_id


select bbpa.Batch_id, bbpa.BatchPropertyAccount_id, Id
from BatchBatchPropertyAccount bbpa
order by Batch_id, BatchPropertyAccount_id  



select bbpa.Batch_id, bpa.AssessedName, row_number() over(partition by Batch_id order by bpa.AssessedName) as DisplayOrderNumber
from BatchBatchPropertyAccount bbpa
  join BatchPropertyAccount bpa
    on bbpa.BatchPropertyAccount_id = bpa.Id
order by bbpa.Batch_id, bpa.AssessedName    
  


update a
  set a.DisplayOrderNumber = b.DisplayOrderNumber
from BatchBatchPropertyAccount a
  join ( select bbpa.Batch_id, bbpa.BatchPropertyAccount_id, row_number() over(partition by Batch_id order by bpa.AssessedName) as DisplayOrderNumber
		 from BatchBatchPropertyAccount bbpa
		   join BatchPropertyAccount bpa
			 on bbpa.BatchPropertyAccount_id = bpa.Id ) b
    on a.Batch_id = b.Batch_id
    and a.BatchPropertyAccount_id = b.BatchPropertyAccount_id

select bbpa.Batch_id, bpa.AssessedName, DisplayOrderNumber
from BatchBatchPropertyAccount bbpa
  join BatchPropertyAccount bpa
    on bbpa.BatchPropertyAccount_id = bpa.Id
order by bbpa.Batch_id, bpa.AssessedName   
 
end
