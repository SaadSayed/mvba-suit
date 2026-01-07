declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyPropertyAccount' and column_name='DataloadYearsDue' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.BankruptcyPropertyAccount ADD
		DataloadYearsDue nvarchar(255) NULL
end