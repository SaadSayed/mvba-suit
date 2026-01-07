
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Hold' and column_name='Key' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.Hold ADD [Key] nvarchar(255) NULL
	ALTER TABLE dbo.Hold DROP COLUMN EnterpriseId
	exec('update Hold set [Key] = REPLACE(Name, '' '', '''')')
	exec('alter table [dbo].[Hold] alter column [Key] nvarchar(255) not null')
	exec('alter table [dbo].[Hold] ADD CONSTRAINT AK_Hold_Key UNIQUE ([Key])')
	exec('CREATE INDEX IX_Hold_Key ON  dbo.Hold ([Key])')
end
