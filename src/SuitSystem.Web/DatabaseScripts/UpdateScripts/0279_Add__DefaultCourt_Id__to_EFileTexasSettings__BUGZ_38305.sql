declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasSettings' and column_name='DefaultCourtId' )
  
if (@numRows = 0)
begin
  
	alter table [EFileTexasSettings] add
		DefaultCourtId [int] not null default 0;
end
