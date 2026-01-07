declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='CanImportHolds' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD CanImportHolds [bit] NOT NULL
			DEFAULT 0 WITH VALUES

	exec('
	update [dbo].[User]
		set CanImportHolds = 1
		where LoginName in (
				''dgraves''
			)
	')
end