declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasDocumentFiling' and column_name='FilingGuid' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[EFileTexasDocumentFiling]
			ADD FilingGuid [nvarchar](50) 

end

