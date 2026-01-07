declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasDocument' and column_name='Stamped' )
  
if (@numRows = 0)
begin
  
	alter table [EFileTexasDocument] add
		Stamped [bit] NOT NULL DEFAULT 0;
end
