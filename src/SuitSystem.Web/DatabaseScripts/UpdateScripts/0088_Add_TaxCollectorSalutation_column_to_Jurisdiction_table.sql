
IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Jurisdiction' and column_name='TaxCollectorCourtesyTitle'
)
begin
	ALTER TABLE dbo.Jurisdiction ADD
		TaxCollectorCourtesyTitle [nvarchar](255) null,
		TaxCollectorSurname [nvarchar](255) null
		
end		
