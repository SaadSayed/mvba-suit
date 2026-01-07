
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='SubjurisdictionCollectionFee' and column_name='EnterpriseId' )
  
-- print @numRows  

if (@numRows > 0)
begin
  
	ALTER TABLE dbo.SubjurisdictionCollectionFee DROP COLUMN EnterpriseId
end
