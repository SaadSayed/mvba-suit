declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Party' and column_name='ExternalAttorneySignature' )
  
-- print @numRows  

if (@numRows = 1)
begin
  
	ALTER TABLE dbo.Party
		DROP COLUMN ExternalAttorneySignature
end