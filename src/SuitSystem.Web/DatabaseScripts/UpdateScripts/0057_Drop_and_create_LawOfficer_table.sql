IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Sale'
)
begin
drop table LawOfficer;
end

IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='LawOfficer'
)
begin
CREATE TABLE [dbo].[LawOfficer](
	[Id] [int] NOT NULL,
	[County_id] [int] NOT NULL,
	[EnterpriseId] [int] NOT NULL,
	[LawOfficerType] [nvarchar](255) NOT NULL,
	[Name] [nvarchar](255) NOT NULL,
	[DeputyName] [nvarchar](255) NULL,
	[Comment] [nvarchar](1000) NULL,
	[ContactName] [nvarchar](255) NULL,
	[Street] [nvarchar](1000) NULL,
	[CareOf] [nvarchar](255) NULL,
	[City] [nvarchar](255) NULL,
	[State] [nvarchar](255) NULL,
	[ZipCode] [nvarchar](255) NULL,
	[ZipPlus] [nvarchar](255) NULL,
	[PhoneNumber] [nvarchar](255) NULL,
	[PhoneExtension] [nvarchar](255) NULL,
	[FaxNumber] [nvarchar](255) NULL,
	[FaxExtension] [nvarchar](255) NULL,
	[PrecinctNumber] [int] NULL
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]


ALTER TABLE [dbo].[LawOfficer]  WITH CHECK ADD  CONSTRAINT [FK_LawOfficerCountyId] FOREIGN KEY([County_id])
REFERENCES [dbo].[County] ([Id])

ALTER TABLE [dbo].[LawOfficer] CHECK CONSTRAINT [FK_LawOfficerCountyId]

end