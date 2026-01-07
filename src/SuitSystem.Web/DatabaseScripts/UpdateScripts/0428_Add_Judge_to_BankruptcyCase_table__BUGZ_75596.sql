declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyCase' and column_name='Judge' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[BankruptcyCase] ADD
		Judge nvarchar(255) NULL
end