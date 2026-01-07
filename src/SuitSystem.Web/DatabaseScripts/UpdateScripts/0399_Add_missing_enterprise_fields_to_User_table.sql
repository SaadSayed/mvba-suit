declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='SignatureName' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD [SignatureName] [nvarchar](255) NULL,
				[SignatureFontLetter] [nvarchar](2) NULL,
				[PhoneNumber] [nvarchar](255) NULL,
				[PhoneExtension] [nvarchar](255) NULL,
				[CourtesyTitle] [nvarchar](255) NULL,
				[Title] [nvarchar](255) NULL,
				[NameSuffix] [nvarchar](255) NULL,
				[BarNumber] [nvarchar](255) NULL,
				[NotaryExpiration] [datetime] NULL,
				[Office_id] [int] NULL

	ALTER TABLE [dbo].[User]  WITH CHECK ADD  CONSTRAINT [FK_UserOfficeId] FOREIGN KEY([Office_id])
	REFERENCES [dbo].[Office] ([Id])
	ALTER TABLE [dbo].[User] CHECK CONSTRAINT [FK_UserOfficeId]

	exec('
	update dbo.[User]
		set SignatureName = a.[Signature],
			SignatureFontLetter = a.SignatureFont,
			BarNumber = a.BarNumber,
			CourtesyTitle = a.CourtesyTitle,
			Email = a.EmailAddress,
			Initials = a.Initials,
			PhoneNumber = a.PhoneNumber,
			PhoneExtension = a.PhoneExtension
		from dbo.[user] u join Attorney a on u.[Key] = a.[Key]
		')
	exec('
	update dbo.[User]
		set SignatureName = a.[Signature],
			Office_id = a.[Office_id],
			PhoneNumber = a.PhoneNumber,
			PhoneExtension = a.PhoneExtension
		from dbo.[user] u join LegalAssistant a on u.[Key] = a.[Key]
		')
	exec('
	update dbo.[user] set NameSuffix = ''III'' where LoginName in (''wbinford'',''scarabajal'')
		')
	exec('
	update dbo.[user] set NameSuffix = ''Jr.'' where LoginName in (''omoore'')
		')
end