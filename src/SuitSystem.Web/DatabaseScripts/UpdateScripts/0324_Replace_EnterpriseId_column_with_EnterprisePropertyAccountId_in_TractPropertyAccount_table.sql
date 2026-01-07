declare @numRows int
select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='TractPropertyAccount' and column_name='EnterprisePropertyAccountId' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.TractPropertyAccount ADD
		EnterprisePropertyAccountId nvarchar(255) NULL
	exec('update dbo.TractPropertyAccount
		set EnterprisePropertyAccountId = j.JurisdictionCode + ''_'' + tpa.AccountNumber
		from dbo.TractPropertyAccount tpa
		join dbo.Jurisdiction j on tpa.Jurisdiction_id = j.Id
		where tpa.EnterpriseId > 0
		')
--	exec('alter table [dbo].[TractPropertyAccount] alter column EnterprisePropertyAccountId nvarchar(255) not null')
	drop index IX_TractPropertyAccount_EnterpriseId on dbo.TractPropertyAccount
--	ALTER TABLE dbo.TractPropertyAccount DROP COLUMN EnterpriseId
	exec('alter table [dbo].[TractPropertyAccount] alter column EnterpriseId int null')
	exec('CREATE INDEX IX_TractPropertyAccount_EnterprisePropertyAccountId ON  dbo.TractPropertyAccount (EnterprisePropertyAccountId)')
end
