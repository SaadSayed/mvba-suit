IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasDamageAmountTypeConfiguration'
)
begin
	CREATE TABLE [dbo].[EFileTexasDamageAmountTypeConfiguration](
		[Id] [int] NOT NULL,
		[FilingType] [nvarchar](255) NOT NULL,
		[DamageAmountType] [nvarchar](255) NOT NULL,
		[Code] [nvarchar](255) NOT NULL,
		[Name] [nvarchar](255) NOT NULL,
		[StateCourt_id] [int] NULL,
		[County_id] [int] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[EFileTexasDamageAmountTypeConfiguration]  WITH CHECK ADD  CONSTRAINT [FK_StateCourtEFileTexasDamageAmountTypeConfigurationId] FOREIGN KEY([StateCourt_id])
	REFERENCES [dbo].[StateCourt] ([Id])

	ALTER TABLE [dbo].[EFileTexasDamageAmountTypeConfiguration]  WITH CHECK ADD  CONSTRAINT [FK_CountyEFileTexasDamageAmountTypeConfigurationId] FOREIGN KEY([County_id])
	REFERENCES [dbo].[County] ([Id])
end
