IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasCaseFilingEnvelope'
)
begin
	CREATE TABLE [dbo].[EFileTexasCaseFilingEnvelope](
		[Id] [int] NOT NULL,
		[Case_id] [int] NOT NULL,
		[Submitter_id] [int] NULL,
		[DateQueued] [datetime] NULL,
		[DateSent] [datetime] NULL,
		[DateCompleted] [datetime] NULL,

		[FilingGuid] [nvarchar](255) NULL,
		[FilingEnvelopeId] [nvarchar](50) NULL,
		[DocketId] [nvarchar](255) NULL,
		[DocumentFiledDate] [datetime] NULL,
		[CaseTrackingGuid] [nvarchar](255) NULL,
		[RejectReason] [nvarchar](1024) NULL,
		[ReviewComments] [nvarchar](1024) NULL,
		[ErrorMessage] [nvarchar](1024) NULL,
		[EnvelopeName] [nvarchar](255) NULL,
		[LastUpdatedAt] [datetime] NOT NULL,
		[LastUpdatedBy_id] [int] NOT NULL,
		[CreateDate] [datetime] NOT NULL,
		[CreatedBy_id] [int] NOT NULL,
		[Accepted] [bit]  DEFAULT 0
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelope]  WITH CHECK ADD  CONSTRAINT [FK_EFileTexasCaseFilingEnvelopeCaseId] FOREIGN KEY([Case_id])
	REFERENCES [dbo].[Case] ([Id])

	ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelope]  WITH CHECK ADD  CONSTRAINT [FK_EFileTexasCaseFilingEnvelopeSubmitterId] FOREIGN KEY([Submitter_id])
	REFERENCES [dbo].[User] ([Id])

	ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelope]  WITH CHECK ADD  CONSTRAINT [FK_EFileTexasCaseFilingEnvelopeLastUpdatedById] FOREIGN KEY([LastUpdatedBy_id])
	REFERENCES [dbo].[User] ([Id])

	ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelope]  WITH CHECK ADD  CONSTRAINT [FK_EFileTexasCaseFilingEnvelopeCreatedById] FOREIGN KEY([CreatedBy_id])
	REFERENCES [dbo].[User] ([Id])
	
	
	CREATE TABLE [dbo].[EFileTexasDocumentFiling](
		[Id] [int] NOT NULL,
		[EFileTexasCaseFilingEnvelope_id] [int] NOT NULL,
		[DisplayOrderNumber] [int] NOT NULL,
		[RejectReason] [nvarchar](1024) NULL,
		[ReviewComments] [nvarchar](1024) NULL,
		[ErrorMessage] [nvarchar](1024) NULL,
		[FilingName] [nvarchar](255) NOT NULL,
		[Accepted] [bit]  DEFAULT 0
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[EFileTexasDocumentFiling]  WITH CHECK ADD  CONSTRAINT [FK_EFileTexasDocumentFilingEFileTexasCaseFilingEnvelopeId] FOREIGN KEY([EFileTexasCaseFilingEnvelope_id])
	REFERENCES [dbo].[EFileTexasCaseFilingEnvelope] ([Id])


	CREATE TABLE [dbo].[EFileTexasDocument](
		[Id] [int] NOT NULL,
		[EFileTexasDocumentFiling_id] [int] NOT NULL,
		[DisplayOrderNumber] [int] NOT NULL,
		[FileName] [nvarchar](255) NULL,
		[DocumentType] [nvarchar](255) NULL,
		[EFileTexasDocumentType] [nvarchar](255) NULL,
		[CreateDate] [datetime] NOT NULL,
		[CreatedBy_id] [int] NOT NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[EFileTexasDocument]  WITH CHECK ADD  CONSTRAINT [FK_EFileTexasDocumentEFileTexasDocumentFilingId] FOREIGN KEY([EFileTexasDocumentFiling_id])
	REFERENCES [dbo].[EFileTexasDocumentFiling] ([Id])
end
