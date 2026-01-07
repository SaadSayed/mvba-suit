declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Defendant' and column_name='ServiceEmail' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Defendant]
			ADD ServiceEmail nvarchar(255) NULL
end