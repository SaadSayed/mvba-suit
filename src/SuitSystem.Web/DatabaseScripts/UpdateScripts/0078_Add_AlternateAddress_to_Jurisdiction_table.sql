declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='AlternateAddressCity' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Jurisdiction add
		[AlternateAddressCareOf] [nvarchar](255) NULL,
		[AlternateAddressStreet] [nvarchar](1000) NULL,
		[AlternateAddressCity] [nvarchar](255) NULL,
		[AlternateAddressState] [nvarchar](255) NULL,
		[AlternateAddressZipCode] [nvarchar](255) NULL,
		[AlternateAddressZipPlus] [nvarchar](255) NULL,
		[PaymentAddressType] [nvarchar](255) NULL

	exec('update Jurisdiction set PaymentAddressType = ''jurisdictionaddress''')
	exec('update Jurisdiction set PaymentAddressType = ''mainofficeaddress'' where EnterpriseId in (219, 407, 40)')
end