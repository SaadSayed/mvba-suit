declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='TractPropertyAccount' and column_name='DataloadYearsDue' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.TractPropertyAccount ADD
		DataloadYearsDue nvarchar(255) NULL
end