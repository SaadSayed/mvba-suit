declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Clerk' and column_name='Inactive' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Clerk add
		[Inactive] [bit]  DEFAULT 0

	exec('update Clerk set Inactive = 0')	
end