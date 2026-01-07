declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Subjurisdiction' and column_name='Active' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Subjurisdiction add
		[Active] [bit]  DEFAULT 1

	exec('update Subjurisdiction set Active = 1')	
end