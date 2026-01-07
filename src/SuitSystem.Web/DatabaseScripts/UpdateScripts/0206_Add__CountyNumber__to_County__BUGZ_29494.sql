declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='County' and column_name='CountyNumber' )
  
if (@numRows = 0)
begin
  
	alter table [County] add
		CountyNumber int null;
end