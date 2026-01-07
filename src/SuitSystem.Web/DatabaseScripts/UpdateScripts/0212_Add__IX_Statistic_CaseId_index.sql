
IF NOT EXISTS (SELECT name FROM sysindexes WHERE name = 'IX_Statistic_CaseId')
	create index [IX_Statistic_CaseId] ON [dbo].[Statistic] ([Case_id])
	
IF NOT EXISTS (SELECT name FROM sysindexes WHERE name = 'IX_Statistic_CaseControlNumber')
	create index [IX_Statistic_CaseControlNumber] ON [dbo].[Statistic] ([CaseControlNumber])
