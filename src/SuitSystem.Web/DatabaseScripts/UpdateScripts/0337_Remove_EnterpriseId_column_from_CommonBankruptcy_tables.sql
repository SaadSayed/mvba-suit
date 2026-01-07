

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='CommonBankruptcyAttorney' and column_name='EnterpriseId' )
  
-- print @numRows  

if (@numRows > 0)
begin
  
	ALTER TABLE dbo.CommonBankruptcyAttorney DROP COLUMN EnterpriseId
end

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='CommonBankruptcyTrustee' and column_name='EnterpriseId' )
  
-- print @numRows  

if (@numRows > 0)
begin
  
	ALTER TABLE dbo.CommonBankruptcyTrustee DROP COLUMN EnterpriseId
end
