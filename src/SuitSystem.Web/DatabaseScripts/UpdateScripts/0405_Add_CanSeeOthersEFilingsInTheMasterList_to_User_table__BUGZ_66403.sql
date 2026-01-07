declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='CanSeeOthersEFilingsInTheMasterList' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD CanSeeOthersEFilingsInTheMasterList [bit] NOT NULL
			DEFAULT 0 WITH VALUES

	exec('
	update [dbo].[User]
		set CanSeeOthersEFilingsInTheMasterList = 1
		where LoginName in (
				''tanya'',
				''kcox''
			)
	')
end