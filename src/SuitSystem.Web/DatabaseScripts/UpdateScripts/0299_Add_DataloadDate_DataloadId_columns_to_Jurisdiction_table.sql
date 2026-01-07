

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='DataLoadFileName' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table Jurisdiction add
	DataLoadFileName nvarchar(255) Null,
	DataLoadId int Null
end
