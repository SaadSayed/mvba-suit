declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='IsAdmin' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD IsAdmin [bit] NOT NULL
			DEFAULT 0 WITH VALUES

	exec('
	update [dbo].[User]
		set IsAdmin = 1
		where LoginName in (
				''csheppard'',
				''wbinford'',
				''sshetty'',
				''aeridy''
			)
	')
end