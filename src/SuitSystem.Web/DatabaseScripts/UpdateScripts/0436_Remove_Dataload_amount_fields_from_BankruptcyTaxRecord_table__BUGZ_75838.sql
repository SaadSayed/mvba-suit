declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyTaxRecord' and column_name='DataloadBaseTax' )
  
-- print @numRows  

if (@numRows = 1)
begin
  
	ALTER TABLE dbo.BankruptcyTaxRecord DROP COLUMN 
		DataloadBaseTax,
		DataloadTotalDue
end