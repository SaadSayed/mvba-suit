
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Sale' and column_name='SaleTime' )
  
if (@numRows = 0)
begin
  
	alter table Sale add
		SaleTime [nvarchar](255) NULL,
		SaleLocation [nvarchar](255) NULL
end
