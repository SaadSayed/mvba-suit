declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyTaxRecord' and column_name='DataloadBaseTax' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.BankruptcyTaxRecord ADD
		DataloadBaseTax decimal(19, 5) NULL,
		DataloadTotalDue decimal(19, 5) NULL
end