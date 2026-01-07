declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Party' and column_name='EFileTexasGuid' )
  
if (@numRows = 0)
begin
  
	alter table [Party] add
		EFileTexasGuid [nvarchar](255) null;
	alter table [Case] add
		CaseTrackingId [nvarchar](255) null;
end
