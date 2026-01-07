IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='CommonDefendant' and column_name='MailingAddressCountryType'
)
begin

ALTER TABLE dbo.CommonDefendant ADD
	MailingAddressCountryType nvarchar(50) NULL,
	MailingAddressCountryName nvarchar(252) NULL,
	MailingAddressPostalCode nvarchar(50) NULL,
	ServiceAddressCountryType nvarchar(50) NULL,
	ServiceAddressCountryName nvarchar(252) NULL,
	ServiceAddressPostalCode nvarchar(50) NULL;

	exec('
	update CommonDefendant set MailingAddressCountryType = ''us'' where MailingAddressCountryType is null and MailingAddressStreet is not null
	')

	exec('
	update CommonDefendant set ServiceAddressCountryType = ''us'' where ServiceAddressCountryType is null and ServiceAddressStreet is not null
	')

end
