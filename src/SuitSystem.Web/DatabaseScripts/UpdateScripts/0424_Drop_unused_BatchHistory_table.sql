declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BatchHistory')

if (@numRows > 0)
begin
	DROP TABLE [dbo].[BatchHistory];
end