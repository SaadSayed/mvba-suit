declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='LitigationClientName' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Jurisdiction]
			ADD IsTaxCollectionJurisdiction [bit] NOT NULL DEFAULT 1 WITH VALUES,
			    IsLitigationJurisdiction [bit] NOT NULL DEFAULT 0 WITH VALUES,
			    LitigationClientName [nvarchar](255) NULL,
			    LitigationOfficerName [nvarchar](255) NULL,
				AppraisalOfficerTitle [nvarchar](255) null,
				AppraisalOfficerCourtesyTitle [nvarchar](255) null,
				AppraisalOfficerName [nvarchar](255) null,
				AppraisalOfficerSurname [nvarchar](255) null,
				AppraisalLitigationContractDate nvarchar(255) NULL,
				EntityType nvarchar(50) NULL
	exec('update Jurisdiction set EntityType = ''tax-office''')
end