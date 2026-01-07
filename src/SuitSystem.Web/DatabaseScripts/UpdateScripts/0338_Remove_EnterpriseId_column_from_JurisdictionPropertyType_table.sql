

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='JurisdictionPropertyType' and column_name='EnterpriseId' )
  
-- print @numRows  

if (@numRows > 0)
begin
  
	ALTER TABLE dbo.JurisdictionPropertyType DROP COLUMN EnterpriseId
end
