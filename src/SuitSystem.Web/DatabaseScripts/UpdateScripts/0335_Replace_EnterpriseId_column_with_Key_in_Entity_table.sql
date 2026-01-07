declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Entity' and column_name='Key' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.Entity ADD
		[Key] nvarchar(255) NULL
	ALTER TABLE dbo.Entity
		DROP COLUMN EnterpriseId
	exec('update dbo.Entity
		set [Key] = j.JurisdictionCode + ''_'' + s.EntityCode
		from dbo.Entity s
		join dbo.Jurisdiction j on s.Jurisdiction_id = j.Id
		')
	exec('alter table [dbo].[Entity] alter column [Key] nvarchar(255) not null')
	exec('alter table [dbo].[Entity] ADD CONSTRAINT AK_Entity_Key UNIQUE ([Key])')
	exec('CREATE INDEX IX_Entity_Key ON  dbo.Entity ([Key])')
end