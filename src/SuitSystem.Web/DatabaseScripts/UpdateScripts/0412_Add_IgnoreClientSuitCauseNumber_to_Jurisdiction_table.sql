declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='IgnoreClientSuitCauseNumber' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Jurisdiction]
			ADD IgnoreClientSuitCauseNumber [bit] NOT NULL
			DEFAULT 0 WITH VALUES	

	exec('update Jurisdiction set IgnoreClientSuitCauseNumber =1 where JurisdictionCode = ''L019C2''')
end