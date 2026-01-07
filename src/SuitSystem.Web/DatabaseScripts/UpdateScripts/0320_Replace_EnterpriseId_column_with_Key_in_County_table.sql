

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='County' and column_name='Key' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.County ADD
		[Key] nvarchar(255) NULL
	ALTER TABLE dbo.County
		DROP COLUMN EnterpriseId
	exec('update County set [Key] = REPLACE(Name, '' '', '''')')
	exec('alter table [dbo].[County] alter column [Key] nvarchar(255) not null')
	exec('alter table [dbo].[County] ADD CONSTRAINT AK_County_Key UNIQUE ([Key])')
	exec('CREATE INDEX IX_County_Key ON  dbo.County ([Key])')
end
