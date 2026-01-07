declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyCase' and column_name='SuitsLastChecked' )
  
if (@numRows = 0)
begin
  
	ALTER TABLE dbo.BankruptcyCase ADD
		SuitsLastChecked datetime NULL


end
