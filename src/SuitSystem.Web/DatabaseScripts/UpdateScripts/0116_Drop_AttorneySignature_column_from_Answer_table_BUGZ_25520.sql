declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Answer' and column_name='AttorneySignature' )
  
-- print @numRows  

if (@numRows = 1)
begin
  
	ALTER TABLE dbo.Answer
		DROP COLUMN AttorneySignature
end