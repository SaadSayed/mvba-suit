declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Attorney' and column_name='SignatureEmail' )
  
if (@numRows = 0)
begin
  
	alter table [Attorney] add
		SignatureEmail [nvarchar](255) null;
end
