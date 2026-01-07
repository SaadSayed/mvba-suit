declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='LegalAssistant' and column_name='Alias' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[LegalAssistant] ADD
		Alias nvarchar(255) NULL
end