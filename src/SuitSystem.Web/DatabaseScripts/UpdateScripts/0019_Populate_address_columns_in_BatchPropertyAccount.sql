IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='BatchPropertyAccount' and column_name='BatchPropertyOwner_id'
)
begin
	
	update BatchPropertyAccount 
	set OwnerAddressCareOf = bpo.AddressCareOf,
	OwnerAddressStreet = bpo.AddressStreet,
	OwnerAddressCity = bpo.AddressCity,
	OwnerAddressState = bpo.AddressState,
	OwnerAddressZipCode = bpo.AddressZipCode,
	OwnerAddressZipPlus = bpo.AddressZipPlus
	from BatchPropertyAccount bpa
	join BatchPropertyOwner bpo on bpa.BatchPropertyOwner_id = bpo.Id

end
