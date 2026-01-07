declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='LawOfficer' and column_name='LastUpdatedBy_id' )
  
-- print @numRows  

if (@numRows = 0)
begin
	ALTER TABLE [dbo].[LawOfficer]
			ADD LastUpdatedBy_id [int] NULL

end

if (@numRows = 0)
begin		
	ALTER TABLE [dbo].[LawOfficer]  WITH CHECK ADD  CONSTRAINT [FK_LawOfficerLastUpdatedByUserId] FOREIGN KEY([LastUpdatedBy_id])
		REFERENCES [dbo].[User] ([Id])
end

if (@numRows = 0)
begin	
	IF NOT EXISTS (SELECT name FROM sysindexes WHERE name = 'IX_LawOfficer_LastUpdatedBy_id') CREATE INDEX [IX_LawOfficer_LastUpdatedBy_id] ON [dbo].[LawOfficer] ([LastUpdatedBy_id])
end
