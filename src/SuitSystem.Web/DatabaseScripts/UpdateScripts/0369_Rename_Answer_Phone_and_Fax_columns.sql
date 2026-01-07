IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='Answer' and column_name='PhoneNumber'
)
begin

EXECUTE sp_rename N'dbo.Answer.PhoneNumber', N'AttorneyPhoneNumber', 'COLUMN' 
EXECUTE sp_rename N'dbo.Answer.PhoneExtension', N'AttorneyPhoneExtension', 'COLUMN' 
EXECUTE sp_rename N'dbo.Answer.FaxNumber', N'AttorneyFaxNumber', 'COLUMN' 
EXECUTE sp_rename N'dbo.Answer.FaxExtension', N'AttorneyFaxExtension', 'COLUMN' 

end
