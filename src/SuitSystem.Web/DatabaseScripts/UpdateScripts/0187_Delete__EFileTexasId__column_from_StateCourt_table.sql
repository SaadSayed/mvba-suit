declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='StateCourt' and column_name='EFileTexasId' )
  
if (@numRows = 1)
begin
  
	ALTER TABLE dbo.StateCourt
		DROP COLUMN EFileTexasId
end
