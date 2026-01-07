declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='LawOfficer' and column_name='Inactive' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table LawOfficer add
		[Inactive] [bit]  DEFAULT 0

	exec('update LawOfficer set Inactive = 0')	
end