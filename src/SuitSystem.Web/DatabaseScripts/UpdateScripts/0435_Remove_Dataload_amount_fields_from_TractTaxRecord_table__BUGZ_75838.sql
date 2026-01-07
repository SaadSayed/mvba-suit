declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='TractTaxRecord' and column_name='DataloadBaseTax' )
  
-- print @numRows  

if (@numRows = 1)
begin
  
	ALTER TABLE dbo.TractTaxRecord DROP COLUMN  
	    DataloadBaseTax,
		DataloadTotalDue
end