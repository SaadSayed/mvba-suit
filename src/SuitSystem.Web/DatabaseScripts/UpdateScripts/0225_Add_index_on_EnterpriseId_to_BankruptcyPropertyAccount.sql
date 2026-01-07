
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BankruptcyPropertyAccount]')
                  and name = 'IX_BankruptcyPropertyAccount_EnterpriseId'
               )
  create nonclustered index IX_BankruptcyPropertyAccount_EnterpriseId on [BankruptcyPropertyAccount] (EnterpriseId)