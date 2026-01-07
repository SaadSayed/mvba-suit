declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Case' and column_name='InterventionAmendNumber' )
  
if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[Case] ADD InterventionAmendNumber int NOT NULL default 0
end
