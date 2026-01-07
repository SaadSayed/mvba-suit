declare @numRows int

select @numRows = COUNT(*)
from BankruptcyCase bc
  join BankruptcyCourt c on bc.Court_id = c.Id
where c.State = 'tx' and c.District = 'Southern'
  and bc.SigningAttorney_id != (select Id from Attorney where Name = 'Tara LeDay')
  
-- print @numRows  

if (@numRows != 0)
begin
  
	-- make Tara LeDay default for all but Southern District of Texas
	exec('update BankruptcyCase
	      set SigningAttorney_id = (select Id from Attorney where Name = ''Tara LeDay'')
		  where Id in ( select bc.Id
		                from BankruptcyCase bc
						  join BankruptcyCourt c on bc.Court_id = c.Id
						where c.State = ''tx''
						  and c.District = ''Southern''
						  and bc.SigningAttorney_id != (select Id from Attorney where Name = ''Tara LeDay'')
					  )'
	    )
end