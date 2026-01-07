

-- Clean up accounts that have the same display order number 

update p
set p.DisplayOrderNumber = q.newDisplayOrderNumber
from (  select Case_id, Id Party_id, InActive, DisplayOrderNumber, 
			   ROW_NUMBER ( ) over ( partition by Case_id order by Case_id, Inactive, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from Party
		where Case_id in ( select distinct Case_id
						   from Party
						   group by Case_id, DisplayOrderNumber
						   having COUNT(*) > 1                   
						 )        
	) q
  join Party p
    on q.Party_id = p.Id

-- Reorder accounts not sequential

update p
set p.DisplayOrderNumber = q.newDisplayOrderNumber
from ( select Case_id, Id Party_id, InActive, DisplayOrderNumber, ROW_NUMBER ( ) 
			  over ( partition by Case_id order by Case_id, Inactive, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from Party
	  ) q
  join Party p
    on q.Party_id = p.Id
where q.DisplayOrderNumber != q.newDisplayOrderNumber