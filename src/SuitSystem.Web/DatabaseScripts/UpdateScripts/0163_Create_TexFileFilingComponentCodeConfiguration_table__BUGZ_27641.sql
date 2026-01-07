IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='TexFileFilingComponentConfiguration'
)
begin
	CREATE TABLE [dbo].[TexFileFilingComponentConfiguration](
		[Id] [int] NOT NULL,
		[Code] [nvarchar](255) NOT NULL,
		[Name] [nvarchar](255) NOT NULL,
		[TexFileFilingCodeConfiguration_id] [int] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[TexFileFilingComponentConfiguration]  WITH CHECK ADD  CONSTRAINT [FK_TexFileFilingCodeFilingComponentConfigurationId] FOREIGN KEY([TexFileFilingCodeConfiguration_id])
	REFERENCES [dbo].[TexFileFilingCodeConfiguration] ([Id])

	ALTER TABLE [dbo].[TexFileFilingComponentConfiguration] CHECK CONSTRAINT [FK_TexFileFilingCodeFilingComponentConfigurationId]
end
