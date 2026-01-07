
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Office' and column_name='Key' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.Office ADD [Key] nvarchar(255) NULL
	ALTER TABLE dbo.Office DROP COLUMN EnterpriseId
	exec('update Office set [Key] = REPLACE(Name, '' '', '''')')
	exec('alter table [dbo].[Office] alter column [Key] nvarchar(255) not null')
	exec('alter table [dbo].[Office] ADD CONSTRAINT AK_Office_Key UNIQUE ([Key])')
	exec('CREATE INDEX IX_Office_Key ON  dbo.Office ([Key])')
end
