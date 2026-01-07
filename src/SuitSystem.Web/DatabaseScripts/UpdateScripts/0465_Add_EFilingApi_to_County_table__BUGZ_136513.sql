declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='County' and column_name='EFilingApi' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[County]
			ADD EFilingApi [nvarchar](50) NOT NULL DEFAULT 'efiletexas'
end