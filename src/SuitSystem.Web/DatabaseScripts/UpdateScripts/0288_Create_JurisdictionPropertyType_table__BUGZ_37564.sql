IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='JurisdictionPropertyType'
)
begin
	CREATE TABLE [dbo].[JurisdictionPropertyType](
		[Id] [int] NOT NULL,
		[Jurisdiction_id] [int] NOT NULL,
		[EnterpriseId] [int] NULL,
		[Description] [nvarchar](255) NOT NULL,
		[PrintGroup] [nvarchar](255) NULL,
		[SortType] [nvarchar](255) NULL,
		[AccountNumberMask] [nvarchar](255) NULL,
		[GeoNumberMask] [nvarchar](255) NULL,
		[AcctMaskRightJustified] [bit] NULL,
		[GeoMaskRightJustified] [bit] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[JurisdictionPropertyType]  WITH CHECK ADD  CONSTRAINT [FK_JurisdictionPropertyTypeJurisdictionId] FOREIGN KEY([Jurisdiction_id])
	REFERENCES [dbo].[Jurisdiction] ([Id])
end
