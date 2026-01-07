declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Sale' and column_name='UseBlankDeputy' )
  
if (@numRows = 0)
begin
  
	alter table [Sale] add
		UseBlankDeputy [bit] not null default 0;
end
