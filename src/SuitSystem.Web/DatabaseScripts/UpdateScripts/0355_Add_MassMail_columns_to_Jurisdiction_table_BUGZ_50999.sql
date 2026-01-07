declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='MayNotice' )
  
if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[Jurisdiction] ADD
		MayNotice bit NOT NULL default 0,
		Client3311 bit NOT NULL default 0,
		TaxLien bit NOT NULL default 0,
		ContractDate nvarchar(255) NULL,
		[Format] nvarchar(255) NULL,
		NumberOfAccountsPerLetter int NULL,
		MinimumTaxAmount decimal NULL,
		MassMailContactName nvarchar(500) NULL,
		MassMailContactType nvarchar(255) NULL,
		MassMailEmail nvarchar(500) NULL,
		DefaultLetterAddress nvarchar(1000) NULL,
		DefaultLetterPhoneNumber nvarchar(255) NULL,
		AlternatePhoneNumber nvarchar(255) NULL,
		MassMailPhoneNumber nvarchar(255) NULL,
		MassMailPhoneExtension nvarchar(255) NULL,
		MassMailFaxNumber nvarchar(255) NULL,
		MassMailFaxExtension nvarchar(255) NULL
end
