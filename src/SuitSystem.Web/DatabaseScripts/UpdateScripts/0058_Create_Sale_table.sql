IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Sale'
)
begin
CREATE TABLE [dbo].[Sale](
	[Id] [int] NOT NULL,
	[Newspaper_id] [int] NULL,
	[SaleOfficer_id] [int] NOT NULL,
	[DeputySaleOfficer] [nvarchar](255) NULL,
	[SaleDate] [datetime] NOT NULL,
	[County_id] [int] NOT NULL,
	[PublicationDate1] [datetime] NULL,
	[PublicationDate2] [datetime] NULL,
	[PublicationDate3] [datetime] NULL,
	[IssueDay] [int] NULL,
	[IssueMonth] [int] NULL,
	[IssueYear] [int] NULL,
	[ReturnDay] [int] NULL,
	[ReturnMonth] [int] NULL,
	[ReturnYear] [int] NULL

PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[Sale]  WITH CHECK ADD  CONSTRAINT [FK_SaleNewspaperId] FOREIGN KEY([Newspaper_id])
REFERENCES [dbo].[Newspaper] ([Id])

ALTER TABLE [dbo].[Sale] CHECK CONSTRAINT [FK_SaleNewspaperId]

ALTER TABLE [dbo].[Sale]  WITH CHECK ADD  CONSTRAINT [FK_CountyId] FOREIGN KEY([County_id])
REFERENCES [dbo].[County] ([Id])

ALTER TABLE [dbo].[Sale] CHECK CONSTRAINT [FK_CountyId]

ALTER TABLE [dbo].[Sale]  WITH CHECK ADD  CONSTRAINT [FK_SaleOfficerId] FOREIGN KEY([SaleOfficer_id])
REFERENCES [dbo].[LawOfficer] ([Id])

ALTER TABLE [dbo].[Sale] CHECK CONSTRAINT [FK_SaleOfficerId]

end
