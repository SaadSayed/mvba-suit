declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Party' and column_name='InterventionDate' )
  
-- print @numRows  

if (@numRows = 0)
begin
	ALTER TABLE dbo.Party ADD
	InterventionWasFiled bit NULL,
	InterventionDate datetime NULL
end