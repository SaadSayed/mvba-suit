
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='Key' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[User] ADD [Key] nvarchar(255) NULL
	exec('update [User] set [Key] = LoginName')
	ALTER TABLE dbo.[User] DROP COLUMN EnterpriseId
	exec('alter table [dbo].[User] alter column [Key] nvarchar(255) not null')
	exec('alter table [dbo].[User] ADD CONSTRAINT AK_User_Key UNIQUE ([Key])')
	exec('CREATE INDEX IX_User_Key ON dbo.[User] ([Key])')
end
