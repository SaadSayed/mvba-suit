IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='TexFileCaseFiling'
)
begin
	CREATE TABLE [dbo].[TexFileCaseFiling](
		[Id] [int] NOT NULL,
		[Case_id] [int] NOT NULL,
		[CreatedBy_id] [int] NOT NULL,
		[DateCreated] [datetime] NOT NULL,

		[Submitter_id] [int] NULL,
		[DateQueued] [datetime] NULL,
		[DateSent] [datetime] NULL,
		[DateCompleted] [datetime] NULL,

		[FilingGuid] [nvarchar](255) NULL,
		[DocketId] [nvarchar](255) NULL,
		[DocumentFiledDate] [datetime] NULL,
		[CaseTrackingGuid] [nvarchar](255) NULL,
		[RejectReason] [nvarchar](1024) NULL,
		[ReviewComments] [nvarchar](1024) NULL,
		[ErrorMessage] [nvarchar](1024) NULL,
		[Accepted] [bit]  DEFAULT 0
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[TexFileCaseFiling]  WITH CHECK ADD  CONSTRAINT [FK_TexFileCaseFilingCaseId] FOREIGN KEY([Case_id])
	REFERENCES [dbo].[Case] ([Id])

	ALTER TABLE [dbo].[TexFileCaseFiling]  WITH CHECK ADD  CONSTRAINT [FK_TexFileCaseFilingSubmitterId] FOREIGN KEY([Submitter_id])
	REFERENCES [dbo].[User] ([Id])

	ALTER TABLE [dbo].[TexFileCaseFiling]  WITH CHECK ADD  CONSTRAINT [FK_TexFileCaseFilingCreatedById] FOREIGN KEY([CreatedBy_id])
	REFERENCES [dbo].[User] ([Id])

end
