declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Party' and column_name='InterventionDate' )
  
-- print @numRows  

if (@numRows > 0)
begin

	update p
	  set InterventionWasFiled = 1
	from [Case] c
	  join Party p
	    on c.Id = p.Case_id
	join NonMvbaClientTract nmct
	  on p.Id = nmct.Party_id
	where c.SuitType = 'suit'

end