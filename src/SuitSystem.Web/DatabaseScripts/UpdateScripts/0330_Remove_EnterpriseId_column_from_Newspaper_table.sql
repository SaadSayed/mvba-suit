

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Newspaper' and column_name='EnterpriseId' )
  
-- print @numRows  

if (@numRows > 0)
begin
  
	ALTER TABLE dbo.Newspaper DROP COLUMN EnterpriseId
end
