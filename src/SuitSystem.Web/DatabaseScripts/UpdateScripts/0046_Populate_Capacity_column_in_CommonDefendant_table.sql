declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='CommonDefendant' and column_name='Capacity' )
  or ( Table_name='CommonDefendant' and column_name='LienReference' )
  
-- print @numRows  

if (@numRows > 0)
begin

update CommonDefendant
set Capacity = 'lienholder'
where Capacity is null

end