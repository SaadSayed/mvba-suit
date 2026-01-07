IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='WorkingSetCase'
)
begin

CREATE TABLE [dbo].[CaseSetCase](
	[Id] [int] NOT NULL,
	[CaseSet_id] [int] NOT NULL,
	[Case_id] [int] NOT NULL,
	[DisplayOrderNumber] [int] NULL
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

ALTER TABLE [dbo].[CaseSetCase]  WITH CHECK ADD  CONSTRAINT [FK_CaseSetCaseCaseSetId] FOREIGN KEY([CaseSet_id])
REFERENCES [dbo].[CaseSet] ([Id])

ALTER TABLE [dbo].[CaseSetCase] CHECK CONSTRAINT [FK_CaseSetCaseCaseSetId]

ALTER TABLE [dbo].[CaseSetCase]  WITH CHECK ADD  CONSTRAINT [FK_CaseSetCaseCaseId] FOREIGN KEY([Case_id])
REFERENCES [dbo].[Case] ([Id])

ALTER TABLE [dbo].[CaseSetCase] CHECK CONSTRAINT [FK_CaseSetCaseCaseId]

exec('insert into CaseSetCase
	Select Id, WorkingSet_id, Case_id, DisplayOrderNumber from WorkingSetCase');

	drop table WorkingSetCase;	
end
