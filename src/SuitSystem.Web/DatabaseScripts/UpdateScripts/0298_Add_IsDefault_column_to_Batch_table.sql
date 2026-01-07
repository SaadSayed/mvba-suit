

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Batch' and column_name='IsDefault' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table Batch add
	IsDefault [bit] Default 0 Not Null
end
