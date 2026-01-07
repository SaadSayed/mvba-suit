declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasCaseFilingEnvelope' and column_name='CaseTrackingGuid' )
  
if (@numRows = 1)
begin
  
	ALTER TABLE dbo.EFileTexasCaseFilingEnvelope
		DROP COLUMN CaseTrackingGuid
end
