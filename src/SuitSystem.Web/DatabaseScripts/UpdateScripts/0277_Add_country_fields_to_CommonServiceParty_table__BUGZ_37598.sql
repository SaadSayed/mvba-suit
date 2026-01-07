IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='CommonServiceParty' and column_name='ServiceAddressCountryType'
)
begin

ALTER TABLE dbo.CommonServiceParty ADD
	ServiceAddressCountryType nvarchar(50) NULL,
	ServiceAddressCountryName nvarchar(252) NULL,
	ServiceAddressPostalCode nvarchar(50) NULL;

	exec('
	update CommonServiceParty set ServiceAddressCountryType = ''us'' where ServiceAddressCountryType is null and ServiceAddressStreet is not null
	')

end