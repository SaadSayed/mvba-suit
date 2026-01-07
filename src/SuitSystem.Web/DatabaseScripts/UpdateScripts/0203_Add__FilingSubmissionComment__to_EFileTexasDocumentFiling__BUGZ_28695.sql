declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasDocumentFiling' and column_name='FilingSubmissionComment' )
  
if (@numRows = 0)
begin
  
	alter table [EFileTexasDocumentFiling] add
		FilingSubmissionComment [nvarchar](1024) null;
end
