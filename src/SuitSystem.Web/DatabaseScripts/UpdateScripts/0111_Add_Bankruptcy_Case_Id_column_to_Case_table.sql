IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Case' and column_name='BankruptcyCase_id'
)
begin

	ALTER TABLE dbo.[Case] ADD
		[BankruptcyCase_id] [int] NULL

	ALTER TABLE [dbo].[Case]  WITH CHECK ADD  CONSTRAINT [FK_CaseBankruptcyCaseId] FOREIGN KEY([BankruptcyCase_Id])
	REFERENCES [dbo].[BankruptcyCase] ([Id])
end
