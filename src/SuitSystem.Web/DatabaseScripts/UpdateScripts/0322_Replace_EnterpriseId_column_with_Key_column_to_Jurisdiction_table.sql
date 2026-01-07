declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='Key' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.Jurisdiction ADD
		[Key] nvarchar(255) NULL
	ALTER TABLE dbo.Jurisdiction
		DROP COLUMN EnterpriseId
	exec('update dbo.Jurisdiction set [Key] = JurisdictionCode')
	exec('alter table [dbo].[Jurisdiction] alter column [Key] nvarchar(255) not null')
	exec('alter table [dbo].[Jurisdiction] ADD CONSTRAINT AK_Jurisdiction_Key UNIQUE ([Key])')
	exec('CREATE INDEX IX_Jurisdiction_Key ON  dbo.Jurisdiction ([Key])')
end