declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='LitigationClientAcronym' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Jurisdiction]
			ADD LitigationClientAcronym [nvarchar](255) NULL
end