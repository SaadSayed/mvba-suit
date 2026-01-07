IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='JurisdictionSummaryReportRecipient'
)
begin
	CREATE TABLE [dbo].[JurisdictionSummaryReportRecipient](
		[Jurisdiction_id] [int] NOT NULL,
		[User_Id] [int] NOT NULL
	) ON [PRIMARY]

	ALTER TABLE [dbo].[JurisdictionSummaryReportRecipient]
  WITH CHECK ADD CONSTRAINT [FK_JurisdictionSummaryReportRecipientJurisdictionId] FOREIGN KEY([Jurisdiction_Id])
  REFERENCES [dbo].[Jurisdiction] ([Id])

	ALTER TABLE [dbo].[JurisdictionSummaryReportRecipient]
	  WITH CHECK ADD CONSTRAINT [FK_JurisdictionSummaryReportRecipientUserId] FOREIGN KEY([User_Id])
	  REFERENCES [dbo].[User] ([Id])
end