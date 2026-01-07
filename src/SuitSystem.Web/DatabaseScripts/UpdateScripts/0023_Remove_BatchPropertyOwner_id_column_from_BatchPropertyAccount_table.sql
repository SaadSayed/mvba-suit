IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='BatchPropertyAccount' and column_name='BatchPropertyOwner_id'
)
begin
	ALTER TABLE dbo.BatchPropertyAccount
		drop constraint FK_BatchPropertyAccountBatchPropertyOwnerId

	ALTER TABLE dbo.BatchPropertyAccount
		DROP COLUMN BatchPropertyOwner_id
end
