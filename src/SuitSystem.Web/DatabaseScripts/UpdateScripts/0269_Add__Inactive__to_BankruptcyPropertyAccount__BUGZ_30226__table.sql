IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='BankruptcyPropertyAccount' and column_name='Inactive'
)
begin

	ALTER TABLE dbo.BankruptcyPropertyAccount ADD
		Inactive [bit] not null default 0;

end
