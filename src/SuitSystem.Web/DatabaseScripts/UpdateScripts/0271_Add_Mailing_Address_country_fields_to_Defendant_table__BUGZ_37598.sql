IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Defendant' and column_name='MailingAddressCountryType'
)
begin

ALTER TABLE dbo.Defendant ADD
	MailingAddressCountryType nvarchar(50) NULL,
	MailingAddressCountryName nvarchar(252) NULL,
	MailingAddressPostalCode nvarchar(50) NULL;

	exec('
	update Defendant set MailingAddressCountryType = ''us'' where MailingAddressCountryType is null
	')

	exec('
update Defendant
set MailingAddressCountryType = ''nl'',
    MailingAddressCountryName = ''Netherlands'',
    MailingAddressPostalCode = ''1634 EE'',
    MailingAddressStreet = ''T vld Meerstraat 29'',
    MailingAddressCity = ''Scharwoude''
where ID = 7665668 	
	')

	exec('
update Defendant
set MailingAddressCountryType = ''ca'',
    MailingAddressCountryName = ''Canada'',
    MailingAddressPostalCode = ''BOT1LO'',
    MailingAddressState = ''ca-ns'',
    MailingAddressCity = ''Lockport''
where ID = 16912896  	
	')

end
