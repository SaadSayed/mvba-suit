

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='StateCourt' and column_name='EnterpriseId' )
  
-- print @numRows  

if (@numRows > 0)
begin
  
	ALTER TABLE dbo.StateCourt DROP COLUMN EnterpriseId
end
