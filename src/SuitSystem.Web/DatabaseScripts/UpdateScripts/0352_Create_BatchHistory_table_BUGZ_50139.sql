IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='BatchHistory'
)
begin
  
	CREATE TABLE [dbo].[BatchHistory](
		[Id] [int] NOT NULL,
		[Batch_id] [int] NOT NULL,
		[User_id] [int] NOT NULL,
		[EventDate] [datetime] NOT NULL,
		[Details] [nvarchar](250) NOT NULL,
		[OtherUser_id] [int] NULL,
		[EnterprisePropertyAccountId] [nvarchar](250) NULL,
	 CONSTRAINT [PK_BatchHistory_Id] PRIMARY KEY NONCLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[BatchHistory]  WITH CHECK ADD  CONSTRAINT [FK_BatchHistoryBatchId] FOREIGN KEY([Batch_id])
	REFERENCES [dbo].[Batch] ([Id])

	ALTER TABLE [dbo].[BatchHistory] CHECK CONSTRAINT [FK_BatchHistoryBatchId]

	ALTER TABLE [dbo].[BatchHistory]  WITH CHECK ADD  CONSTRAINT [FK_BatchHistoryUserId] FOREIGN KEY([User_id])
	REFERENCES [dbo].[User] ([Id])

	ALTER TABLE [dbo].[BatchHistory] CHECK CONSTRAINT [FK_BatchHistoryUserId]

	ALTER TABLE [dbo].[BatchHistory]  WITH CHECK ADD  CONSTRAINT [FK_BatchHistoryOtherUserId] FOREIGN KEY([OtherUser_id])
	REFERENCES [dbo].[User] ([Id])

	ALTER TABLE [dbo].[BatchHistory] CHECK CONSTRAINT [FK_BatchHistoryOtherUserId]

end
