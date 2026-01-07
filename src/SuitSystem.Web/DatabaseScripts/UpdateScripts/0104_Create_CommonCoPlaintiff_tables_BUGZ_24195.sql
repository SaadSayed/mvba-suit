
IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='CommonCoPlaintiffAmountType'
)
begin

	CREATE TABLE [dbo].[CoPlaintiffType](
		[Id] [int] NOT NULL,
		[Name] [nvarchar](255) NULL,
		[Inactive] [bit] NOT NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]


	exec('insert into CoPlaintiffType select 1, ''Municipality'', 0')
	exec('insert into CoPlaintiffType select 2, ''Property Owners'''' Association'', 0')
	exec('insert into CoPlaintiffType select 3, ''Water District'', 0')

	CREATE TABLE [dbo].[CommonCoPlaintiff](
		[Id] [int] NOT NULL,
		[Name] [nvarchar](255) NULL,
		[CoPlaintiffType_Id] [int] NULL,
		ContactPersonName nvarchar(255) NULL,
		ContactPersonTitle nvarchar(255) NULL,
		CareOf nvarchar(255) NULL,
		Street nvarchar(1000) NULL,
		City nvarchar(255) NULL,
		[State] nvarchar(255) NULL,
		ZipCode nvarchar(255) NULL,
		ZipPlus nvarchar(255) NULL,
		[Inactive] [bit] NOT NULL,
		[IncludeInLetters] [bit] NOT NULL,
		[IncludeInPetition] [bit] NOT NULL,
		[IncludeInJudgment] [bit] NOT NULL,
		[ScheduleDisplayType] nvarchar(255) NOT NULL,
		[JudgmentLanguage] nvarchar(2000) NULL,
		[PetitionLanguage] nvarchar(2000) NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]


	ALTER TABLE [dbo].[CommonCoPlaintiff]  WITH CHECK ADD  CONSTRAINT [FK_CommonCoPlaintiffCoPlaintiffTypeId] FOREIGN KEY([CoPlaintiffType_Id])
	REFERENCES [dbo].[CoPlaintiffType] ([Id])
	ALTER TABLE [dbo].[CommonCoPlaintiff] CHECK CONSTRAINT [FK_CommonCoPlaintiffCoPlaintiffTypeId]


	CREATE TABLE [dbo].[CommonCoPlaintiffCounty](
		[CommonCoPlaintiff_id] [int] NOT NULL,
		[County_id] [int] NOT NULL
	) ON [PRIMARY]


	ALTER TABLE [dbo].[CommonCoPlaintiffCounty]  WITH CHECK ADD  CONSTRAINT [FK_CommonCoPlaintiffCountyCountyId] FOREIGN KEY([County_id])
	REFERENCES [dbo].[County] ([Id])
	ALTER TABLE [dbo].[CommonCoPlaintiffCounty] CHECK CONSTRAINT [FK_CommonCoPlaintiffCountyCountyId]

	ALTER TABLE [dbo].[CommonCoPlaintiffCounty]  WITH CHECK ADD  CONSTRAINT [FK_CommonCoPlaintiffCountyCommonCoPlaintiffCountyId] FOREIGN KEY([CommonCoPlaintiff_id])
	REFERENCES [dbo].[CommonCoPlaintiff] ([Id])
	ALTER TABLE [dbo].[CommonCoPlaintiffCounty] CHECK CONSTRAINT [FK_CommonCoPlaintiffCountyCommonCoPlaintiffCountyId]

	CREATE TABLE [dbo].[CommonCoPlaintiffAmountType](
		[Id] [int] NOT NULL,		
		[Description] [nvarchar](255) NOT NULL,
		[CommonCoPlaintiff_Id] [int] NOT NULL,
		[Fee] [decimal](19, 5) NULL,
		[Inactive] [bit] NOT NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[CommonCoPlaintiffAmountType]  WITH CHECK ADD  CONSTRAINT [FK_CommonCoPlaintiffAmountTypeCommonCoPlaintiffId] FOREIGN KEY([CommonCoPlaintiff_Id])
	REFERENCES [dbo].[CommonCoPlaintiff] ([Id])
	ALTER TABLE [dbo].[CommonCoPlaintiffAmountType] CHECK CONSTRAINT [FK_CommonCoPlaintiffAmountTypeCommonCoPlaintiffId]

	ALTER TABLE dbo.Party ADD
		CoPlaintiff_Id int NULL

	ALTER TABLE [dbo].[Party]  WITH CHECK ADD  CONSTRAINT [FK_PartyCommonCoPlaintiffId] FOREIGN KEY([CoPlaintiff_Id])
	REFERENCES [dbo].[CommonCoPlaintiff] ([Id])
	ALTER TABLE [dbo].[Party] CHECK CONSTRAINT [FK_PartyCommonCoPlaintiffId]

	CREATE TABLE [dbo].[TractCoPlaintiff](
		[Id] [int] NOT NULL,	
		[AccountNumber] [nvarchar](255) NOT NULL,
		[Tract_id] [int] NOT NULL,
		[CommonCoPlaintiff_id] [int] NOT NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[TractCoPlaintiff]  WITH CHECK ADD  CONSTRAINT [FK_TractCoPlaintiffCommonCoPlaintiffId] FOREIGN KEY([CommonCoPlaintiff_id])
	REFERENCES [dbo].[CommonCoPlaintiff] ([Id])
	ALTER TABLE [dbo].[TractCoPlaintiff] CHECK CONSTRAINT [FK_TractCoPlaintiffCommonCoPlaintiffId]

	ALTER TABLE [dbo].[TractCoPlaintiff]  WITH CHECK ADD  CONSTRAINT [FK_TractCoPlaintiffTractId] FOREIGN KEY([Tract_id])
	REFERENCES [dbo].[Tract] ([Id])
	ALTER TABLE [dbo].[TractCoPlaintiff] CHECK CONSTRAINT [FK_TractCoPlaintiffTractId]

	CREATE TABLE [dbo].[TractCoPlaintiffAmount](
		[Id] [int] NOT NULL,
		[BaseAmount] [decimal](19, 5) NULL,
		[Year] [int] NULL,
		[CommonCoPlaintiffAmountType_id] [int] NULL,
		[DelinquencyDate] [datetime] NULL,
		[TractCoPlaintiff_id] [int] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[TractCoPlaintiffAmount]  WITH CHECK ADD  CONSTRAINT [FK_TractCoPlaintiffAmountCommonCoPlaintiffAmountTypeId] FOREIGN KEY([CommonCoPlaintiffAmountType_id])
	REFERENCES [dbo].[CommonCoPlaintiffAmountType] ([Id])
	ALTER TABLE [dbo].[TractCoPlaintiffAmount] CHECK CONSTRAINT [FK_TractCoPlaintiffAmountCommonCoPlaintiffAmountTypeId]

	ALTER TABLE [dbo].[TractCoPlaintiffAmount]  WITH CHECK ADD  CONSTRAINT [FK_TractCoPlaintiffAmountTractCoPlaintiffId] FOREIGN KEY([TractCoPlaintiff_id])
	REFERENCES [dbo].[TractCoPlaintiff] ([Id])
	ALTER TABLE [dbo].[TractCoPlaintiffAmount] CHECK CONSTRAINT [FK_TractCoPlaintiffAmountTractCoPlaintiffId]

	CREATE TABLE [dbo].[CoPlaintiffStatistic](
		[Id] [int] NOT NULL,
		[BaseAmount] [decimal](19, 5) NULL,
		[CaseEventType] [nvarchar](255) NULL,
		[CreateDate] [datetime] NULL,
		[DocumentType] [nvarchar](255) NULL,
		[EventDate] [datetime] NULL,
		[StatisticType] [nvarchar](255) NULL,
		[TotalDue] [decimal](19, 5) NULL,
		[Case_id] [int] NULL,
		[CaseAttorney_id] [int] NULL,
		[CaseLegalAssistant_id] [int] NULL,
		[Defendant_id] [int] NULL,
		[Operator_id] [int] NULL,
		[TractCoPlaintiff_id] [int] NULL,
		[LetterType] [nvarchar](255) NULL,
		[StatisticProblemId] [int] NULL,
		[CaseControlNumber] [nvarchar](255) NULL,
		[CoPlaintiffName] [nvarchar](255) NULL,
		[CoPlaintiffTypeName] [nvarchar](255) NULL,
		[FilingCounty_id] [int] NULL,
		[CoPlaintiffAmountTypeName] [nvarchar](255) NULL,
		[DefendantName] [nvarchar](500) NULL,
		[AccountNumber] [nvarchar](255) NULL,
		[CauseNumber] [nvarchar](255) NULL,
		[SuitType] [nvarchar](255) NULL,
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[CoPlaintiffStatistic]  WITH CHECK ADD  CONSTRAINT [FK_CoPlaintiffStatisticFilingCountyId] FOREIGN KEY([FilingCounty_id])
	REFERENCES [dbo].[County] ([Id])

	ALTER TABLE [dbo].[CoPlaintiffStatistic] CHECK CONSTRAINT [FK_CoPlaintiffStatisticFilingCountyId]

	ALTER TABLE [dbo].[CoPlaintiffStatistic]  WITH CHECK ADD  CONSTRAINT [FK_CoPlaintiffStatisticCaseAttorneyId] FOREIGN KEY([CaseAttorney_id])
	REFERENCES [dbo].[Attorney] ([Id])

	ALTER TABLE [dbo].[CoPlaintiffStatistic] CHECK CONSTRAINT [FK_CoPlaintiffStatisticCaseAttorneyId]

	ALTER TABLE [dbo].[CoPlaintiffStatistic]  WITH CHECK ADD  CONSTRAINT [FK_CoPlaintiffStatisticCaseLegalAssistantId] FOREIGN KEY([CaseLegalAssistant_id])
	REFERENCES [dbo].[LegalAssistant] ([Id])

	ALTER TABLE [dbo].[CoPlaintiffStatistic] CHECK CONSTRAINT [FK_CoPlaintiffStatisticCaseLegalAssistantId]

	ALTER TABLE [dbo].[CoPlaintiffStatistic]  WITH CHECK ADD  CONSTRAINT [FK_CoPlaintiffStatisticOperatorId] FOREIGN KEY([Operator_id])
	REFERENCES [dbo].[User] ([Id])

	ALTER TABLE [dbo].[CoPlaintiffStatistic] CHECK CONSTRAINT [FK_CoPlaintiffStatisticOperatorId]
end

