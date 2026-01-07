IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='TexFileFilingCodeConfiguration'
)
begin
	CREATE TABLE [dbo].[TexFileFilingCodeConfiguration](
		[Id] [int] NOT NULL,
		[FilingType] [nvarchar](255) NOT NULL,
		[DocumentType] [nvarchar](255) NOT NULL,
		[Code] [nvarchar](255) NOT NULL,
		[Name] [nvarchar](255) NOT NULL,
		[CaseType] [nvarchar](255) NOT NULL,
		[TexFileDocumentTypeCode] [nvarchar](255) NULL,
		[TexFileDocumentTypeName] [nvarchar](255) NULL,
		[StateCourt_id] [int] NULL,
		[County_id] [int] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[TexFileFilingCodeConfiguration]  WITH CHECK ADD  CONSTRAINT [FK_StateCourtTexFileFilingCodeConfigurationId] FOREIGN KEY([StateCourt_id])
	REFERENCES [dbo].[StateCourt] ([Id])

	ALTER TABLE [dbo].[TexFileFilingCodeConfiguration] CHECK CONSTRAINT [FK_StateCourtTexFileFilingCodeConfigurationId]

	ALTER TABLE [dbo].[TexFileFilingCodeConfiguration]  WITH CHECK ADD  CONSTRAINT [FK_CountyTexFileFilingCodeConfigurationId] FOREIGN KEY([County_id])
	REFERENCES [dbo].[County] ([Id])

	ALTER TABLE [dbo].[TexFileFilingCodeConfiguration] CHECK CONSTRAINT [FK_CountyTexFileFilingCodeConfigurationId]
end
