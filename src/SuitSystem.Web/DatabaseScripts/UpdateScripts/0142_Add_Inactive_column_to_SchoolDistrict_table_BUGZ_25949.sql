
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='SchoolDistrict' and column_name='Inactive' )
  
if (@numRows = 0)
begin
  
	alter table SchoolDistrict add
		[Inactive] [bit]  DEFAULT 0

	exec('update SchoolDistrict set Inactive = 0')	
end
