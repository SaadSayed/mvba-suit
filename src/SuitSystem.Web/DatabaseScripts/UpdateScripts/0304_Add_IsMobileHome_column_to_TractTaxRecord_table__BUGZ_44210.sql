

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='TractTaxRecord' and column_name='IsMobileHome' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table TractTaxRecord add
	IsMobileHome [bit] Default 0 Not Null
end
