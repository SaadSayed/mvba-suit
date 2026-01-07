declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Attorney' and column_name='TexFileGuid' )
  
if (@numRows = 0)
begin
  
	alter table Attorney add
		TexFileGuid [nvarchar](255) NULL;
end
