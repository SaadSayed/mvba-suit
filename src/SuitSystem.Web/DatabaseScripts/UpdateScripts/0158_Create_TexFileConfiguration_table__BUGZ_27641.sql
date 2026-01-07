IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='TexFileConfiguration'
)
begin
	CREATE TABLE [dbo].[TexFileConfiguration](
		[Id] [int] NOT NULL,
		[FilingType] [nvarchar](255) NULL,
		[ConfigurationType] [nvarchar](255) NULL,
		[Code] [nvarchar](255) NULL,
		[Name] [nvarchar](255) NULL,
		[StateCourt_id] [int] NULL,
		[County_id] [int] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[TexFileConfiguration]  WITH CHECK ADD  CONSTRAINT [FK_StateCourtTexFileConfigurationId] FOREIGN KEY([StateCourt_id])
	REFERENCES [dbo].[StateCourt] ([Id])

	ALTER TABLE [dbo].[TexFileConfiguration] CHECK CONSTRAINT [FK_StateCourtTexFileConfigurationId]

	ALTER TABLE [dbo].[TexFileConfiguration]  WITH CHECK ADD  CONSTRAINT [FK_CountyTexFileConfigurationId] FOREIGN KEY([County_id])
	REFERENCES [dbo].[County] ([Id])

	ALTER TABLE [dbo].[TexFileConfiguration] CHECK CONSTRAINT [FK_CountyTexFileConfigurationId]
end
