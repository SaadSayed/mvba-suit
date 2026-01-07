
IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='BankruptcyCase'
)
begin

	CREATE TABLE [dbo].[BankruptcyCourt](
		[Id] [int] NOT NULL,
		[EnterpriseId] [int] NULL,		
		[State] [nvarchar](255) NULL,
		[Division] [nvarchar](255) NULL,
		[District] [nvarchar](255) NULL,
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	CREATE TABLE [dbo].[Participant](
		[Id] [int] NOT NULL,
		[ParticipantType] [nvarchar](255) NULL,
		[Name] [nvarchar](2000) NULL,
		[BankruptcyCase_id] [int] NULL,
		[AddressCareOf] [nvarchar](255) NULL,
		[AddressStreet] [nvarchar](1000) NULL,
		[AddressCity] [nvarchar](255) NULL,
		[AddressState] [nvarchar](255) NULL,
		[AddressZipCode] [nvarchar](255) NULL,
		[AddressZipPlus] [nvarchar](255) NULL,
		[SSN] [nvarchar](255) NULL,
		[CorporateTaxId] [nvarchar](255) NULL,
		[FaxNumber] [nvarchar](255) NULL,
		[FaxExtension] [nvarchar](255) NULL,
		[PhoneNumber] [nvarchar](255) NULL,
		[PhoneExtension] [nvarchar](255) NULL,
		[Email] [nvarchar](255) NULL,
		[DisplayOrderNumber] [int] NULL,
		[ServiceType] [nvarchar](255) NULL,
		[Inactive] [bit] NULL,
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]


	CREATE TABLE [dbo].[OtherBusinessName](
		[Id] [int] NOT NULL,
		[Name] [nvarchar](2000) NULL,
		[BankruptcyCase_id] [int] NULL,
		[NameType] [nvarchar](255) NULL,
		[DisplayOrderNumber] [int] NULL,
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]


	CREATE TABLE [dbo].[OtherName](
		[Id] [int] NOT NULL,
		[Name] [nvarchar](2000) NULL,
		[Participant_id] [int] NULL,
		[NameType] [nvarchar](255) NULL,
		[DisplayOrderNumber] [int] NULL,
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	CREATE TABLE [dbo].[BankruptcyAttorney](
		[Id] [int] NOT NULL,
		[Name] [nvarchar](255) NULL,
		[FirmName] [nvarchar](255) NULL,
		[CareOf] [nvarchar](255) NULL,
		[Street] [nvarchar](1000) NULL,
		[City] [nvarchar](255) NULL,
		[State] [nvarchar](255) NULL,
		[ZipCode] [nvarchar](255) NULL,
		[ZipPlus] [nvarchar](255) NULL,
		[FaxNumber] [nvarchar](255) NULL,
		[FaxExtension] [nvarchar](255) NULL,
		[PhoneNumber] [nvarchar](255) NULL,
		[PhoneExtension] [nvarchar](255) NULL,
		[Email] [nvarchar](255) NULL,
		[BankruptcyCase_id] [int] NULL,
		[DisplayOrderNumber] [int] NULL,
		[ServiceType] [nvarchar](255) NULL,
		[Status] [nvarchar](255) NULL,
		[IsProSe] [bit] NOT NULL,
		[Inactive] [bit] NULL,
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	CREATE TABLE [dbo].[Claimant](
		[Id] [int] NOT NULL,
		[BankruptcyCase_id] [int] NOT NULL,
		[Jurisdiction_id] [int] NOT NULL,
		[IsFullClaimant] [bit] NOT NULL,
		[ClientNoticeStatus] [nvarchar](255) NOT NULL,
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	CREATE TABLE [dbo].[BankruptcyCase](
		[Id] [int] NOT NULL,
		[CaseNumber] [nvarchar](255) NULL,
		[DateFiled] [datetime] NULL,
		[ChapterType] [nvarchar](255) NULL,
		[ChapterConversionDate] [datetime] NULL,
		[Court_id] [int] NULL,
		[SigningAttorney_id] [int] NULL,
		[CreateDate] [datetime] NOT NULL,
		[CreatedBy_id] [int] NOT NULL,
		[Status] [nvarchar](255) NULL,
		[StatusDate] [datetime] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]


	CREATE TABLE [dbo].[BankruptcyParticipantAttorney](
		[BankruptcyAttorney_id] [int] NOT NULL,
		[Participant_id] [int] NOT NULL
	) ON [PRIMARY]

	ALTER TABLE [dbo].[BankruptcyCase]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyCaseCourtId] FOREIGN KEY([Court_id])
	REFERENCES [dbo].[BankruptcyCourt] ([Id])
	ALTER TABLE [dbo].[BankruptcyCase] CHECK CONSTRAINT [FK_BankruptcyCaseCourtId]

	ALTER TABLE [dbo].[BankruptcyCase]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyCaseSigningAttorneyId] FOREIGN KEY([SigningAttorney_id])
	REFERENCES [dbo].[Attorney] ([Id])
	ALTER TABLE [dbo].[BankruptcyCase] CHECK CONSTRAINT [FK_BankruptcyCaseSigningAttorneyId]

	ALTER TABLE [dbo].[OtherBusinessName]  WITH CHECK ADD  CONSTRAINT [FK_OtherBusinessNameCaseId] FOREIGN KEY([BankruptcyCase_id])
	REFERENCES [dbo].[BankruptcyCase] ([Id])
	ALTER TABLE [dbo].[OtherBusinessName] CHECK CONSTRAINT [FK_OtherBusinessNameCaseId]

	ALTER TABLE [dbo].[Participant]  WITH CHECK ADD  CONSTRAINT [FK_ParticipantCaseId] FOREIGN KEY([BankruptcyCase_id])
	REFERENCES [dbo].[BankruptcyCase] ([Id])
	ALTER TABLE [dbo].[Participant] CHECK CONSTRAINT [FK_ParticipantCaseId]

	ALTER TABLE [dbo].[OtherName]  WITH CHECK ADD  CONSTRAINT [FK_OtherNameParticipantId] FOREIGN KEY([Participant_id])
	REFERENCES [dbo].[Participant] ([Id])
	ALTER TABLE [dbo].[OtherName] CHECK CONSTRAINT [FK_OtherNameParticipantId]

	ALTER TABLE [dbo].[BankruptcyAttorney]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyAttorneyCaseId] FOREIGN KEY([BankruptcyCase_id])
	REFERENCES [dbo].[BankruptcyCase] ([Id])
	ALTER TABLE [dbo].[BankruptcyAttorney] CHECK CONSTRAINT [FK_BankruptcyAttorneyCaseId]

	ALTER TABLE [dbo].[Claimant]  WITH CHECK ADD  CONSTRAINT [FK_ClaimantCaseId] FOREIGN KEY([BankruptcyCase_id])
	REFERENCES [dbo].[BankruptcyCase] ([Id])
	ALTER TABLE [dbo].[Claimant] CHECK CONSTRAINT [FK_ClaimantCaseId]

	ALTER TABLE [dbo].[Claimant]  WITH CHECK ADD  CONSTRAINT [FK_ClaimantJurisdictionId] FOREIGN KEY([Jurisdiction_id])
	REFERENCES [dbo].[Jurisdiction] ([Id])
	ALTER TABLE [dbo].[Claimant] CHECK CONSTRAINT [FK_ClaimantJurisdictionId]


	CREATE TABLE [dbo].[BankruptcyCaseEvent](
		[Id] [int] NOT NULL,
		[Event] [nvarchar](255) NULL,
		[Document] [nvarchar](255) NULL,
		[CreateDate] [datetime] NULL,
		[EventDate] [datetime] NULL,
		[Details] [nvarchar](4000) NULL,
		[ReferenceId] [int] NULL,
		[BankruptcyCase_id] [int] NULL,
		[CreatedBy_id] [int] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[BankruptcyCaseEvent]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyCaseEventBankruptcyCaseId] FOREIGN KEY([BankruptcyCase_id])
	REFERENCES [dbo].[BankruptcyCase] ([Id])

	ALTER TABLE [dbo].[BankruptcyCaseEvent] CHECK CONSTRAINT [FK_BankruptcyCaseEventBankruptcyCaseId]

	ALTER TABLE [dbo].[BankruptcyCaseEvent]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyCaseEventCreatedById] FOREIGN KEY([CreatedBy_id])
	REFERENCES [dbo].[User] ([Id])

	ALTER TABLE [dbo].[BankruptcyCaseEvent] CHECK CONSTRAINT [FK_BankruptcyCaseEventCreatedById]

	CREATE TABLE [dbo].[CommonBankruptcyAttorney](
		[Id] [int] NOT NULL,
		[EnterpriseId] [int] NULL,
		[Name] [nvarchar](255) NULL,
		[FirmName] [nvarchar](255) NULL,
		[AddressCareOf] [nvarchar](255) NULL,
		[AddressStreet] [nvarchar](1000) NULL,
		[AddressCity] [nvarchar](255) NULL,
		[AddressState] [nvarchar](255) NULL,
		[AddressZipCode] [nvarchar](255) NULL,
		[AddressZipPlus] [nvarchar](255) NULL,
		[FaxNumber] [nvarchar](255) NULL,
		[FaxExtension] [nvarchar](255) NULL,
		[PhoneNumber] [nvarchar](255) NULL,
		[PhoneExtension] [nvarchar](255) NULL,
		[Email] [nvarchar](255) NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	CREATE TABLE [dbo].[CommonBankruptcyTrustee](
		[Id] [int] NOT NULL,
		[EnterpriseId] [int] NULL,
		[Name] [nvarchar](2000) NULL,
		[AddressCareOf] [nvarchar](255) NULL,
		[AddressStreet] [nvarchar](1000) NULL,
		[AddressCity] [nvarchar](255) NULL,
		[AddressState] [nvarchar](255) NULL,
		[AddressZipCode] [nvarchar](255) NULL,
		[AddressZipPlus] [nvarchar](255) NULL,
		[FaxNumber] [nvarchar](255) NULL,
		[FaxExtension] [nvarchar](255) NULL,
		[PhoneNumber] [nvarchar](255) NULL,
		[PhoneExtension] [nvarchar](255) NULL,
		[Email] [nvarchar](255) NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]


	CREATE TABLE [dbo].[BankruptcyPacerNameCorrection](
		[Id] [int] NOT NULL,
		[PacerName] [nvarchar](2000) NOT NULL,
		[CorrectedName] [nvarchar](2000) NOT NULL,
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	insert into BankruptcyPacerNameCorrection select 1, 'Walter 12,13 OCheskey', 'Walter OCheskey'
	insert into BankruptcyPacerNameCorrection select 2, 'Walter OCheskey1', 'Walter OCheskey'

	ALTER TABLE [dbo].[User]
			ADD [CanChangeBankruptcies] [bit] NOT NULL
			DEFAULT 0 WITH VALUES
	
	exec('
	update [dbo].[User]
		set CanChangeBankruptcies = 1
		where LoginName in (
				''aeridy'',
				''aeridy2'',

				''kcoats'',
				''wbinford'',
				''csheppard'',
				''sshetty'',

				''denise'',
				''kmorriss'',
				''sragsdale'',
				''vickie'',

				''lee'',
				''michael''
			)')

end

