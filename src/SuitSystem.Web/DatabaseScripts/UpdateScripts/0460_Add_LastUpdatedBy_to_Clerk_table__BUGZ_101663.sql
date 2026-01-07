declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Clerk' and column_name='LastUpdatedBy_id' )
  
-- print @numRows  

if (@numRows = 0)
begin
	ALTER TABLE [dbo].[Clerk]
			ADD LastUpdatedBy_id [int] NULL

end

if (@numRows = 0)
begin		
	ALTER TABLE [dbo].[Clerk]  WITH CHECK ADD  CONSTRAINT [FK_ClerkLastUpdatedByUserId] FOREIGN KEY([LastUpdatedBy_id])
		REFERENCES [dbo].[User] ([Id])
end

if (@numRows = 0)
begin	
	IF NOT EXISTS (SELECT name FROM sysindexes WHERE name = 'IX_Clerk_LastUpdatedBy_id') CREATE INDEX [IX_Clerk_LastUpdatedBy_id] ON [dbo].[Clerk] ([LastUpdatedBy_id])
end
