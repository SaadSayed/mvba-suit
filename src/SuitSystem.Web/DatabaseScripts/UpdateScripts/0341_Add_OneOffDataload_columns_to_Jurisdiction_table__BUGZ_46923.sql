declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='OneOffDataLoadFileName' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.Jurisdiction ADD
		OneOffDataLoadFileName nvarchar(255) NULL,
		OneOffDataLoadFileDate datetime NULL,
		OneOffDataLoadEnterpriseId int NULL
end