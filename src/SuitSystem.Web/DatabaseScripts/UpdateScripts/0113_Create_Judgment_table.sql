IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Judgment'
)
begin

CREATE TABLE [dbo].[Judgment](
	[Id] [int] NOT NULL,
	[JudgmentDate] [datetime] NOT NULL,
	[JudgmentTime] [int] NULL,
	[County_id] [int] NOT NULL,
	[CourtType] [nvarchar](255) NULL,
	[Court_id] [int] NULL
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[Judgment]  WITH CHECK ADD  CONSTRAINT [FK_JudgmentCountyId] FOREIGN KEY([County_id])
REFERENCES [dbo].[County] ([Id])

ALTER TABLE [dbo].[Judgment] CHECK CONSTRAINT [FK_JudgmentCountyId]

ALTER TABLE [dbo].[Judgment]  WITH CHECK ADD  CONSTRAINT [FK_JudgmentCourtId] FOREIGN KEY([Court_id])
REFERENCES [dbo].[StateCourt] ([Id])

ALTER TABLE [dbo].[Judgment] CHECK CONSTRAINT [FK_JudgmentCourtId]

end