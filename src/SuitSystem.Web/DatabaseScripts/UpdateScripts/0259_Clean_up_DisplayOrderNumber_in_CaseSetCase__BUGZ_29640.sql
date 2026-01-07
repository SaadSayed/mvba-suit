-- Clean up accounts that have the same display order number 

update csc
set csc.DisplayOrderNumber = q.newDisplayOrderNumber
from (  select CaseSet_id, Id CaseSetCase_id, DisplayOrderNumber, 
			   ROW_NUMBER ( ) over ( partition by CaseSet_id order by CaseSet_id, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from CaseSetCase
		where CaseSet_id in ( select distinct CaseSet_id
							  from CaseSetCase
							  group by CaseSet_id, DisplayOrderNumber
							  having COUNT(*) > 1
							 )        
	) q
  join CaseSetCase csc
    on q.CaseSetCase_id = csc.Id

-- Reorder accounts not sequential

update csc
set csc.DisplayOrderNumber = q.newDisplayOrderNumber
from ( select CaseSet_id, Id CaseSetCase_id, DisplayOrderNumber, ROW_NUMBER ( ) 
			  over ( partition by CaseSet_id order by CaseSet_id, DisplayOrderNumber, Id ) newDisplayOrderNumber
	   from CaseSetCase
	  ) q
  join CaseSetCase csc
    on q.CaseSetCase_id = csc.Id
where q.DisplayOrderNumber != q.newDisplayOrderNumber

