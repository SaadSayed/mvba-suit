
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Attorney' and column_name='Key' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.Attorney ADD [Key] nvarchar(255) NULL
	ALTER TABLE dbo.Attorney ADD LoginName nvarchar(255) NULL
	ALTER TABLE dbo.Attorney ADD CourtesyTitle nvarchar(255) NULL
	exec('update Attorney set LoginName = u.LoginName
	      from [user] u
		  join Attorney a on u.EnterpriseId = a.EnterpriseId')
	exec('update Attorney set [Key] = LoginName')
	ALTER TABLE dbo.Attorney DROP COLUMN EnterpriseId
	exec('alter table [dbo].[Attorney] alter column [Key] nvarchar(255) not null')
	exec('alter table [dbo].[Attorney] ADD CONSTRAINT AK_Attorney_Key UNIQUE ([Key])')
	exec('CREATE INDEX IX_Attorney_Key ON dbo.Attorney ([Key])')
end