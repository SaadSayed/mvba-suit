declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='CanManageDataloads' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD CanManageDataloads [bit] NOT NULL
			DEFAULT 0 WITH VALUES

	exec('
	update [dbo].[User]
		set CanManageDataloads = 1
		where LoginName in (
				''cindy''
			)
	')
end