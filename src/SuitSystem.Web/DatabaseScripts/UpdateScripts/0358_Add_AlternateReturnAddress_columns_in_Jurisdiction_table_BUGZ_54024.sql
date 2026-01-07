
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='AlternateReturnAddressStreet' )
  
if (@numRows = 0)
begin
	alter table Jurisdiction ADD
		[AlternateReturnAddressCareOf] [nvarchar](255) NULL,
		[AlternateReturnAddressStreet] [nvarchar](1000) NULL,
		[AlternateReturnAddressCity] [nvarchar](255) NULL,
		[AlternateReturnAddressState] [nvarchar](255) NULL,
		[AlternateReturnAddressZipCode] [nvarchar](255) NULL,
		[AlternateReturnAddressZipPlus] [nvarchar](255) NULL
end