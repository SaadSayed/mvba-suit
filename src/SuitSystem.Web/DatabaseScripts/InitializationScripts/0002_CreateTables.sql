/****** Object:  Table [dbo].[User]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[User](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[FirstName] [nvarchar](255) NULL,
	[Initials] [nvarchar](255) NULL,
	[LastName] [nvarchar](255) NULL,
	[LoginName] [nvarchar](255) NULL,
	[MiddleName] [nvarchar](255) NULL,
	[PreferredName] [nvarchar](255) NULL,
	[MailingAddressCareOf] [nvarchar](255) NULL,
	[MailingAddressStreet] [nvarchar](1000) NULL,
	[MailingAddressCity] [nvarchar](255) NULL,
	[MailingAddressState] [nvarchar](255) NULL,
	[MailingAddressZipCode] [nvarchar](255) NULL,
	[MailingAddressZipPlus] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[UniqueKeys]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[UniqueKeys](
	[NextHighValue] [int] NULL
) ON [PRIMARY]

/****** Object:  Table [dbo].[Office]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Office](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[Name] [nvarchar](255) NULL,
	[OfficeComment] [nvarchar](255) NULL,
	[OfficeType] [nvarchar](255) NULL,
	[MailingAddressCareOf] [nvarchar](255) NULL,
	[MailingAddressStreet] [nvarchar](1000) NULL,
	[MailingAddressCity] [nvarchar](255) NULL,
	[MailingAddressState] [nvarchar](255) NULL,
	[MailingAddressZipCode] [nvarchar](255) NULL,
	[MailingAddressZipPlus] [nvarchar](255) NULL,
	[ShippingAddressCareOf] [nvarchar](255) NULL,
	[ShippingAddressStreet] [nvarchar](1000) NULL,
	[ShippingAddressCity] [nvarchar](255) NULL,
	[ShippingAddressState] [nvarchar](255) NULL,
	[ShippingAddressZipCode] [nvarchar](255) NULL,
	[ShippingAddressZipPlus] [nvarchar](255) NULL,
	[FaxPhoneNumberNumber] [nvarchar](255) NULL,
	[FaxPhoneNumberExtension] [nvarchar](255) NULL,
	[PhoneNumberNumber] [nvarchar](255) NULL,
	[PhoneNumberExtension] [nvarchar](255) NULL,
	[AlternatePhoneNumberNumber] [nvarchar](255) NULL,
	[AlternatePhoneNumberExtension] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[StatisticProblem]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[StatisticProblem](
	[Id] [int] NOT NULL,
	[Description] [nvarchar](255) NOT NULL
) ON [PRIMARY]

/****** Object:  Table [dbo].[TaxCalculationsDetail]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[TaxCalculationsDetail](
	[Case_id] [int] NULL,
	[PropertyAccount_id] [int] NULL,
	[Subjurisdiction_id] [int] NULL,
	[CalcDate] [date] NULL,
	[TaxYear] [int] NULL,
	[BaseTax] [decimal](38, 2) NULL,
	[TotalDue] [decimal](38, 2) NULL
) ON [PRIMARY]

/****** Object:  Table [dbo].[TaxCalculations]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[TaxCalculations](
	[Case_id] [int] NULL,
	[PropertyAccount_id] [int] NULL,
	[Subjurisdiction_id] [int] NULL,
	[CalcDate] [date] NULL,
	[BaseTax] [decimal](38, 2) NULL,
	[TotalDue] [decimal](38, 2) NULL,
	[BaseTaxPerTaxRecords] [decimal](38, 2) NULL,
	[TotalDuePerTaxRecords] [decimal](38, 2) NULL
) ON [PRIMARY]

CREATE NONCLUSTERED INDEX [TaxCalculationIndex] ON [dbo].[TaxCalculations] 
(
	[Case_id] ASC,
	[PropertyAccount_id] ASC,
	[Subjurisdiction_id] ASC,
	[CalcDate] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]

/****** Object:  Table [dbo].[FederalAttorney]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[FederalAttorney](
	[Id] [int] NOT NULL,
	[Division] [nvarchar](255) NULL,
	[District] [nvarchar](255) NULL,
	[CareOf] [nvarchar](255) NULL,
	[Street] [nvarchar](1000) NULL,
	[County] [nvarchar](255) NULL,
	[City] [nvarchar](255) NULL,
	[State] [nvarchar](255) NULL,
	[ZipCode] [nvarchar](255) NULL,
	[ZipPlus] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[LegalAssistant]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[LegalAssistant](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[Name] [nvarchar](255) NULL,
	[Signature] [nvarchar](255) NULL,
	[FirmName] [nvarchar](255) NULL,
	[Active] [bit] NULL,
	[CareOf] [nvarchar](255) NULL,
	[Street] [nvarchar](1000) NULL,
	[City] [nvarchar](255) NULL,
	[State] [nvarchar](255) NULL,
	[ZipCode] [nvarchar](255) NULL,
	[ZipPlus] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[StateCourt]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[StateCourt](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[ContactName] [nvarchar](255) NULL,
	[CourtNumber] [nvarchar](255) NULL,
	[Division] [nvarchar](255) NULL,
	[District] [nvarchar](255) NULL,
	[CourtType] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[PenaltyAndInterestRate]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[PenaltyAndInterestRate](
	[Id] [int] NOT NULL,
	[Name] [nvarchar](255) NULL,
	[EffectiveTaxYear] [int] NULL,
	[PenaltyMonthlyRate] [decimal](19, 5) NULL,
	[PenaltyMaxRate] [decimal](19, 5) NULL,
	[PenaltyRateOffset] [decimal](19, 5) NULL,
	[InterestCalcType] [nvarchar](255) NULL,
	[OldInterestMonthlyRate] [decimal](19, 5) NULL,
	[NewInterestMonthlyRate] [decimal](19, 5) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[CommonDefendant]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[CommonDefendant](
	[Id] [int] NOT NULL,
	[Description] [nvarchar](50) NOT NULL,
	[Alias] [nvarchar](2000) NULL,
	[DefendantType] [nvarchar](255) NULL,
	[Information] [nvarchar](4000) NULL,
	[ServiceType] [nvarchar](255) NULL,
	[SecretaryOfStateType] [nvarchar](255) NULL,
	[ServiceParty] [nvarchar](2000) NULL,
	[ServicePartyType] [nvarchar](255) NULL,
	[Name] [nvarchar](2000) NOT NULL,
	[ServiceAddressCareOf] [nvarchar](255) NULL,
	[ServiceAddressStreet] [nvarchar](1000) NULL,
	[ServiceAddressCounty] [nvarchar](255) NULL,
	[ServiceAddressCity] [nvarchar](255) NULL,
	[ServiceAddressState] [nvarchar](255) NULL,
	[ServiceAddressZipCode] [nvarchar](255) NULL,
	[ServiceAddressZipPlus] [nvarchar](255) NULL,
	[MailingAddressCareOf] [nvarchar](255) NULL,
	[MailingAddressStreet] [nvarchar](1000) NULL,
	[MailingAddressCity] [nvarchar](255) NULL,
	[MailingAddressState] [nvarchar](255) NULL,
	[MailingAddressZipCode] [nvarchar](255) NULL,
	[MailingAddressZipPlus] [nvarchar](255) NULL,
	[PhoneNumber] [nvarchar](255) NULL,
	[PhoneExtension] [nvarchar](255) NULL
) ON [PRIMARY]

/****** Object:  Table [dbo].[Attorney]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Attorney](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[Name] [nvarchar](255) NULL,
	[Signature] [nvarchar](255) NULL,
	[SignatureFont] [nvarchar](255) NULL,
	[BarNumber] [nvarchar](255) NULL,
	[FirmName] [nvarchar](255) NULL,
	[CareOf] [nvarchar](255) NULL,
	[Street] [nvarchar](1000) NULL,
	[City] [nvarchar](255) NULL,
	[State] [nvarchar](255) NULL,
	[ZipCode] [nvarchar](255) NULL,
	[ZipPlus] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[DatabaseScript]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[DatabaseScript](
	[Id] [int] NOT NULL,
	[FileName] [nvarchar](255) NULL,
	[DateExecuted] [datetime] NULL,
	[Hash] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[County]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[County](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[CountySeat] [nvarchar](255) NULL,
	[Name] [nvarchar](255) NULL,
	[TaxMasterName] [nvarchar](255) NULL,
	[TaxMasterTitle] [nvarchar](255) NULL,
	[ServiceOfficer] [nvarchar](255) NULL,
	[FederalAttorney_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[Batch]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Batch](
	[Id] [int] NOT NULL,
	[DateCreated] [datetime] NULL,
	[WorkOrderNumber] [nvarchar](255) NULL,
	[CreatedByUser_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[WorkingSet]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[WorkingSet](
	[Id] [int] NOT NULL,
	[Owner_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[StateCourtCounty]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[StateCourtCounty](
	[County_id] [int] NOT NULL,
	[StateCourt_id] [int] NOT NULL
) ON [PRIMARY]

/****** Object:  Table [dbo].[Newspaper]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Newspaper](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[Name] [nvarchar](255) NULL,
	[Comment] [nvarchar](255) NULL,
	[County_id] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[Clerk]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Clerk](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[ClerkType] [nvarchar](255) NULL,
	[CourtesyTitle] [nvarchar](255) NULL,
	[Name] [nvarchar](255) NULL,
	[County_id] [int] NOT NULL,
	[CareOf] [nvarchar](255) NULL,
	[Street] [nvarchar](1000) NULL,
	[City] [nvarchar](255) NULL,
	[State] [nvarchar](255) NULL,
	[ZipCode] [nvarchar](255) NULL,
	[ZipPlus] [nvarchar](255) NULL,
	[PhoneNumber] [nvarchar](255) NULL,
	[PhoneExtension] [nvarchar](255) NULL,
	[FaxNumber] [nvarchar](255) NULL,
	[FaxExtension] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[Jurisdiction]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Jurisdiction](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[BaseTaxType] [nvarchar](255) NULL,
	[CollectsTitleResearchFee] [bit] NULL,
	[ContractLongName] [nvarchar](255) NULL,
	[ContractSortName] [nvarchar](255) NULL,
	[CreateTaxSchedule] [bit] NULL,
	[GenerateLisPendens] [bit] NULL,
	[JurisdictionCode] [nvarchar](255) NULL,
	[MvbaContactPerson] [nvarchar](255) NULL,
	[PlaintiffLongName] [nvarchar](255) NULL,
	[TaxCollectorName] [nvarchar](255) NULL,
	[TaxCollectorTitle] [nvarchar](255) NULL,
	[TitleResearchFee] [decimal](19, 5) NULL,
	[DisplayOrderNumber] [int] NULL,
	[SubjurisdictionsArePlaintiffs] [bit] NULL,
	[County_id] [int] NULL,
	[BranchOffice_id] [int] NULL,
	[FieldOffice_id] [int] NULL,
	[LetterheadOffice_id] [int] NULL,
	[SuitContactOffice_id] [int] NULL,
	[SigningAttorney_id] [int] NULL,
	[SecondaryAttorney_id] [int] NULL,
	[LegalAssistant_id] [int] NULL,
	[MailingAddressCareOf] [nvarchar](255) NULL,
	[MailingAddressStreet] [nvarchar](1000) NULL,
	[MailingAddressCity] [nvarchar](255) NULL,
	[MailingAddressState] [nvarchar](255) NULL,
	[MailingAddressZipCode] [nvarchar](255) NULL,
	[MailingAddressZipPlus] [nvarchar](255) NULL,
	[SuitAlternatePhoneNumber] [nvarchar](255) NULL,
	[SuitAlternatePhoneExtension] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[Case]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Case](
	[Id] [int] NOT NULL,
	[CauseNumber] [nvarchar](255) NULL,
	[ControlNumber] [nvarchar](255) NULL,
	[CauseListControlNumber] [nvarchar](255) NULL,
	[InActive] [bit] NULL,
	[DateCreated] [datetime] NULL,
	[PlaintiffStyling] [nvarchar](1000) NULL,
	[DefendantStyling] [nvarchar](1000) NULL,
	[FilingCourtType] [nvarchar](255) NULL,
	[FileDate] [datetime] NULL,
	[LatestAmendFileDate] [datetime] NULL,
	[AmendNumber] [int] NULL,
	[JudgmentDate] [datetime] NULL,
	[SuitType] [nvarchar](255) NULL,
	[FilingCounty_id] [int] NULL,
	[FilingCourt_id] [int] NULL,
	[SigningAttorney_id] [int] NULL,
	[SecondaryAttorney_id] [int] NULL,
	[LegalAssistant_id] [int] NULL,
	[BankruptcyNumber] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[Defendant]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Defendant](
	[Id] [int] NOT NULL,
	[Alias] [nvarchar](2000) NULL,
	[DisplayOrderNumber] [int] NULL,
	[BusinessStatus] [nvarchar](255) NULL,
	[BusinessState] [nvarchar](255) NULL,
	[Capacity] [nvarchar](255) NULL,
	[DefendantType] [nvarchar](255) NULL,
	[Information] [nvarchar](4000) NULL,
	[LienReference] [nvarchar](4000) NULL,
	[InActive] [bit] NULL,
	[ServiceType] [nvarchar](255) NULL,
	[SecretaryOfStateType] [nvarchar](255) NULL,
	[ServiceParty] [nvarchar](2000) NULL,
	[ServicePartyType] [nvarchar](255) NULL,
	[Name] [nvarchar](2000) NULL,
	[Case_id] [int] NULL,
	[ServiceAddressCareOf] [nvarchar](255) NULL,
	[ServiceAddressStreet] [nvarchar](1000) NULL,
	[ServiceAddressCounty] [nvarchar](255) NULL,
	[ServiceAddressCity] [nvarchar](255) NULL,
	[ServiceAddressState] [nvarchar](255) NULL,
	[ServiceAddressZipCode] [nvarchar](255) NULL,
	[ServiceAddressZipPlus] [nvarchar](255) NULL,
	[MailingAddressCareOf] [nvarchar](255) NULL,
	[MailingAddressStreet] [nvarchar](1000) NULL,
	[MailingAddressCity] [nvarchar](255) NULL,
	[MailingAddressState] [nvarchar](255) NULL,
	[MailingAddressZipCode] [nvarchar](255) NULL,
	[MailingAddressZipPlus] [nvarchar](255) NULL,
	[PhoneNumber] [nvarchar](255) NULL,
	[PhoneExtension] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[CaseFee]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[CaseFee](
	[Id] [int] NOT NULL,
	[DisplayOrderNumber] [int] NULL,
	[Description] [nvarchar](255) NULL,
	[Payee] [nvarchar](255) NULL,
	[Paid] [bit] NULL,
	[Type] [nvarchar](255) NULL,
	[Amount] [decimal](19, 5) NULL,
	[Case_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[CaseEvent]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[CaseEvent](
	[Id] [int] NOT NULL,
	[Event] [nvarchar](255) NULL,
	[Document] [nvarchar](255) NULL,
	[CreateDate] [datetime] NULL,
	[EventDate] [datetime] NULL,
	[Details] [nvarchar](4000) NULL,
	[ReferenceId] [int] NULL,
	[Case_id] [int] NULL,
	[CreatedBy_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[Answer]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Answer](
	[Id] [int] NOT NULL,
	[AnswerType] [nvarchar](255) NULL,
	[AnswerDate] [datetime] NULL,
	[Case_id] [int] NULL,
	[AttorneyName] [nvarchar](255) NULL,
	[AttorneySignature] [nvarchar](255) NULL,
	[AttorneyBarNumber] [nvarchar](255) NULL,
	[AttorneyFirmName] [nvarchar](255) NULL,
	[AttorneyCareOf] [nvarchar](255) NULL,
	[AttorneyStreet] [nvarchar](1000) NULL,
	[AttorneyCity] [nvarchar](255) NULL,
	[AttorneyState] [nvarchar](255) NULL,
	[AttorneyZipCode] [nvarchar](255) NULL,
	[AttorneyZipPlus] [nvarchar](255) NULL,
	[PhoneNumber] [nvarchar](255) NULL,
	[PhoneExtension] [nvarchar](255) NULL,
	[FaxNumber] [nvarchar](255) NULL,
	[FaxExtension] [nvarchar](255) NULL,
	[Email] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[BatchPropertyAccount]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[BatchPropertyAccount](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[AccountNumber] [nvarchar](255) NULL,
	[AssessedName] [nvarchar](2000) NULL,
	[DeedReference] [nvarchar](2000) NULL,
	[GeoNumber] [nvarchar](255) NULL,
	[PropertyType] [nvarchar](255) NULL,
	[Fee3311LetterSent] [bit] NULL,
	[LegalDescription] [nvarchar](4000) NULL,
	[Jurisdiction_id] [int] NULL,
	[SitusAddressCareOf] [nvarchar](255) NULL,
	[SitusAddressStreet] [nvarchar](1000) NULL,
	[SitusAddressCity] [nvarchar](255) NULL,
	[SitusAddressState] [nvarchar](255) NULL,
	[SitusAddressZipCode] [nvarchar](255) NULL,
	[SitusAddressZipPlus] [nvarchar](255) NULL,
	[OwnerAddressCareOf] [nvarchar](255) NULL,
	[OwnerAddressStreet] [nvarchar](1000) NULL,
	[OwnerAddressCity] [nvarchar](255) NULL,
	[OwnerAddressState] [nvarchar](255) NULL,
	[OwnerAddressZipCode] [nvarchar](255) NULL,
	[OwnerAddressZipPlus] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[JurisdictionCollectionCounties]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[JurisdictionCollectionCounties](
	[County_id] [int] NOT NULL,
	[Jurisdiction_id] [int] NOT NULL
) ON [PRIMARY]

/****** Object:  Table [dbo].[Entity]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Entity](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[ContractLongName] [nvarchar](255) NULL,
	[EntityCode] [nvarchar](255) NULL,
	[IsActive] [bit] NULL,
	[ProcessingSequence] [int] NULL,
	[ContractStatus] [nvarchar](255) NULL,
	[Jurisdiction_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[Tract]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Tract](
	[Id] [int] NOT NULL,
	[AccountNumber] [nvarchar](255) NULL,
	[LegalDescription] [nvarchar](4000) NULL,
	[MarketValue] [decimal](19, 5) NULL,
	[InActive] [bit] NULL,
	[DisplayOrderNumber] [int] NULL,
	[AssessedName] [nvarchar](2000) NULL,
	[DeedReference] [nvarchar](2000) NULL,
	[AccountType] [nvarchar](255) NULL,
	[Case_id] [int] NULL,
	[SitusAddressCareOf] [nvarchar](255) NULL,
	[SitusAddressStreet] [nvarchar](1000) NULL,
	[SitusAddressCity] [nvarchar](255) NULL,
	[SitusAddressState] [nvarchar](255) NULL,
	[SitusAddressZipCode] [nvarchar](255) NULL,
	[SitusAddressZipPlus] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[WorkingSetCase]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[WorkingSetCase](
	[WorkingSet_id] [int] NOT NULL,
	[Case_id] [int] NOT NULL
) ON [PRIMARY]

/****** Object:  Table [dbo].[TractPropertyAccount]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[TractPropertyAccount](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[AccountNumber] [nvarchar](255) NULL,
	[GeoNumber] [nvarchar](255) NULL,
	[AssessedName] [nvarchar](2000) NULL,
	[LegalDescription] [nvarchar](4000) NULL,
	[DeedReference] [nvarchar](2000) NULL,
	[Fee3311LetterSent] [bit] NULL,
	[AccountType] [nvarchar](255) NULL,
	[Tract_id] [int] NULL,
	[Jurisdiction_id] [int] NULL,
	[SitusAddressCareOf] [nvarchar](255) NULL,
	[SitusAddressStreet] [nvarchar](1000) NULL,
	[SitusAddressCity] [nvarchar](255) NULL,
	[SitusAddressState] [nvarchar](255) NULL,
	[SitusAddressZipCode] [nvarchar](255) NULL,
	[SitusAddressZipPlus] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[Subjurisdiction]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Subjurisdiction](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[ContractLongName] [nvarchar](255) NULL,
	[ContractShortName] [nvarchar](255) NULL,
	[ContractSortName] [nvarchar](255) NULL,
	[ContractStatus] [nvarchar](255) NULL,
	[IsClient] [bit] NULL,
	[SuitName] [nvarchar](255) NULL,
	[DisplayOrderNumber] [int] NULL,
	[PenaltyAndInterestRateName] [nvarchar](255) NULL,
	[SubjurisdictionCode] [nvarchar](255) NULL,
	[SelfCollect] [bit] NULL,
	[Jurisdiction_id] [int] NULL,
	[Entity_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[Citation]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Citation](
	[Id] [int] NOT NULL,
	[ServiceType] [nvarchar](255) NULL,
	[Outcome] [nvarchar](255) NULL,
	[Comments] [nvarchar](255) NULL,
	[IssueDate] [datetime] NULL,
	[CitationDate] [datetime] NULL,
	[OutcomeDate] [datetime] NULL,
	[ReturnDate] [datetime] NULL,
	[SecretaryOfStateType] [nvarchar](255) NULL,
	[ServiceAddress] [nvarchar](2000) NULL,
	[ServiceParty] [nvarchar](255) NULL,
	[ServicePartyType] [nvarchar](255) NULL,
	[FirstPublicationDate] [datetime] NULL,
	[SecondPublicationDate] [datetime] NULL,
	[Defendant_id] [int] NULL,
	[Newspaper_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[DefendantTract]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[DefendantTract](
	[Defendant_id] [int] NOT NULL,
	[Tract_id] [int] NOT NULL
) ON [PRIMARY]

/****** Object:  Table [dbo].[DefendantAnswer]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[DefendantAnswer](
	[Answer_id] [int] NOT NULL,
	[Defendant_id] [int] NOT NULL
) ON [PRIMARY]

/****** Object:  Table [dbo].[BatchBatchPropertyAccount]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[BatchBatchPropertyAccount](
	[Batch_id] [int] NOT NULL,
	[BatchPropertyAccount_id] [int] NOT NULL
) ON [PRIMARY]

/****** Object:  Table [dbo].[BatchTaxRecord]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[BatchTaxRecord](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[BaseTax] [decimal](19, 5) NULL,
	[CancelIndicator] [nvarchar](255) NULL,
	[DelinquencyDate] [datetime] NULL,
	[InterestSinkingTax] [decimal](19, 5) NULL,
	[MaintenanceOperationsTax] [decimal](19, 5) NULL,
	[PaidIndicator] [nvarchar](255) NULL,
	[TaxYear] [int] NULL,
	[Subjurisdiction_id] [int] NULL,
	[BatchPropertyAccount_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[JudgmentTaxRecord]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[JudgmentTaxRecord](
	[Id] [int] NOT NULL,
	[BaseTax] [decimal](19, 5) NULL,
	[DisplayOrderNumber] [int] NULL,
	[FeeDue] [decimal](19, 5) NULL,
	[FeeSource] [nvarchar](255) NULL,
	[InterestDue] [decimal](19, 5) NULL,
	[InterestSinkingTax] [decimal](19, 5) NULL,
	[MaintenanceOperationsTax] [decimal](19, 5) NULL,
	[PenaltyDue] [decimal](19, 5) NULL,
	[TaxYear] [int] NULL,
	[TotalDue] [decimal](19, 5) NULL,
	[Subjurisdiction_id] [int] NULL,
	[TractPropertyAccount_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[Party]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Party](
	[Id] [int] NOT NULL,
	[Name] [nvarchar](2000) NULL,
	[ClientType] [nvarchar](255) NULL,
	[DisplayOrderNumber] [int] NULL,
	[InActive] [bit] NULL,
	[PartyType] [nvarchar](255) NULL,
	[Case_id] [int] NULL,
	[ClientSubjurisdiction_id] [int] NULL,
	[ExternalAttorneyName] [nvarchar](255) NULL,
	[ExternalAttorneySignature] [nvarchar](255) NULL,
	[ExternalAttorneyBarNumber] [nvarchar](255) NULL,
	[ExternalAttorneyFirmName] [nvarchar](255) NULL,
	[ExternalAttorneyCareOf] [nvarchar](255) NULL,
	[ExternalAttorneyStreet] [nvarchar](1000) NULL,
	[ExternalAttorneyCity] [nvarchar](255) NULL,
	[ExternalAttorneyState] [nvarchar](255) NULL,
	[ExternalAttorneyZipCode] [nvarchar](255) NULL,
	[ExternalAttorneyZipPlus] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[SubjurisdictionCollectionFee]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[SubjurisdictionCollectionFee](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[EffectiveYear] [int] NULL,
	[CollectionFeeRate] [decimal](19, 5) NULL,
	[Subjurisdiction_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[TractTaxRecord]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[TractTaxRecord](
	[Id] [int] NOT NULL,
	[BaseTax] [decimal](19, 5) NULL,
	[CancelIndicator] [nvarchar](255) NULL,
	[DelinquencyDate] [datetime] NULL,
	[InterestSinkingTax] [decimal](19, 5) NULL,
	[MaintenanceOperationsTax] [decimal](19, 5) NULL,
	[PaidIndicator] [nvarchar](255) NULL,
	[TaxYear] [int] NULL,
	[Subjurisdiction_id] [int] NULL,
	[TractPropertyAccount_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[Statistic]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Statistic](
	[Id] [int] NOT NULL,
	[BaseTax] [decimal](19, 5) NULL,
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
	[PropertyAccount_id] [int] NULL,
	[Subjurisdiction_id] [int] NULL,
	[LetterType] [nvarchar](255) NULL,
	[StatisticProblemId] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  Table [dbo].[NonMvbaClientTract]    Script Date: 07/19/2011 16:22:32 ******/
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[NonMvbaClientTract](
	[Id] [int] NOT NULL,
	[TaxYear] [nvarchar](255) NULL,
	[TotalDue] [decimal](19, 5) NULL,
	[Tract_id] [int] NULL,
	[Party_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

/****** Object:  ForeignKey [FK_CountyFederalAttorneyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[County]  WITH CHECK ADD  CONSTRAINT [FK_CountyFederalAttorneyId] FOREIGN KEY([FederalAttorney_id])
REFERENCES [dbo].[FederalAttorney] ([Id])

ALTER TABLE [dbo].[County] CHECK CONSTRAINT [FK_CountyFederalAttorneyId]

/****** Object:  ForeignKey [FK_BatchCreatedByUserId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Batch]  WITH CHECK ADD  CONSTRAINT [FK_BatchCreatedByUserId] FOREIGN KEY([CreatedByUser_id])
REFERENCES [dbo].[User] ([Id])

ALTER TABLE [dbo].[Batch] CHECK CONSTRAINT [FK_BatchCreatedByUserId]

/****** Object:  ForeignKey [FK_WorkingSetOwnerId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[WorkingSet]  WITH CHECK ADD  CONSTRAINT [FK_WorkingSetOwnerId] FOREIGN KEY([Owner_id])
REFERENCES [dbo].[User] ([Id])

ALTER TABLE [dbo].[WorkingSet] CHECK CONSTRAINT [FK_WorkingSetOwnerId]

/****** Object:  ForeignKey [FK_StateCourtCountyCountyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[StateCourtCounty]  WITH CHECK ADD  CONSTRAINT [FK_StateCourtCountyCountyId] FOREIGN KEY([County_id])
REFERENCES [dbo].[County] ([Id])

ALTER TABLE [dbo].[StateCourtCounty] CHECK CONSTRAINT [FK_StateCourtCountyCountyId]

/****** Object:  ForeignKey [FK_StateCourtCountyStateCourtId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[StateCourtCounty]  WITH CHECK ADD  CONSTRAINT [FK_StateCourtCountyStateCourtId] FOREIGN KEY([StateCourt_id])
REFERENCES [dbo].[StateCourt] ([Id])

ALTER TABLE [dbo].[StateCourtCounty] CHECK CONSTRAINT [FK_StateCourtCountyStateCourtId]

/****** Object:  ForeignKey [FK_NewspaperCountyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Newspaper]  WITH CHECK ADD  CONSTRAINT [FK_NewspaperCountyId] FOREIGN KEY([County_id])
REFERENCES [dbo].[County] ([Id])

ALTER TABLE [dbo].[Newspaper] CHECK CONSTRAINT [FK_NewspaperCountyId]

/****** Object:  ForeignKey [FK_ClerkCountyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Clerk]  WITH CHECK ADD  CONSTRAINT [FK_ClerkCountyId] FOREIGN KEY([County_id])
REFERENCES [dbo].[County] ([Id])

ALTER TABLE [dbo].[Clerk] CHECK CONSTRAINT [FK_ClerkCountyId]

/****** Object:  ForeignKey [FK_JurisdictionBranchOfficeId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Jurisdiction]  WITH CHECK ADD  CONSTRAINT [FK_JurisdictionBranchOfficeId] FOREIGN KEY([BranchOffice_id])
REFERENCES [dbo].[Office] ([Id])

ALTER TABLE [dbo].[Jurisdiction] CHECK CONSTRAINT [FK_JurisdictionBranchOfficeId]

/****** Object:  ForeignKey [FK_JurisdictionCountyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Jurisdiction]  WITH CHECK ADD  CONSTRAINT [FK_JurisdictionCountyId] FOREIGN KEY([County_id])
REFERENCES [dbo].[County] ([Id])

ALTER TABLE [dbo].[Jurisdiction] CHECK CONSTRAINT [FK_JurisdictionCountyId]

/****** Object:  ForeignKey [FK_JurisdictionFieldOfficeId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Jurisdiction]  WITH CHECK ADD  CONSTRAINT [FK_JurisdictionFieldOfficeId] FOREIGN KEY([FieldOffice_id])
REFERENCES [dbo].[Office] ([Id])

ALTER TABLE [dbo].[Jurisdiction] CHECK CONSTRAINT [FK_JurisdictionFieldOfficeId]

/****** Object:  ForeignKey [FK_JurisdictionLegalAssistantId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Jurisdiction]  WITH CHECK ADD  CONSTRAINT [FK_JurisdictionLegalAssistantId] FOREIGN KEY([LegalAssistant_id])
REFERENCES [dbo].[LegalAssistant] ([Id])

ALTER TABLE [dbo].[Jurisdiction] CHECK CONSTRAINT [FK_JurisdictionLegalAssistantId]

/****** Object:  ForeignKey [FK_JurisdictionLetterheadOfficeId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Jurisdiction]  WITH CHECK ADD  CONSTRAINT [FK_JurisdictionLetterheadOfficeId] FOREIGN KEY([LetterheadOffice_id])
REFERENCES [dbo].[Office] ([Id])

ALTER TABLE [dbo].[Jurisdiction] CHECK CONSTRAINT [FK_JurisdictionLetterheadOfficeId]

/****** Object:  ForeignKey [FK_JurisdictionSecondaryAttorneyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Jurisdiction]  WITH CHECK ADD  CONSTRAINT [FK_JurisdictionSecondaryAttorneyId] FOREIGN KEY([SecondaryAttorney_id])
REFERENCES [dbo].[Attorney] ([Id])

ALTER TABLE [dbo].[Jurisdiction] CHECK CONSTRAINT [FK_JurisdictionSecondaryAttorneyId]

/****** Object:  ForeignKey [FK_JurisdictionSigningAttorneyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Jurisdiction]  WITH CHECK ADD  CONSTRAINT [FK_JurisdictionSigningAttorneyId] FOREIGN KEY([SigningAttorney_id])
REFERENCES [dbo].[Attorney] ([Id])

ALTER TABLE [dbo].[Jurisdiction] CHECK CONSTRAINT [FK_JurisdictionSigningAttorneyId]

/****** Object:  ForeignKey [FK_JurisdictionSuitContactOfficeId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Jurisdiction]  WITH CHECK ADD  CONSTRAINT [FK_JurisdictionSuitContactOfficeId] FOREIGN KEY([SuitContactOffice_id])
REFERENCES [dbo].[Office] ([Id])

ALTER TABLE [dbo].[Jurisdiction] CHECK CONSTRAINT [FK_JurisdictionSuitContactOfficeId]

/****** Object:  ForeignKey [FK_CaseFilingCountyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Case]  WITH CHECK ADD  CONSTRAINT [FK_CaseFilingCountyId] FOREIGN KEY([FilingCounty_id])
REFERENCES [dbo].[County] ([Id])

ALTER TABLE [dbo].[Case] CHECK CONSTRAINT [FK_CaseFilingCountyId]

/****** Object:  ForeignKey [FK_CaseFilingCourtId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Case]  WITH CHECK ADD  CONSTRAINT [FK_CaseFilingCourtId] FOREIGN KEY([FilingCourt_id])
REFERENCES [dbo].[StateCourt] ([Id])

ALTER TABLE [dbo].[Case] CHECK CONSTRAINT [FK_CaseFilingCourtId]

/****** Object:  ForeignKey [FK_CaseLegalAssistantId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Case]  WITH CHECK ADD  CONSTRAINT [FK_CaseLegalAssistantId] FOREIGN KEY([LegalAssistant_id])
REFERENCES [dbo].[LegalAssistant] ([Id])

ALTER TABLE [dbo].[Case] CHECK CONSTRAINT [FK_CaseLegalAssistantId]

/****** Object:  ForeignKey [FK_CaseSecondaryAttorneyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Case]  WITH CHECK ADD  CONSTRAINT [FK_CaseSecondaryAttorneyId] FOREIGN KEY([SecondaryAttorney_id])
REFERENCES [dbo].[Attorney] ([Id])

ALTER TABLE [dbo].[Case] CHECK CONSTRAINT [FK_CaseSecondaryAttorneyId]

/****** Object:  ForeignKey [FK_CaseSigningAttorneyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Case]  WITH CHECK ADD  CONSTRAINT [FK_CaseSigningAttorneyId] FOREIGN KEY([SigningAttorney_id])
REFERENCES [dbo].[Attorney] ([Id])

ALTER TABLE [dbo].[Case] CHECK CONSTRAINT [FK_CaseSigningAttorneyId]

/****** Object:  ForeignKey [FK_DefendantCaseId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Defendant]  WITH CHECK ADD  CONSTRAINT [FK_DefendantCaseId] FOREIGN KEY([Case_id])
REFERENCES [dbo].[Case] ([Id])

ALTER TABLE [dbo].[Defendant] CHECK CONSTRAINT [FK_DefendantCaseId]

/****** Object:  ForeignKey [FK_CaseFeeCaseId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[CaseFee]  WITH CHECK ADD  CONSTRAINT [FK_CaseFeeCaseId] FOREIGN KEY([Case_id])
REFERENCES [dbo].[Case] ([Id])

ALTER TABLE [dbo].[CaseFee] CHECK CONSTRAINT [FK_CaseFeeCaseId]

/****** Object:  ForeignKey [FK_CaseEventCaseId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[CaseEvent]  WITH CHECK ADD  CONSTRAINT [FK_CaseEventCaseId] FOREIGN KEY([Case_id])
REFERENCES [dbo].[Case] ([Id])

ALTER TABLE [dbo].[CaseEvent] CHECK CONSTRAINT [FK_CaseEventCaseId]

/****** Object:  ForeignKey [FK_CaseEventCreatedById]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[CaseEvent]  WITH CHECK ADD  CONSTRAINT [FK_CaseEventCreatedById] FOREIGN KEY([CreatedBy_id])
REFERENCES [dbo].[User] ([Id])

ALTER TABLE [dbo].[CaseEvent] CHECK CONSTRAINT [FK_CaseEventCreatedById]

/****** Object:  ForeignKey [FK_AnswerCaseId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Answer]  WITH CHECK ADD  CONSTRAINT [FK_AnswerCaseId] FOREIGN KEY([Case_id])
REFERENCES [dbo].[Case] ([Id])

ALTER TABLE [dbo].[Answer] CHECK CONSTRAINT [FK_AnswerCaseId]

/****** Object:  ForeignKey [FK_BatchPropertyAccountJurisdictionId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[BatchPropertyAccount]  WITH CHECK ADD  CONSTRAINT [FK_BatchPropertyAccountJurisdictionId] FOREIGN KEY([Jurisdiction_id])
REFERENCES [dbo].[Jurisdiction] ([Id])

ALTER TABLE [dbo].[BatchPropertyAccount] CHECK CONSTRAINT [FK_BatchPropertyAccountJurisdictionId]

/****** Object:  ForeignKey [FK_JurisdictionCollectionCountiesCountyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[JurisdictionCollectionCounties]  WITH CHECK ADD  CONSTRAINT [FK_JurisdictionCollectionCountiesCountyId] FOREIGN KEY([County_id])
REFERENCES [dbo].[County] ([Id])

ALTER TABLE [dbo].[JurisdictionCollectionCounties] CHECK CONSTRAINT [FK_JurisdictionCollectionCountiesCountyId]

/****** Object:  ForeignKey [FK_JurisdictionCollectionCountiesJurisdictionId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[JurisdictionCollectionCounties]  WITH CHECK ADD  CONSTRAINT [FK_JurisdictionCollectionCountiesJurisdictionId] FOREIGN KEY([Jurisdiction_id])
REFERENCES [dbo].[Jurisdiction] ([Id])

ALTER TABLE [dbo].[JurisdictionCollectionCounties] CHECK CONSTRAINT [FK_JurisdictionCollectionCountiesJurisdictionId]

/****** Object:  ForeignKey [FK_EntityJurisdictionId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Entity]  WITH CHECK ADD  CONSTRAINT [FK_EntityJurisdictionId] FOREIGN KEY([Jurisdiction_id])
REFERENCES [dbo].[Jurisdiction] ([Id])

ALTER TABLE [dbo].[Entity] CHECK CONSTRAINT [FK_EntityJurisdictionId]

/****** Object:  ForeignKey [FK_TractCaseId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Tract]  WITH CHECK ADD  CONSTRAINT [FK_TractCaseId] FOREIGN KEY([Case_id])
REFERENCES [dbo].[Case] ([Id])

ALTER TABLE [dbo].[Tract] CHECK CONSTRAINT [FK_TractCaseId]

/****** Object:  ForeignKey [FK_WorkingSetCaseWorkingSetId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[WorkingSetCase]  WITH CHECK ADD  CONSTRAINT [FK_WorkingSetCaseWorkingSetId] FOREIGN KEY([WorkingSet_id])
REFERENCES [dbo].[WorkingSet] ([Id])

ALTER TABLE [dbo].[WorkingSetCase] CHECK CONSTRAINT [FK_WorkingSetCaseWorkingSetId]

/****** Object:  ForeignKey [FKD5CED5D7ECACAFB8]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[WorkingSetCase]  WITH CHECK ADD  CONSTRAINT [FKD5CED5D7ECACAFB8] FOREIGN KEY([Case_id])
REFERENCES [dbo].[Case] ([Id])

ALTER TABLE [dbo].[WorkingSetCase] CHECK CONSTRAINT [FKD5CED5D7ECACAFB8]

/****** Object:  ForeignKey [FK_TractPropertyAccountJurisdictionId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[TractPropertyAccount]  WITH CHECK ADD  CONSTRAINT [FK_TractPropertyAccountJurisdictionId] FOREIGN KEY([Jurisdiction_id])
REFERENCES [dbo].[Jurisdiction] ([Id])

ALTER TABLE [dbo].[TractPropertyAccount] CHECK CONSTRAINT [FK_TractPropertyAccountJurisdictionId]

/****** Object:  ForeignKey [FK_TractPropertyAccountTractId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[TractPropertyAccount]  WITH CHECK ADD  CONSTRAINT [FK_TractPropertyAccountTractId] FOREIGN KEY([Tract_id])
REFERENCES [dbo].[Tract] ([Id])

ALTER TABLE [dbo].[TractPropertyAccount] CHECK CONSTRAINT [FK_TractPropertyAccountTractId]

/****** Object:  ForeignKey [FK_SubjurisdictionEntityId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Subjurisdiction]  WITH CHECK ADD  CONSTRAINT [FK_SubjurisdictionEntityId] FOREIGN KEY([Entity_id])
REFERENCES [dbo].[Entity] ([Id])

ALTER TABLE [dbo].[Subjurisdiction] CHECK CONSTRAINT [FK_SubjurisdictionEntityId]

/****** Object:  ForeignKey [FK_SubjurisdictionJurisdictionId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Subjurisdiction]  WITH CHECK ADD  CONSTRAINT [FK_SubjurisdictionJurisdictionId] FOREIGN KEY([Jurisdiction_id])
REFERENCES [dbo].[Jurisdiction] ([Id])

ALTER TABLE [dbo].[Subjurisdiction] CHECK CONSTRAINT [FK_SubjurisdictionJurisdictionId]

/****** Object:  ForeignKey [FK_CitationDefendantId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Citation]  WITH CHECK ADD  CONSTRAINT [FK_CitationDefendantId] FOREIGN KEY([Defendant_id])
REFERENCES [dbo].[Defendant] ([Id])

ALTER TABLE [dbo].[Citation] CHECK CONSTRAINT [FK_CitationDefendantId]

/****** Object:  ForeignKey [FK_CitationNewspaperId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Citation]  WITH CHECK ADD  CONSTRAINT [FK_CitationNewspaperId] FOREIGN KEY([Newspaper_id])
REFERENCES [dbo].[Newspaper] ([Id])

ALTER TABLE [dbo].[Citation] CHECK CONSTRAINT [FK_CitationNewspaperId]

/****** Object:  ForeignKey [FK_DefendantTractDefendantId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[DefendantTract]  WITH CHECK ADD  CONSTRAINT [FK_DefendantTractDefendantId] FOREIGN KEY([Defendant_id])
REFERENCES [dbo].[Defendant] ([Id])

ALTER TABLE [dbo].[DefendantTract] CHECK CONSTRAINT [FK_DefendantTractDefendantId]

/****** Object:  ForeignKey [FK_DefendantTractTractId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[DefendantTract]  WITH CHECK ADD  CONSTRAINT [FK_DefendantTractTractId] FOREIGN KEY([Tract_id])
REFERENCES [dbo].[Tract] ([Id])

ALTER TABLE [dbo].[DefendantTract] CHECK CONSTRAINT [FK_DefendantTractTractId]

/****** Object:  ForeignKey [FK_DefendantAnswerAnswerId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[DefendantAnswer]  WITH CHECK ADD  CONSTRAINT [FK_DefendantAnswerAnswerId] FOREIGN KEY([Answer_id])
REFERENCES [dbo].[Answer] ([Id])

ALTER TABLE [dbo].[DefendantAnswer] CHECK CONSTRAINT [FK_DefendantAnswerAnswerId]

/****** Object:  ForeignKey [FK_DefendantAnswerDefendantId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[DefendantAnswer]  WITH CHECK ADD  CONSTRAINT [FK_DefendantAnswerDefendantId] FOREIGN KEY([Defendant_id])
REFERENCES [dbo].[Defendant] ([Id])

ALTER TABLE [dbo].[DefendantAnswer] CHECK CONSTRAINT [FK_DefendantAnswerDefendantId]

/****** Object:  ForeignKey [FK_BatchBatchPropertyAccountBatchId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[BatchBatchPropertyAccount]  WITH CHECK ADD  CONSTRAINT [FK_BatchBatchPropertyAccountBatchId] FOREIGN KEY([Batch_id])
REFERENCES [dbo].[Batch] ([Id])

ALTER TABLE [dbo].[BatchBatchPropertyAccount] CHECK CONSTRAINT [FK_BatchBatchPropertyAccountBatchId]

/****** Object:  ForeignKey [FK_BatchBatchPropertyAccountBatchPropertyAccountId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[BatchBatchPropertyAccount]  WITH CHECK ADD  CONSTRAINT [FK_BatchBatchPropertyAccountBatchPropertyAccountId] FOREIGN KEY([BatchPropertyAccount_id])
REFERENCES [dbo].[BatchPropertyAccount] ([Id])

ALTER TABLE [dbo].[BatchBatchPropertyAccount] CHECK CONSTRAINT [FK_BatchBatchPropertyAccountBatchPropertyAccountId]

/****** Object:  ForeignKey [FK_BatchTaxRecordBatchPropertyAccountId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[BatchTaxRecord]  WITH CHECK ADD  CONSTRAINT [FK_BatchTaxRecordBatchPropertyAccountId] FOREIGN KEY([BatchPropertyAccount_id])
REFERENCES [dbo].[BatchPropertyAccount] ([Id])

ALTER TABLE [dbo].[BatchTaxRecord] CHECK CONSTRAINT [FK_BatchTaxRecordBatchPropertyAccountId]

/****** Object:  ForeignKey [FK_BatchTaxRecordSubjurisdictionId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[BatchTaxRecord]  WITH CHECK ADD  CONSTRAINT [FK_BatchTaxRecordSubjurisdictionId] FOREIGN KEY([Subjurisdiction_id])
REFERENCES [dbo].[Subjurisdiction] ([Id])

ALTER TABLE [dbo].[BatchTaxRecord] CHECK CONSTRAINT [FK_BatchTaxRecordSubjurisdictionId]

/****** Object:  ForeignKey [FK_JudgmentTaxRecordSubjurisdictionId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[JudgmentTaxRecord]  WITH CHECK ADD  CONSTRAINT [FK_JudgmentTaxRecordSubjurisdictionId] FOREIGN KEY([Subjurisdiction_id])
REFERENCES [dbo].[Subjurisdiction] ([Id])

ALTER TABLE [dbo].[JudgmentTaxRecord] CHECK CONSTRAINT [FK_JudgmentTaxRecordSubjurisdictionId]

/****** Object:  ForeignKey [FK_JudgmentTaxRecordTractPropertyAccountId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[JudgmentTaxRecord]  WITH CHECK ADD  CONSTRAINT [FK_JudgmentTaxRecordTractPropertyAccountId] FOREIGN KEY([TractPropertyAccount_id])
REFERENCES [dbo].[TractPropertyAccount] ([Id])

ALTER TABLE [dbo].[JudgmentTaxRecord] CHECK CONSTRAINT [FK_JudgmentTaxRecordTractPropertyAccountId]

/****** Object:  ForeignKey [FK_PartyCaseId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Party]  WITH CHECK ADD  CONSTRAINT [FK_PartyCaseId] FOREIGN KEY([Case_id])
REFERENCES [dbo].[Case] ([Id])

ALTER TABLE [dbo].[Party] CHECK CONSTRAINT [FK_PartyCaseId]

/****** Object:  ForeignKey [FK_PartyClientSubjurisdictionId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Party]  WITH CHECK ADD  CONSTRAINT [FK_PartyClientSubjurisdictionId] FOREIGN KEY([ClientSubjurisdiction_id])
REFERENCES [dbo].[Subjurisdiction] ([Id])

ALTER TABLE [dbo].[Party] CHECK CONSTRAINT [FK_PartyClientSubjurisdictionId]

/****** Object:  ForeignKey [FK_SubjurisdictionCollectionFeeSubjurisdictionId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[SubjurisdictionCollectionFee]  WITH CHECK ADD  CONSTRAINT [FK_SubjurisdictionCollectionFeeSubjurisdictionId] FOREIGN KEY([Subjurisdiction_id])
REFERENCES [dbo].[Subjurisdiction] ([Id])

ALTER TABLE [dbo].[SubjurisdictionCollectionFee] CHECK CONSTRAINT [FK_SubjurisdictionCollectionFeeSubjurisdictionId]

/****** Object:  ForeignKey [FK_TractTaxRecordSubjurisdictionId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[TractTaxRecord]  WITH CHECK ADD  CONSTRAINT [FK_TractTaxRecordSubjurisdictionId] FOREIGN KEY([Subjurisdiction_id])
REFERENCES [dbo].[Subjurisdiction] ([Id])

ALTER TABLE [dbo].[TractTaxRecord] CHECK CONSTRAINT [FK_TractTaxRecordSubjurisdictionId]

/****** Object:  ForeignKey [FK_TractTaxRecordTractPropertyAccountId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[TractTaxRecord]  WITH CHECK ADD  CONSTRAINT [FK_TractTaxRecordTractPropertyAccountId] FOREIGN KEY([TractPropertyAccount_id])
REFERENCES [dbo].[TractPropertyAccount] ([Id])

ALTER TABLE [dbo].[TractTaxRecord] CHECK CONSTRAINT [FK_TractTaxRecordTractPropertyAccountId]

/****** Object:  ForeignKey [FK_StatisticCaseAttorneyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Statistic]  WITH CHECK ADD  CONSTRAINT [FK_StatisticCaseAttorneyId] FOREIGN KEY([CaseAttorney_id])
REFERENCES [dbo].[Attorney] ([Id])

ALTER TABLE [dbo].[Statistic] CHECK CONSTRAINT [FK_StatisticCaseAttorneyId]

/****** Object:  ForeignKey [FK_StatisticCaseId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Statistic]  WITH CHECK ADD  CONSTRAINT [FK_StatisticCaseId] FOREIGN KEY([Case_id])
REFERENCES [dbo].[Case] ([Id])

ALTER TABLE [dbo].[Statistic] CHECK CONSTRAINT [FK_StatisticCaseId]

/****** Object:  ForeignKey [FK_StatisticCaseLegalAssistantId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Statistic]  WITH CHECK ADD  CONSTRAINT [FK_StatisticCaseLegalAssistantId] FOREIGN KEY([CaseLegalAssistant_id])
REFERENCES [dbo].[LegalAssistant] ([Id])

ALTER TABLE [dbo].[Statistic] CHECK CONSTRAINT [FK_StatisticCaseLegalAssistantId]

/****** Object:  ForeignKey [FK_StatisticDefendantId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Statistic]  WITH CHECK ADD  CONSTRAINT [FK_StatisticDefendantId] FOREIGN KEY([Defendant_id])
REFERENCES [dbo].[Defendant] ([Id])

ALTER TABLE [dbo].[Statistic] CHECK CONSTRAINT [FK_StatisticDefendantId]

/****** Object:  ForeignKey [FK_StatisticOperatorId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Statistic]  WITH CHECK ADD  CONSTRAINT [FK_StatisticOperatorId] FOREIGN KEY([Operator_id])
REFERENCES [dbo].[User] ([Id])

ALTER TABLE [dbo].[Statistic] CHECK CONSTRAINT [FK_StatisticOperatorId]

/****** Object:  ForeignKey [FK_StatisticPropertyAccountId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Statistic]  WITH CHECK ADD  CONSTRAINT [FK_StatisticPropertyAccountId] FOREIGN KEY([PropertyAccount_id])
REFERENCES [dbo].[TractPropertyAccount] ([Id])

ALTER TABLE [dbo].[Statistic] CHECK CONSTRAINT [FK_StatisticPropertyAccountId]

/****** Object:  ForeignKey [FK_StatisticSubjurisdictionId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[Statistic]  WITH CHECK ADD  CONSTRAINT [FK_StatisticSubjurisdictionId] FOREIGN KEY([Subjurisdiction_id])
REFERENCES [dbo].[Subjurisdiction] ([Id])

ALTER TABLE [dbo].[Statistic] CHECK CONSTRAINT [FK_StatisticSubjurisdictionId]

/****** Object:  ForeignKey [FK_NonMvbaClientTractPartyId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[NonMvbaClientTract]  WITH CHECK ADD  CONSTRAINT [FK_NonMvbaClientTractPartyId] FOREIGN KEY([Party_id])
REFERENCES [dbo].[Party] ([Id])

ALTER TABLE [dbo].[NonMvbaClientTract] CHECK CONSTRAINT [FK_NonMvbaClientTractPartyId]

/****** Object:  ForeignKey [FK_NonMvbaClientTractTractId]    Script Date: 07/19/2011 16:22:32 ******/
ALTER TABLE [dbo].[NonMvbaClientTract]  WITH CHECK ADD  CONSTRAINT [FK_NonMvbaClientTractTractId] FOREIGN KEY([Tract_id])
REFERENCES [dbo].[Tract] ([Id])

ALTER TABLE [dbo].[NonMvbaClientTract] CHECK CONSTRAINT [FK_NonMvbaClientTractTractId]

