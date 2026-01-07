declare @numRows int

select @numRows = COUNT(*)
from BankruptcyCase bc
where bc.SigningAttorney_id != (select Id from Attorney where Name = 'Julie Parsons')
  
-- print @numRows  

if (@numRows != 0)
begin
  
	-- make Julie Parsons the signing attorney for all bankruptcy cases
	exec('update BankruptcyCase
	      set SigningAttorney_id = (select Id from Attorney where Name = ''Julie Parsons'')
		  where Id in ( select bc.Id
		                from BankruptcyCase bc
						where bc.SigningAttorney_id != (select Id from Attorney where Name = ''Julie Parsons'')
					  )'
	    )
end