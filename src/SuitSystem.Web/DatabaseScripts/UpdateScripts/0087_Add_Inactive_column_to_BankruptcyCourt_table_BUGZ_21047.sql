declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyCourt' and column_name='Inactive' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table BankruptcyCourt add
		[Inactive] [bit]  DEFAULT 0

	exec('update BankruptcyCourt set Inactive = 0')	
end