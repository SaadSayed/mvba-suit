declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='TractPropertyAccount' and column_name='Inactive' )
  
if (@numRows = 0)
begin
  
	alter table [TractPropertyAccount] add
		Inactive [bit] not null default 0;
end
