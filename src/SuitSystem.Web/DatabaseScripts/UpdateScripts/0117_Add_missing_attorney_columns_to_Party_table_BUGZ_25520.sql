IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Party' and column_name='ExternalAttorneyEmailAddress'
)
begin

	ALTER TABLE dbo.[Party] ADD
		[ExternalAttorneyEmailAddress] nvarchar(255) NULL
	ALTER TABLE dbo.[Party] ADD
		[PhoneNumber] nvarchar(255) NULL
	ALTER TABLE dbo.[Party] ADD
		[PhoneExtension] nvarchar(255) NULL
	ALTER TABLE dbo.[Party] ADD
		[FaxNumber] nvarchar(255) NULL
	ALTER TABLE dbo.[Party] ADD
		[FaxExtension] nvarchar(255) NULL
end
