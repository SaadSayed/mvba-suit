declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='OneOffDataLoadKey' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.Jurisdiction ADD
		OneOffDataLoadKey nvarchar(255) NULL,
		DataLoadKey nvarchar(255) NULL
end