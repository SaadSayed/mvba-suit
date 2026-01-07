

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='WorkingSet' and column_name='DisplayOrderNumber' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table WorkingSet add
	DisplayOrderNumber int null
end
