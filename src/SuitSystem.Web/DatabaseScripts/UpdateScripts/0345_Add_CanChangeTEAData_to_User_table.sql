declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='CanChangeTEAData' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD CanChangeTEAData [bit] NOT NULL
			DEFAULT 0 WITH VALUES

	exec('
	update [dbo].[User]
		set CanChangeTEAData = 1
		where LoginName in (
				''michelle'',
				''lvaughn'',
				''diana'',
				''bryant'',
				''ccraigen''
			)
	')
end