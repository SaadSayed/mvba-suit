declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='BankruptcyReturnAddressCity' )

-- print @numRows  

    if (@numRows = 0)
begin

alter table Jurisdiction add
        [BankruptcyReturnAddressCareOf] [nvarchar](255) NULL,
		[BankruptcyReturnAddressStreet] [nvarchar](1000) NULL,
		[BankruptcyReturnAddressCity] [nvarchar](255) NULL,
		[BankruptcyReturnAddressState] [nvarchar](255) NULL,
		[BankruptcyReturnAddressZipCode] [nvarchar](255) NULL,
		[BankruptcyReturnAddressZipPlus] [nvarchar](255) NULL

	exec('update Jurisdiction set PaymentAddressType = ''bankruptcyreturnaddress'', BankruptcyReturnAddressCareOf = ''Anderson County Tax Assessor-Collector'', BankruptcyReturnAddressStreet = ''P.O. Drawer 1990'', BankruptcyReturnAddressCity = ''Palestine'', BankruptcyReturnAddressState=''TX'', BankruptcyReturnAddressZipCode=''75802'', BankruptcyReturnAddressZipPlus=''1990''  where [Key] = ''L001''')
	exec('update Jurisdiction set PaymentAddressType = ''bankruptcyreturnaddress'', BankruptcyReturnAddressCareOf = ''Brazos County Tax Assessor-Collector'', BankruptcyReturnAddressStreet = ''4151 County Park Court'', BankruptcyReturnAddressCity = ''Bryan'', BankruptcyReturnAddressState=''TX'', BankruptcyReturnAddressZipCode=''77802'', BankruptcyReturnAddressZipPlus=''1430''  where [Key] = ''L021''')
	exec('update Jurisdiction set PaymentAddressType = ''bankruptcyreturnaddress'', BankruptcyReturnAddressCareOf = ''c/o MVBA  Attn: Bankruptcy Dept.'', BankruptcyReturnAddressStreet = ''PO Box 1269'', BankruptcyReturnAddressCity = ''Round Rock'', BankruptcyReturnAddressState=''TX'', BankruptcyReturnAddressZipCode=''78680'', BankruptcyReturnAddressZipPlus=''1269''  where [Key] = ''L102AD''')
	exec('update Jurisdiction set PaymentAddressType = ''bankruptcyreturnaddress'', BankruptcyReturnAddressCareOf = ''Midland Central Appraisal District  c/o MVBA'', BankruptcyReturnAddressStreet = ''PO Box 7340'', BankruptcyReturnAddressCity = ''Midland'', BankruptcyReturnAddressState=''TX'', BankruptcyReturnAddressZipCode=''79708'', BankruptcyReturnAddressZipPlus=''7340''  where [Key] = ''L165AD''')
	exec('update Jurisdiction set PaymentAddressType = ''bankruptcyreturnaddress'', BankruptcyReturnAddressCareOf = ''Panola County TAC FBO Tatum Independent School District'', BankruptcyReturnAddressStreet = ''110 S Sycamore St., Ste 128'', BankruptcyReturnAddressCity = ''Carthage'', BankruptcyReturnAddressState=''TX'', BankruptcyReturnAddressZipCode=''75633'', BankruptcyReturnAddressZipPlus=''2543''  where [Key] = ''L201S1''')
end