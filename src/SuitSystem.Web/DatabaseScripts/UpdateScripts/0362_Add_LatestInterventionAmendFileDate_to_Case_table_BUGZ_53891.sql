declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Case' and column_name='LatestInterventionAmendFileDate' )
  
if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[Case] ADD LatestInterventionAmendFileDate datetime NULL
end
