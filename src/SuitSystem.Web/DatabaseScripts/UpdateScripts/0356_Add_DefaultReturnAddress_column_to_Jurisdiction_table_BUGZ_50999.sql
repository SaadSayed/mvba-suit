declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='DefaultReturnAddressType' )
  
if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[Jurisdiction] ADD
		DefaultReturnAddressType nvarchar(50) NULL
end
