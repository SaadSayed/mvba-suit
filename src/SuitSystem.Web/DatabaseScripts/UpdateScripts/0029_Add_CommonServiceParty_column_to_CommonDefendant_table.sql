IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='CommonDefendant' and column_name='CommonServiceParty_id'
)
begin

	ALTER TABLE dbo.CommonDefendant ADD
		CommonServiceParty_id int NULL
	
end
