IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='JurisdictionDataloadNotificationRecipient'
)
begin
	CREATE TABLE [dbo].[JurisdictionDataloadNotificationRecipient](
		[Jurisdiction_id] [int] NOT NULL,
		[User_Id] [int] NOT NULL
	) ON [PRIMARY]

	ALTER TABLE [dbo].[JurisdictionDataloadNotificationRecipient]
  WITH CHECK ADD CONSTRAINT [FK_JurisdictionDataloadNotificationRecipientJurisdictionId] FOREIGN KEY([Jurisdiction_Id])
  REFERENCES [dbo].[Jurisdiction] ([Id])

	ALTER TABLE [dbo].[JurisdictionDataloadNotificationRecipient]
	  WITH CHECK ADD CONSTRAINT [FK_JurisdictionDataloadNotificationRecipientUserId] FOREIGN KEY([User_Id])
	  REFERENCES [dbo].[User] ([Id])
end