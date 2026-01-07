IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='YtdCollectionData'
)
	begin
	CREATE TABLE [dbo].[YtdCollectionData](
		[Id] [int] NOT NULL,
		[Jurisdiction_Id] [int] NOT NULL,
		[Subjurisdiction_Id] [int] NULL,
		[FiscalYearEndingDate] [datetime] NOT NULL,
		[ReportEndingDate] [datetime] NOT NULL,
		[Year] [int] NOT NULL,
		[Type] [nvarchar](255) NOT NULL,
		[Amount] [decimal](38, 2) NOT NULL,
		[IsAllEntities] [bit] NOT NULL,

		PRIMARY KEY NONCLUSTERED 
		(
			[Id] ASC
		)
	) ON [PRIMARY]

	ALTER TABLE [dbo].[YtdCollectionData]  WITH CHECK ADD  CONSTRAINT [FK_YtdCollectionDataJurisdictionId] FOREIGN KEY([Jurisdiction_Id])
	REFERENCES [dbo].[Jurisdiction] ([Id])

	ALTER TABLE [dbo].[YtdCollectionData] CHECK CONSTRAINT [FK_YtdCollectionDataJurisdictionId]

	ALTER TABLE [dbo].[YtdCollectionData]  WITH CHECK ADD  CONSTRAINT [FK_YtdCollectionDataSubjurisdictionId] FOREIGN KEY([Subjurisdiction_Id])
	REFERENCES [dbo].[Subjurisdiction] ([Id])

	ALTER TABLE [dbo].[YtdCollectionData] CHECK CONSTRAINT [FK_YtdCollectionDataSubjurisdictionId]

end
