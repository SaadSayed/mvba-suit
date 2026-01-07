declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Subjurisdiction' and column_name='Key' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.Subjurisdiction ADD
		[Key] nvarchar(255) NULL
	ALTER TABLE dbo.Subjurisdiction
		DROP COLUMN EnterpriseId
	exec('update dbo.Subjurisdiction
		set [Key] = j.JurisdictionCode + ''_'' + s.SubjurisdictionCode
		from dbo.Subjurisdiction s
		join dbo.Jurisdiction j on s.Jurisdiction_id = j.Id
		')
	exec('alter table [dbo].[Subjurisdiction] alter column [Key] nvarchar(255) not null')
	exec('alter table [dbo].[Subjurisdiction] ADD CONSTRAINT AK_Subjurisdiction_Key UNIQUE ([Key])')
	exec('CREATE INDEX IX_Subjurisdiction_Key ON  dbo.Subjurisdiction ([Key])')
end