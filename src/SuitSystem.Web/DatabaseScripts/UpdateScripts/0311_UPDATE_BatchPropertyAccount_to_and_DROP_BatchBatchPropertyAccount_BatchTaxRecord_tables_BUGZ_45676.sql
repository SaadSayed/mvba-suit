declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BatchBatchPropertyAccount')

if (@numRows > 0)
begin
	ALTER TABLE [dbo].BatchBatchPropertyAccount ADD
		[EnterpriseId] [int] NULL;
	
	EXEC('UPDATE [dbo].BatchBatchPropertyAccount
		SET EnterpriseId = q.EnterpriseId
	FROM (Select Id, EnterpriseId From BatchPropertyAccount) q
	WHERE BatchBatchPropertyAccount.BatchPropertyAccount_id = q.id');
	
	CREATE TABLE [dbo].[BatchEnterprisePropertyAccount](
	[Id] [int] NOT NULL DEFAULT ((0)),
	[Batch_id] [int] NOT NULL,
	[EnterpriseId] [int] NOT NULL,	
	[DisplayOrderNumber] [int] NULL	
		 CONSTRAINT [PK_BatchEnterprisePropertyAccount_Id] PRIMARY KEY NONCLUSTERED 
		(
			[Id] ASC
		)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
		) ON [PRIMARY]

		ALTER TABLE [dbo].[BatchEnterprisePropertyAccount]  WITH CHECK ADD  CONSTRAINT [FK_BatchEnterprisePropertyAccountBatchId] FOREIGN KEY([Batch_id])
		REFERENCES [dbo].[Batch] ([Id])

		ALTER TABLE [dbo].[BatchEnterprisePropertyAccount] CHECK CONSTRAINT [FK_BatchEnterprisePropertyAccountBatchId]

	EXEC ('INSERT INTO [BatchEnterprisePropertyAccount] (Id, Batch_id, EnterpriseId, DisplayOrderNumber) SELECT Id, Batch_id, EnterpriseId, DisplayOrderNumber FROM BatchBatchPropertyAccount');

	DROP TABLE [dbo].[BatchTaxRecord]
	DROP TABLE [dbo].[BatchBatchPropertyAccount];
	DROP TABLE [dbo].[BatchPropertyAccount];
end