declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Case' and column_name='CauseListDisplayOrderNumber' )
  
if (@numRows = 0)
begin
  
	alter table [Case] add
		CauseListDisplayOrderNumber [int] NULL;
end
