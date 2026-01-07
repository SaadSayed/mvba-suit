
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='SaleTract' and column_name='PurchaserName' )
  
if (@numRows = 0)
begin
  
	alter table SaleTract add
		[DisplayOrderNumber] [int] NOT NULL DEFAULT 0,
		PurchaserName [nvarchar](2000) NULL,
		PurchaserAddressCareOf [nvarchar](255) NULL,
		PurchaserAddressStreet [nvarchar](1000) NULL,
		PurchaserAddressCity [nvarchar](255) NULL,
		PurchaserAddressState [nvarchar](255) NULL,
		PurchaserAddressZipCode [nvarchar](255) NULL,
		PurchaserAddressZipPlus [nvarchar](255) NULL,
		[PurchasePrice] [decimal](19, 5) NULL,
		Trustee [nvarchar](2000) NULL
end
