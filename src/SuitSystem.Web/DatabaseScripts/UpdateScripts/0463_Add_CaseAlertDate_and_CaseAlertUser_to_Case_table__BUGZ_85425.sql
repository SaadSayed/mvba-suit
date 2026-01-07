declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Case' and column_name='CaseAlertDate' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Case]
			ADD CaseAlertDate [date] NULL,
			CaseAlertUser_id [int] NULL
end

if (@numRows = 0)
begin		
	ALTER TABLE [dbo].[Case]  WITH CHECK ADD  CONSTRAINT [FK_CaseCaseAlertUserId] FOREIGN KEY([CaseAlertUser_id])
		REFERENCES [dbo].[User] ([Id])
end

if (@numRows = 0)
begin	
	IF NOT EXISTS (SELECT name FROM sysindexes WHERE name = 'IX_Case_CaseAlertUser_id') CREATE INDEX [IX_Case_CaseAlertUser_id] ON [dbo].[Case] ([CaseAlertUser_id])
end
