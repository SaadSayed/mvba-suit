IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='TexFilePartyTypeConfiguration'
)
begin
	CREATE TABLE [dbo].[TexFilePartyTypeConfiguration](
		[Id] [int] NOT NULL,
		[FilingType] [nvarchar](255) NOT NULL,
		[PartyType] [nvarchar](255) NOT NULL,
		[Code] [nvarchar](255) NOT NULL,
		[Name] [nvarchar](255) NOT NULL,
		[CaseType] [nvarchar](255) NOT NULL,
		[StateCourt_id] [int] NULL,
		[County_id] [int] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[TexFilePartyTypeConfiguration]  WITH CHECK ADD  CONSTRAINT [FK_StateCourtTexFilePartyTypeConfigurationId] FOREIGN KEY([StateCourt_id])
	REFERENCES [dbo].[StateCourt] ([Id])

	ALTER TABLE [dbo].[TexFilePartyTypeConfiguration] CHECK CONSTRAINT [FK_StateCourtTexFilePartyTypeConfigurationId]

	ALTER TABLE [dbo].[TexFilePartyTypeConfiguration]  WITH CHECK ADD  CONSTRAINT [FK_CountyTexFilePartyTypeConfigurationId] FOREIGN KEY([County_id])
	REFERENCES [dbo].[County] ([Id])

	ALTER TABLE [dbo].[TexFilePartyTypeConfiguration] CHECK CONSTRAINT [FK_CountyTexFilePartyTypeConfigurationId]
end
