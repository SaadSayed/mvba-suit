
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='LegalAssistant' and column_name='Key' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.LegalAssistant ADD [Key] nvarchar(255) NULL
	ALTER TABLE dbo.LegalAssistant ADD LoginName nvarchar(255) NULL
	exec('update LegalAssistant set LoginName = u.LoginName
	      from [user] u
		  join LegalAssistant a on u.EnterpriseId = a.EnterpriseId')
	exec('update LegalAssistant set [Key] = LoginName')
	ALTER TABLE dbo.LegalAssistant DROP COLUMN EnterpriseId
	exec('alter table [dbo].[LegalAssistant] alter column [Key] nvarchar(255) not null')
	exec('alter table [dbo].[LegalAssistant] ADD CONSTRAINT AK_LegalAssistant_Key UNIQUE ([Key])')
	exec('CREATE INDEX IX_LegalAssistant_Key ON dbo.LegalAssistant ([Key])')
end