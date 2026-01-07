IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='Party' and column_name='PhoneNumber'
)
begin

EXECUTE sp_rename N'dbo.Party.PhoneNumber', N'ExternalAttorneyPhoneNumber', 'COLUMN' 
EXECUTE sp_rename N'dbo.Party.PhoneExtension', N'ExternalAttorneyPhoneExtension', 'COLUMN' 
EXECUTE sp_rename N'dbo.Party.FaxNumber', N'ExternalAttorneyFaxNumber', 'COLUMN' 
EXECUTE sp_rename N'dbo.Party.FaxExtension', N'ExternalAttorneyFaxExtension', 'COLUMN' 

end
