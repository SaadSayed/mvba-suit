declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Sale' and column_name='SaleType' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Sale]
			ADD SaleType nvarchar(255) NOT NULL
			DEFAULT 'catalogonly' WITH VALUES
end