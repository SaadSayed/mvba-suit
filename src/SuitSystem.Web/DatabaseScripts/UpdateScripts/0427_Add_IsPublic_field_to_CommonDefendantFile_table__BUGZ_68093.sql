declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='CommonDefendantFile' and column_name='IsPublic' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[CommonDefendantFile]
			ADD IsPublic bit NOT NULL
			DEFAULT 0 WITH VALUES
end