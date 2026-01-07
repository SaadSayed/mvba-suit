declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Newspaper' and column_name='Inactive' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Newspaper add
		[Inactive] [bit]  DEFAULT 0

	exec('update Newspaper set Inactive = 0')	
end