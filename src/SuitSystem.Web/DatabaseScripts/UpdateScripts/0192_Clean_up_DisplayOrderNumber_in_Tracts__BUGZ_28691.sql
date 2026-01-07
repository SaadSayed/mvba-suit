

-- Clean up accounts that have the same display order number 

update t
set t.DisplayOrderNumber = q.newDisplayOrderNumber
from (  select Case_id, Id Tract_id, InActive, DisplayOrderNumber, 
			   ROW_NUMBER ( ) over ( partition by case_id order by case_id, Inactive, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from Tract
		where Case_id in ( select distinct Case_id
						   from Tract
						   group by Case_id, DisplayOrderNumber
						   having COUNT(*) > 1                   
						 )        
	) q
  join tract t
    on q.Tract_id = t.Id                    

-- Reorder accounts not sequential

update t
set DisplayOrderNumber = newDisplayOrderNumber
from (
select Case_id, Id Tract_id, InActive, DisplayOrderNumber, ROW_NUMBER ( ) 
    OVER ( PARTITION BY case_id order by case_id, Inactive, DisplayOrderNumber, Id ) newDisplayOrderNumber
from Tract 
) q
join Tract t
  on q.Tract_id = t.Id
where q.DisplayOrderNumber != q.newDisplayOrderNumber