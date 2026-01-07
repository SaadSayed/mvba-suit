-- Clean up accounts that have the same display order number 

update bbpa
set bbpa.DisplayOrderNumber = q.newDisplayOrderNumber
from (  select Batch_id, Id BatchBatchPropertyAccount_id, DisplayOrderNumber, 
			   ROW_NUMBER ( ) over ( partition by Batch_id order by Batch_id, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from BatchBatchPropertyAccount
		where Batch_id in ( select distinct Batch_id
							  from BatchBatchPropertyAccount
							  group by Batch_id, DisplayOrderNumber
							  having COUNT(*) > 1
							 )        
	) q
  join BatchBatchPropertyAccount bbpa
    on q.BatchBatchPropertyAccount_id = bbpa.Id

-- Reorder accounts not sequential

update bbpa
set bbpa.DisplayOrderNumber = q.newDisplayOrderNumber
from ( select Batch_id, Id BatchBatchPropertyAccount_id, DisplayOrderNumber, ROW_NUMBER ( ) 
			  over ( partition by Batch_id order by Batch_id, DisplayOrderNumber, Id ) newDisplayOrderNumber
	   from BatchBatchPropertyAccount
	  ) q
  join BatchBatchPropertyAccount bbpa
    on q.BatchBatchPropertyAccount_id = bbpa.Id
where q.DisplayOrderNumber != q.newDisplayOrderNumber

