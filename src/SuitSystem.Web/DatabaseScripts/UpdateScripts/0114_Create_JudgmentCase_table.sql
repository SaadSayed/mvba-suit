IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='JudgmentCase'
)
begin

CREATE TABLE [dbo].[JudgmentCase](
	[Id] [int] NOT NULL,
	[Judgment_id] [int] NOT NULL,
	[Case_id] [int] NOT NULL,
	[Withdrawn] [bit] NULL,
	[DisplayOrderNumber] [int] NULL
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[JudgmentCase]  WITH CHECK ADD  CONSTRAINT [FK_JudgmentCaseJudgmentId] FOREIGN KEY([Judgment_id])
REFERENCES [dbo].[Judgment] ([Id])

ALTER TABLE [dbo].[JudgmentCase] CHECK CONSTRAINT [FK_JudgmentCaseJudgmentId]

ALTER TABLE [dbo].[JudgmentCase]  WITH CHECK ADD  CONSTRAINT [FK_JudgmentCaseCaseId] FOREIGN KEY([Case_id])
REFERENCES [dbo].[Case] ([Id])

ALTER TABLE [dbo].[JudgmentCase] CHECK CONSTRAINT [FK_JudgmentCaseCaseId]

end
