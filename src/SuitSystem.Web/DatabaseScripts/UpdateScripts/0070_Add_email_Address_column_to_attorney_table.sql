declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Attorney' and column_name='EmailAddress' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table Attorney add
	EmailAddress [nvarchar](255) null
end