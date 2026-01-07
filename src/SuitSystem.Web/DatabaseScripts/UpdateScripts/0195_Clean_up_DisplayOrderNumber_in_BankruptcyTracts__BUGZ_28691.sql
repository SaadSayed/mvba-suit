

-- Clean up accounts that have the same display order number 

update bt
set bt.DisplayOrderNumber = q.newDisplayOrderNumber
from (  select BankruptcyCase_id, Id BankruptcyTract_id, InActive, DisplayOrderNumber, 
			   ROW_NUMBER ( ) over ( partition by BankruptcyCase_id order by BankruptcyCase_id, Inactive, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from BankruptcyTract
		where BankruptcyCase_id in ( select distinct BankruptcyCase_id
									 from BankruptcyTract
									 group by BankruptcyCase_id, DisplayOrderNumber
									 having COUNT(*) > 1                   
									)        
	) q
  join BankruptcyTract bt
    on q.BankruptcyTract_id = bt.Id

-- Reorder accounts not sequential

update bt
set bt.DisplayOrderNumber = q.newDisplayOrderNumber
from ( select BankruptcyCase_id, Id BankruptcyTract_id, InActive, DisplayOrderNumber, ROW_NUMBER ( ) 
			  over ( partition by BankruptcyCase_id order by BankruptcyCase_id, Inactive, DisplayOrderNumber, Id ) newDisplayOrderNumber
		from BankruptcyTract 
	  ) q
  join BankruptcyTract bt
    on q.BankruptcyTract_id = bt.Id
where q.DisplayOrderNumber != q.newDisplayOrderNumber