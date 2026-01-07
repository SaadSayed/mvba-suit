
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='County' and column_name='SalesOfficer' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table County add
	SalesOfficer [nvarchar](255)

end
