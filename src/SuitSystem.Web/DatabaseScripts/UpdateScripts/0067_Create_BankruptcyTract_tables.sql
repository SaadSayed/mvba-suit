
IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='BankruptcyTract'
)
begin

CREATE TABLE [dbo].[BankruptcyTract](
	[Id] [int] NOT NULL,
	[AccountNumber] [nvarchar](255) NULL,
	[LegalDescription] [nvarchar](4000) NULL,
	[DisplayOrderNumber] [int] NULL,
	[AssessedName] [nvarchar](2000) NULL,
	[AccountType] [nvarchar](255) NULL,
	[BankruptcyCase_id] [int] NULL,
	[Inactive] [bit] NULL,
	[SitusAddressCareOf] [nvarchar](255) NULL,
	[SitusAddressStreet] [nvarchar](1000) NULL,
	[SitusAddressCity] [nvarchar](255) NULL,
	[SitusAddressState] [nvarchar](255) NULL,
	[SitusAddressZipCode] [nvarchar](255) NULL,
	[SitusAddressZipPlus] [nvarchar](255) NULL
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[BankruptcyPropertyAccount](
	[Id] [int] NOT NULL,
	[EnterpriseId] [int] NULL,
	[AccountNumber] [nvarchar](255) NULL,
	[GeoNumber] [nvarchar](255) NULL,
	[AssessedName] [nvarchar](2000) NULL,
	[LegalDescription] [nvarchar](4000) NULL,
	[Fee3311LetterSent] [bit] NULL,
	[AccountType] [nvarchar](255) NULL,
	[BankruptcyTract_id] [int] NULL,
	[Jurisdiction_id] [int] NULL,
	[SitusAddressCareOf] [nvarchar](255) NULL,
	[SitusAddressStreet] [nvarchar](1000) NULL,
	[SitusAddressCity] [nvarchar](255) NULL,
	[SitusAddressState] [nvarchar](255) NULL,
	[SitusAddressZipCode] [nvarchar](255) NULL,
	[SitusAddressZipPlus] [nvarchar](255) NULL
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[BankruptcyTaxRecord](
	[Id] [int] NOT NULL,
	[BaseTax] [decimal](19, 5) NULL,
	[CancelIndicator] [nvarchar](255) NULL,
	[DelinquencyDate] [datetime] NULL,
	[InterestSinkingTax] [decimal](19, 5) NULL,
	[MaintenanceOperationsTax] [decimal](19, 5) NULL,
	[PaidIndicator] [nvarchar](255) NULL,
	[TaxYear] [int] NULL,
	[Subjurisdiction_id] [int] NULL,
	[BankruptcyPropertyAccount_id] [int] NULL,
	[IsEstimate] [bit] NOT NULL
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[BankruptcyClaimTaxRecord](
	[Id] [int] NOT NULL,
	[BaseTax] [decimal](19, 5) NULL,
	[InterestSinkingTax] [decimal](19, 5) NULL,
	[MaintenanceOperationsTax] [decimal](19, 5) NULL,
	[TaxYear] [int] NULL,
	[Subjurisdiction_id] [int] NULL,
	[BankruptcyPropertyAccount_id] [int] NULL,
	[FeeDue] [decimal](19, 5) NULL,
	[FeeSource] [nvarchar](255) NULL,
	[InterestDue] [decimal](19, 5) NULL,
	[PenaltyDue] [decimal](19, 5) NULL,	
	[TotalDue] [decimal](19, 5) NULL,
	[DueDate] [datetime] NULL,
	[IsEstimate] [bit] NOT NULL,
	[ClaimType] [nvarchar](255) NULL
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

CREATE TABLE [dbo].[BankruptcyClaim](
	[Id] [int] NOT NULL,
	[BaseTax] [decimal](19, 5) NULL,
	[BankruptcyPropertyAccount_id] [int] NULL,
	[TotalDue] [decimal](19, 5) NULL,
	[BankruptcyCaseEvent_id] [int] NULL,
	[Claimant_id] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[BankruptcyTract]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyTractCaseId] FOREIGN KEY([BankruptcyCase_id])
REFERENCES [dbo].[BankruptcyCase] ([Id])
ALTER TABLE [dbo].[BankruptcyTract] CHECK CONSTRAINT [FK_BankruptcyTractCaseId]

ALTER TABLE [dbo].[BankruptcyPropertyAccount]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyPropertyAccountJurisdictionId] FOREIGN KEY([Jurisdiction_id])
REFERENCES [dbo].[Jurisdiction] ([Id])
ALTER TABLE [dbo].[BankruptcyPropertyAccount] CHECK CONSTRAINT [FK_BankruptcyPropertyAccountJurisdictionId]

ALTER TABLE [dbo].[BankruptcyPropertyAccount]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyPropertyAccountBankruptcyTractId] FOREIGN KEY([BankruptcyTract_id])
REFERENCES [dbo].[BankruptcyTract] ([Id])
ALTER TABLE [dbo].[BankruptcyPropertyAccount] CHECK CONSTRAINT [FK_BankruptcyPropertyAccountBankruptcyTractId]

ALTER TABLE [dbo].[BankruptcyTaxRecord]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyTaxRecordSubjurisdictionId] FOREIGN KEY([Subjurisdiction_id])
REFERENCES [dbo].[Subjurisdiction] ([Id])
ALTER TABLE [dbo].[BankruptcyTaxRecord] CHECK CONSTRAINT [FK_BankruptcyTaxRecordSubjurisdictionId]

ALTER TABLE [dbo].[BankruptcyTaxRecord]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyTaxRecordBankruptcyPropertyAccountId] FOREIGN KEY([BankruptcyPropertyAccount_id])
REFERENCES [dbo].[BankruptcyPropertyAccount] ([Id])
ALTER TABLE [dbo].[BankruptcyTaxRecord] CHECK CONSTRAINT [FK_BankruptcyTaxRecordBankruptcyPropertyAccountId]

ALTER TABLE [dbo].[BankruptcyClaimTaxRecord]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyClaimTaxRecordSubjurisdictionId] FOREIGN KEY([Subjurisdiction_id])
REFERENCES [dbo].[Subjurisdiction] ([Id])
ALTER TABLE [dbo].[BankruptcyClaimTaxRecord] CHECK CONSTRAINT [FK_BankruptcyClaimTaxRecordSubjurisdictionId]

ALTER TABLE [dbo].[BankruptcyClaimTaxRecord]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyClaimTaxRecordBankruptcyPropertyAccountId] FOREIGN KEY([BankruptcyPropertyAccount_id])
REFERENCES [dbo].[BankruptcyPropertyAccount] ([Id])
ALTER TABLE [dbo].[BankruptcyClaimTaxRecord] CHECK CONSTRAINT [FK_BankruptcyClaimTaxRecordBankruptcyPropertyAccountId]

ALTER TABLE [dbo].[BankruptcyClaim]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyClaimBankruptcyPropertyAccountId] FOREIGN KEY([BankruptcyPropertyAccount_id])
REFERENCES [dbo].[BankruptcyPropertyAccount] ([Id])
ALTER TABLE [dbo].[BankruptcyClaim] CHECK CONSTRAINT [FK_BankruptcyClaimBankruptcyPropertyAccountId]

ALTER TABLE [dbo].[BankruptcyClaim]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyClaimBankruptcyCaseEventId] FOREIGN KEY([BankruptcyCaseEvent_id])
REFERENCES [dbo].[BankruptcyCaseEvent] ([Id])
ALTER TABLE [dbo].[BankruptcyClaim] CHECK CONSTRAINT [FK_BankruptcyClaimBankruptcyCaseEventId]

ALTER TABLE [dbo].[BankruptcyClaim]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyClaimClaimantId] FOREIGN KEY([Claimant_id])
REFERENCES [dbo].[Claimant] ([Id])
ALTER TABLE [dbo].[BankruptcyClaim] CHECK CONSTRAINT [FK_BankruptcyClaimClaimantId]

end

