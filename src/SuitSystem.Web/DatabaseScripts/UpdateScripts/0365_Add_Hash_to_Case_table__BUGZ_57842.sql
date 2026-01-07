declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Case' and column_name='Hash' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[case]
			ADD Hash [int] NOT NULL
			DEFAULT 0 WITH VALUES
end