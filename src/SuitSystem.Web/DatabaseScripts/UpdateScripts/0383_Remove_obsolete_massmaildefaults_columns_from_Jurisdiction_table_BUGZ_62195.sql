declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='PayName' )
  
-- print @numRows  

if (@numRows = 1)
begin
	ALTER TABLE dbo.Jurisdiction
		DROP COLUMN PayName, LetterName, CreditCardStatement, PayInPersonStatement, SpecialStatement1, SpecialStatement2, MinimumTaxAmount, MassMailContactName, MassMailContactType, MassMailEmail, MassMailPhoneNumber, MassMailPhoneExtension, MassMailFaxNumber, MassMailFaxExtension
end