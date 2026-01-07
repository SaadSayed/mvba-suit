declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasDocument' and column_name='Description' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].EFileTexasDocument
			ADD [Description]  nvarchar(255) NULL
end