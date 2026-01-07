

-- Clean up accounts that have the same display order number 

update d
set d.DisplayOrderNumber = q.newDisplayOrderNumber
from (  select Case_id, Id Defendant_id, InActive, DisplayOrderNumber, 
			   ROW_NUMBER ( ) over ( partition by case_id order by case_id, Inactive, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from Defendant
		where Case_id in ( select distinct Case_id
						   from Defendant
						   group by Case_id, DisplayOrderNumber
						   having COUNT(*) > 1
						 )        
	) q
  join Defendant d
    on q.Defendant_id = d.Id

-- Reorder accounts not sequential

update d
set DisplayOrderNumber = newDisplayOrderNumber
from (  select Case_id, Id Defendant_id, InActive, DisplayOrderNumber, ROW_NUMBER ( ) 
			OVER ( PARTITION BY case_id order by case_id, Inactive, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from Defendant
) q
join Defendant d
  on q.Defendant_id = d.Id
where q.DisplayOrderNumber != q.newDisplayOrderNumber