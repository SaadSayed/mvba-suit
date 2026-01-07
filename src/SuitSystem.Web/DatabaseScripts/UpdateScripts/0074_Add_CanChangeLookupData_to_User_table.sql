declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='CanChangeLookupData' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD CanChangeLookupData [bit] NOT NULL
			DEFAULT 0 WITH VALUES

	exec('
	update [dbo].[User]
		set CanChangeLookupData = 1
		where LoginName in (
				''aeridy'',
				''aeridy2'',

				''kcoats'',
				''wbinford'',
				''csheppard'',
				''sshetty'',

				''tanya''
			)
	')
end