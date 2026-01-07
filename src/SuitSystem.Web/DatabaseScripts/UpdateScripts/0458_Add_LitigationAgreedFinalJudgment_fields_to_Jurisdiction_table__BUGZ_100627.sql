declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='LitigationJudgmentVersion' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Jurisdiction]
			ADD LitigationARBName [nvarchar](255) NULL,
			    LitigationJudgmentVersion [int] NULL,
				LitigationPropertyTableVersion [int] null
end