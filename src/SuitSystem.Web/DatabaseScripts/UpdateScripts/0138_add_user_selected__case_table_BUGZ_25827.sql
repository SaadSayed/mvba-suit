IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='UserSelectedCase'
)
	begin
	CREATE TABLE [dbo].[UserSelectedCase](
		[Id] [int] NOT NULL,
		[Case_Id] [int] NOT NULL,
		[User_id] [int] NOT NULL

		PRIMARY KEY NONCLUSTERED 
		(
			[Id] ASC
		)
	) ON [PRIMARY]

	ALTER TABLE [dbo].[UserSelectedCase]  WITH CHECK ADD  CONSTRAINT [FK_UserSelectedCaseCaseId] FOREIGN KEY([Case_Id])
	REFERENCES [dbo].[Case] ([Id])

	ALTER TABLE [dbo].[UserSelectedCase] CHECK CONSTRAINT [FK_UserSelectedCaseCaseId]

	ALTER TABLE [dbo].[UserSelectedCase]  WITH CHECK ADD  CONSTRAINT [FK_UserSelectedCaseUserId] FOREIGN KEY([User_Id])
	REFERENCES [dbo].[User] ([Id])

	ALTER TABLE [dbo].[UserSelectedCase] CHECK CONSTRAINT [FK_UserSelectedCaseUserId]

end
