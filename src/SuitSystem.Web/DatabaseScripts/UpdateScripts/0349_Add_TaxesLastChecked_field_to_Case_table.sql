declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Case' and column_name='TaxesLastChecked' )
  
if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[Case] ADD
		TaxesLastChecked datetime NULL

end
