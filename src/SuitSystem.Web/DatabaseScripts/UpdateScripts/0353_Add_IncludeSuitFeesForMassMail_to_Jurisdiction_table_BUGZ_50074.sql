declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='IncludeSuitFeesForMassMail' )
  
if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[Jurisdiction] ADD
		IncludeSuitFeesForMassMail bit NOT NULL default 1
	exec('update Jurisdiction set IncludeSuitFeesForMassMail = 0 where JurisdictionCode = ''L011''')
end
