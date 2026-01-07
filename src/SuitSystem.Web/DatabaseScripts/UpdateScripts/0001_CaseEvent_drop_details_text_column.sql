
IF EXISTS (
select * 
from Information_SCHEMA.columns
where Table_name='CaseEvent' and column_name='Details' and DATA_TYPE = 'text'
)
begin

	ALTER TABLE dbo.CaseEvent
		DROP COLUMN Details
end


