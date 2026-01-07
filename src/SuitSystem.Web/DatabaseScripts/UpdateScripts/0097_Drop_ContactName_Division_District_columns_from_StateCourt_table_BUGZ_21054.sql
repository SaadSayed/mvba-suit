declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='StateCourt' and column_name='ContactName' )
  
-- print @numRows  

if (@numRows = 1)
begin
  
	ALTER TABLE dbo.StateCourt
		DROP COLUMN ContactName, Division, District
end