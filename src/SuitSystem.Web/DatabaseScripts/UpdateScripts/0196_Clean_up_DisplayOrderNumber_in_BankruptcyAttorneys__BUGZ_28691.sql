

-- Clean up accounts that have the same display order number 

update ba
set ba.DisplayOrderNumber = q.newDisplayOrderNumber
from (  select BankruptcyCase_id, Id BankruptcyAttorney_id, InActive, DisplayOrderNumber, 
			   ROW_NUMBER ( ) over ( partition by BankruptcyCase_id order by BankruptcyCase_id, Inactive, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from BankruptcyAttorney
		where BankruptcyCase_id in ( select distinct BankruptcyCase_id
									 from BankruptcyAttorney
									 group by BankruptcyCase_id, DisplayOrderNumber
									 having COUNT(*) > 1                   
									)        
	) q
  join BankruptcyAttorney ba
    on q.BankruptcyAttorney_id = ba.Id

-- Reorder accounts not sequential

update ba
set ba.DisplayOrderNumber = q.newDisplayOrderNumber
from ( select BankruptcyCase_id, Id BankruptcyAttorney_id, InActive, DisplayOrderNumber, ROW_NUMBER ( ) 
			  over ( partition by BankruptcyCase_id order by BankruptcyCase_id, Inactive, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from BankruptcyAttorney 
	  ) q
  join BankruptcyAttorney ba
    on q.BankruptcyAttorney_id = ba.Id
where q.DisplayOrderNumber != q.newDisplayOrderNumber