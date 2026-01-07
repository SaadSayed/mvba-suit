IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='BatchPropertyAccount' and column_name='OwnerAddressCareOf'
)
begin

ALTER TABLE dbo.BatchPropertyAccount ADD
	OwnerAddressCareOf nvarchar(255) NULL,
	OwnerAddressStreet nvarchar(1000) NULL,
	OwnerAddressCity nvarchar(255) NULL,
	OwnerAddressState nvarchar(255) NULL,
	OwnerAddressZipCode nvarchar(255) NULL,
	OwnerAddressZipPlus nvarchar(255) NULL
	
end
