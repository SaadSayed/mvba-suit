declare @numRows int

select @numRows = COUNT(*)
from BankruptcyCase bc
where bc.SigningAttorney_id != (select Id from Attorney where Name = 'Lee Gordon')
  
-- print @numRows  

if (@numRows != 0)
begin
  
	-- make Lee Gordon the signing attorney for all bankruptcy cases
	exec('update BankruptcyCase
	      set SigningAttorney_id = (select Id from Attorney where Name = ''Lee Gordon'')
		  where Id in ( select bc.Id
		                from BankruptcyCase bc
						where bc.SigningAttorney_id != (select Id from Attorney where Name = ''Lee Gordon'')
					  )'
	    )
end