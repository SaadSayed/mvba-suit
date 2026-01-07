declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyCase' and column_name='Hash' )
  
-- print @numRows  

if (@numRows > 0)
begin
  update BankruptcyCase set [Hash] = 0	
end