declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='TractPropertyAccount' and column_name='DataloadYearsDue' )
  
-- print @numRows  

if (@numRows = 1)
begin
  
	ALTER TABLE dbo.TractPropertyAccount DROP COLUMN 
		DataloadYearsDue
end