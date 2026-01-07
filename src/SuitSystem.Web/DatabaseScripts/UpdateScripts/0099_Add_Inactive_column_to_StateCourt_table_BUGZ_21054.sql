declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='StateCourt' and column_name='Inactive' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table StateCourt add
		[Inactive] [bit]  DEFAULT 0

	exec('update StateCourt set Inactive = 0')	
end