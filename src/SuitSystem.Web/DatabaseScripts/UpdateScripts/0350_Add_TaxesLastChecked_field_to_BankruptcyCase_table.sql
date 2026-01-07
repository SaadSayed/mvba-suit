declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyCase' and column_name='TaxesLastChecked' )
  
if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[BankruptcyCase] ADD
		TaxesLastChecked datetime NULL

end
