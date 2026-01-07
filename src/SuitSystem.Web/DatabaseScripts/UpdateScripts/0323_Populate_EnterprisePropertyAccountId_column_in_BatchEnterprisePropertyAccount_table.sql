declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BatchEnterprisePropertyAccount' and column_name='EnterprisePropertyAccountId' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.BatchEnterprisePropertyAccount ADD
		EnterprisePropertyAccountId nvarchar(255) NULL
	exec('update dbo.BatchEnterprisePropertyAccount
		set EnterprisePropertyAccountId = j.JurisdictionCode + ''_'' + tpa.AccountNumber
		from dbo.BatchEnterprisePropertyAccount bepa
		join dbo.TractPropertyAccount tpa on bepa.EnterpriseId = tpa.EnterpriseId
		join dbo.Jurisdiction j on tpa.Jurisdiction_id = j.Id')
	exec('update dbo.BatchEnterprisePropertyAccount
		set EnterprisePropertyAccountId = j.JurisdictionCode + ''_'' + bpa.AccountNumber
		from dbo.BatchEnterprisePropertyAccount bepa
		join dbo.BankruptcyPropertyAccount bpa on bepa.EnterpriseId = bpa.EnterpriseId
		join dbo.Jurisdiction j on bpa.Jurisdiction_id = j.Id')

--	ALTER TABLE dbo.BatchEnterprisePropertyAccount DROP COLUMN EnterpriseId
	exec('alter table [dbo].[BatchEnterprisePropertyAccount] alter column EnterpriseId int null')
--	exec('alter table [dbo].[BankruptcyPropertyAccount] alter column EnterprisePropertyAccountId nvarchar(255) not null')
end