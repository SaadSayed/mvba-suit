
IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='BankruptcyCourt' and column_name='City'
)
begin
	ALTER TABLE dbo.BankruptcyCourt ADD
		City [nvarchar](255) null
		
end		
