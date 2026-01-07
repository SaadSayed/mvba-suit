IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasCaseFilingEnvelope' and column_name='DateCancelled'
)
begin

	ALTER TABLE dbo.EFileTexasCaseFilingEnvelope ADD
		DateCancelled datetime NULL

end
