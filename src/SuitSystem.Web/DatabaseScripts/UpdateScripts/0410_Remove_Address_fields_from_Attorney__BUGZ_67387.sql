

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Attorney' and column_name='Street' )
  
-- print @numRows  

if (@numRows > 0)
begin  
ALTER TABLE dbo.Attorney
	DROP COLUMN FirmName, CareOf, Street, City, State, ZipCode, ZipPlus
end