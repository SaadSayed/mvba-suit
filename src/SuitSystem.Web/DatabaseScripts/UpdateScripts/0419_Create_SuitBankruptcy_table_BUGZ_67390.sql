IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='SuitBankruptcy'
)
begin
	CREATE TABLE [dbo].[SuitBankruptcy](
		[BankruptcyCase_id] [int] NOT NULL,
		[Case_id] [int] NOT NULL
	) ON [PRIMARY]

	ALTER TABLE [dbo].[SuitBankruptcy]
  WITH CHECK ADD CONSTRAINT [FK_SuitBankruptcyBankruptcyCaseId] FOREIGN KEY([BankruptcyCase_id])
  REFERENCES [dbo].[BankruptcyCase] ([Id])

	ALTER TABLE [dbo].[SuitBankruptcy]
	  WITH CHECK ADD CONSTRAINT [FK_SuitBankruptcyCaseId] FOREIGN KEY([Case_id])
	  REFERENCES [dbo].[Case] ([Id])
	  
	  exec('Insert into SuitBankruptcy(BankruptcyCase_id, case_id) Select BankruptcyCase_id, id from [Case] where BankruptcyCase_id is not null');

	ALTER TABLE [dbo].[Case]
		DROP COLUMN BankruptcyNumber;

	ALTER TABLE [dbo].[Case]
	DROP CONSTRAINT [FK_CaseBankruptcyCaseId];

	DROP INDEX [IX_Case_BankruptcyCaseId] on [dbo].[Case];

    ALTER TABLE [dbo].[Case]
	DROP COLUMN BankruptcyCase_id;
end