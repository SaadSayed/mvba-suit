-- Clean up accounts that have the same display order number 

update ws
set ws.DisplayOrderNumber = q.newDisplayOrderNumber
from (  select Owner_id, Id WorkingSet_id, DisplayOrderNumber, 
			   ROW_NUMBER ( ) over ( partition by Owner_id order by Owner_id, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from WorkingSet
		where Owner_id in ( select distinct Owner_id
							  from WorkingSet
							  group by Owner_id, DisplayOrderNumber
							  having COUNT(*) > 1
							 )        
	) q
  join WorkingSet ws
    on q.WorkingSet_id = ws.Id

-- Reorder accounts not sequential

update ws
set ws.DisplayOrderNumber = q.newDisplayOrderNumber
from ( select Owner_id, Id WorkingSet_id, DisplayOrderNumber, ROW_NUMBER ( ) 
			  over ( partition by Owner_id order by Owner_id, DisplayOrderNumber, Id ) newDisplayOrderNumber
	   from WorkingSet
	  ) q
  join WorkingSet ws
    on q.WorkingSet_id = ws.Id
where q.DisplayOrderNumber != q.newDisplayOrderNumber