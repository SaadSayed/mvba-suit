
IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='BankruptcyStatistic'
)
begin

	CREATE TABLE [dbo].[BankruptcyStatistic](
		[Id] [int] NOT NULL,
		[BaseTax] [decimal](19, 5) NULL,
		[CaseEventType] [nvarchar](255) NULL,
		[CreateDate] [datetime] NULL,
		[DocumentType] [nvarchar](255) NULL,
		[Amended] [bit] NULL,
		[EventDate] [datetime] NULL,
		[StatisticType] [nvarchar](255) NULL,
		[TotalDue] [decimal](19, 5) NULL,
		[BankruptcyCase_id] [int] NULL,
		[Attorney_id] [int] NULL,
		[Operator_id] [int] NULL,
		[PropertyAccount_id] [int] NULL,
		[Subjurisdiction_id] [int] NULL,
		[CaseNumber] [nvarchar](255) NULL,
		[JurisdictionCode] [nvarchar](255) NULL,
		[SubjurisdictionCode] [nvarchar](255) NULL,
		[AccountNumber] [nvarchar](255) NULL,
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[BankruptcyStatistic]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyStatisticAttorneyId] FOREIGN KEY([Attorney_id])
	REFERENCES [dbo].[Attorney] ([Id])
	ALTER TABLE [dbo].[BankruptcyStatistic] CHECK CONSTRAINT [FK_BankruptcyStatisticAttorneyId]

	ALTER TABLE [dbo].[BankruptcyStatistic]  WITH CHECK ADD  CONSTRAINT [FK_BankruptcyStatisticOperatorId] FOREIGN KEY([Operator_id])
	REFERENCES [dbo].[User] ([Id])
	ALTER TABLE [dbo].[BankruptcyStatistic] CHECK CONSTRAINT [FK_BankruptcyStatisticOperatorId]


end

