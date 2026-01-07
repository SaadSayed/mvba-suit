declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='CanDeleteFile' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD CanDeleteFile [bit] NOT NULL
			DEFAULT 0 WITH VALUES

	exec('
	update [dbo].[User]
		set CanDeleteFile = 1
		where LoginName in (
				''aeridy'',
				''aeridy2'',
				''kcoats'',
				''wbinford'',
				''csheppard'',
				''sshetty''
			)
	')
end