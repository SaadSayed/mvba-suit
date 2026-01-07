IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='CommonDefendant' and column_name='BusinessStatus'
)
begin

	ALTER TABLE dbo.CommonDefendant ADD
		BusinessStatus nvarchar(255) NULL,
		BusinessState nvarchar(255) NULL

end
