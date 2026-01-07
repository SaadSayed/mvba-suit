IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='BatchBatchPropertyAccount'
)
begin
CREATE TABLE [dbo].[BatchBatchPropertyAccount](
	[Batch_id] [int] NOT NULL,
	[BatchPropertyAccount_id] [int] NOT NULL
) ON [PRIMARY]

ALTER TABLE [dbo].[BatchBatchPropertyAccount]  WITH CHECK ADD  CONSTRAINT [FK_BatchBatchPropertyAccountBatchId] FOREIGN KEY([Batch_id])
REFERENCES [dbo].[Batch] ([Id])

ALTER TABLE [dbo].[BatchBatchPropertyAccount] CHECK CONSTRAINT [FK_BatchBatchPropertyAccountBatchId]

ALTER TABLE [dbo].[BatchBatchPropertyAccount]  WITH CHECK ADD  CONSTRAINT [FK_BatchBatchPropertyAccountBatchPropertyAccountId] FOREIGN KEY([BatchPropertyAccount_id])
REFERENCES [dbo].[BatchPropertyAccount] ([Id])

ALTER TABLE [dbo].[BatchBatchPropertyAccount] CHECK CONSTRAINT [FK_BatchBatchPropertyAccountBatchPropertyAccountId]

end
