declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='MassMailInstructions' )
  
-- print @numRows  

if (@numRows = 1)
begin
	ALTER TABLE dbo.Jurisdiction
		DROP COLUMN MassMailInstructions
end