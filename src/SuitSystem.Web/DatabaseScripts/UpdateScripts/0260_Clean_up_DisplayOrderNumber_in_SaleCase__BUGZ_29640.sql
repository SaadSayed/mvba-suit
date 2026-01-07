-- Clean up accounts that have the same display order number 

update sc
set sc.DisplayOrderNumber = q.newDisplayOrderNumber
from (  select Sale_id, Id SaleCase_id, DisplayOrderNumber, 
			   ROW_NUMBER ( ) over ( partition by Sale_id order by Sale_id, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from SaleCase
		where Sale_id in ( select distinct Sale_id
							  from SaleCase
							  group by Sale_id, DisplayOrderNumber
							  having COUNT(*) > 1
							 )        
	) q
  join SaleCase sc
    on q.SaleCase_id = sc.Id

-- Reorder accounts not sequential

update sc
set sc.DisplayOrderNumber = q.newDisplayOrderNumber
from ( select Sale_id, Id SaleCase_id, DisplayOrderNumber, ROW_NUMBER ( ) 
			  over ( partition by Sale_id order by Sale_id, DisplayOrderNumber, Id ) newDisplayOrderNumber
	   from SaleCase
	  ) q
  join SaleCase sc
    on q.SaleCase_id = sc.Id
where q.DisplayOrderNumber != q.newDisplayOrderNumber

