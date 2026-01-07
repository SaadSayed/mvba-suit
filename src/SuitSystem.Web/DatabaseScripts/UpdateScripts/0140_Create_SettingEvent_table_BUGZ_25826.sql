IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='JudgmentEvent'
)
begin
	CREATE TABLE [dbo].[JudgmentEvent](
		[Id] [int] NOT NULL,
		[Event] [nvarchar](255) NULL,
		[Document] [nvarchar](255) NULL,
		[CreateDate] [datetime] NULL,
		[EventDate] [datetime] NULL,
		[Details] [nvarchar](4000) NULL,
		[ReferenceId] [int] NULL,
		[Judgment_id] [int] NULL,
		[CreatedBy_id] [int] NULL
		PRIMARY KEY NONCLUSTERED 
		(
			[Id] ASC
		)
	) ON [PRIMARY]

	ALTER TABLE [dbo].[JudgmentEvent]  WITH CHECK ADD  CONSTRAINT [FK_JudgmentEventJudgmentId] FOREIGN KEY([Judgment_id])
	REFERENCES [dbo].[Judgment] ([Id])

	ALTER TABLE [dbo].[JudgmentEvent] CHECK CONSTRAINT [FK_JudgmentEventJudgmentId]

	ALTER TABLE [dbo].[JudgmentEvent]  WITH CHECK ADD  CONSTRAINT [FK_JudgmentEventCreatedById] FOREIGN KEY([CreatedBy_id])
	REFERENCES [dbo].[User] ([Id])

	ALTER TABLE [dbo].[JudgmentEvent] CHECK CONSTRAINT [FK_JudgmentEventCreatedById]

end