
IF EXISTS (
	select * from information_schema.columns
	where table_name = 'Jurisdiction' and
	COLUMN_NAME = 'DefaultLetterPhoneNumber'
)
begin

	exec sp_rename 'Jurisdiction.DefaultLetterPhoneNumber', 'DefaultLetterPhoneNumberType', 'COLUMN'
	exec sp_rename 'Jurisdiction.DefaultLetterAddress', 'DefaultLetterheadAddressType', 'COLUMN'

	alter table Jurisdiction
	alter column DefaultLetterPhoneNumberType nvarchar(50)
             
	alter table Jurisdiction
	alter column DefaultLetterheadAddressType nvarchar(50)

end


