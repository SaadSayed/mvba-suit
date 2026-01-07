declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='IsLitigationLegalAssistant' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD IsLitigationLegalAssistant [bit] NOT NULL DEFAULT 0 WITH VALUES
	exec('update [User] set IsLitigationLegalAssistant = 1 where LastName = ''cain''')
end