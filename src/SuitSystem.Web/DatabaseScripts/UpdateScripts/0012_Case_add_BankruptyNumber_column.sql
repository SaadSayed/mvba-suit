

IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Case' and column_name='BankruptcyNumber'
)
begin
	ALTER TABLE [dbo].[Case] ADD
		BankruptcyNumber nvarchar(255) NULL
end		
