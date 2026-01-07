declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='IgnoreClientBankruptcyCodes' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].Jurisdiction
			ADD IgnoreClientBankruptcyCodes [bit] NOT NULL DEFAULT 0 WITH VALUES
end