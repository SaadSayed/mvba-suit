

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Attorney' and column_name='Gender' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table Attorney add
	Gender nvarchar(10) Default 'male' Not Null  
end