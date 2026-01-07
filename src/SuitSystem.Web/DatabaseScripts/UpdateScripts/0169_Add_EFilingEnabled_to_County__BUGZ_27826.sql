declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='County' and column_name='EFilingEnabled' )
  
if (@numRows = 0)
begin
  
	alter table [County] add
		[EFilingEnabled] [bit] NOT NULL DEFAULT 0;
	alter table [County] add
		[EFilingLinkEnabled] [bit] NOT NULL DEFAULT 0;
end
