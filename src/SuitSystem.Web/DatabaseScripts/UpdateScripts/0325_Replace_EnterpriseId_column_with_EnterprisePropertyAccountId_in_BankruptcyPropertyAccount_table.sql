declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyPropertyAccount' and column_name='EnterprisePropertyAccountId' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.BankruptcyPropertyAccount ADD
		EnterprisePropertyAccountId nvarchar(255) NULL
	exec('update dbo.BankruptcyPropertyAccount
		set EnterprisePropertyAccountId = j.JurisdictionCode + ''_'' + bpa.AccountNumber
		from dbo.BankruptcyPropertyAccount bpa
		join dbo.Jurisdiction j on bpa.Jurisdiction_id = j.Id
		where bpa.EnterpriseId > 0
		')
--	exec('alter table [dbo].[BankruptcyPropertyAccount] alter column EnterprisePropertyAccountId nvarchar(255) not null')
	drop index IX_BankruptcyPropertyAccount_EnterpriseId on dbo.BankruptcyPropertyAccount
--	ALTER TABLE dbo.BankruptcyPropertyAccount DROP COLUMN EnterpriseId
	exec('alter table [dbo].[BankruptcyPropertyAccount] alter column EnterpriseId int null')
	exec('CREATE INDEX IX_BankruptcyPropertyAccount_EnterprisePropertyAccountId ON  dbo.BankruptcyPropertyAccount (EnterprisePropertyAccountId)')
end