

if exists ( select * from sys.indexes
            where object_id = object_id(N'[dbo].[BankruptcyPropertyAccount]')
              and name = 'IX_BkrptPropertyAccount_JurId'
           )           
  drop index BankruptcyPropertyAccount.IX_BkrptPropertyAccount_JurId


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BankruptcyPropertyAccount]')
                  and name = 'IX_BankruptcyPropertyAccount_AccountNumber'
               )
  create nonclustered index IX_BankruptcyPropertyAccount_AccountNumber on [BankruptcyPropertyAccount] (AccountNumber)
  
  
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BankruptcyPropertyAccount]')
                  and name = 'IX_BankruptcyPropertyAccount_JurisdictionId_Id'
               )
  create nonclustered index IX_BankruptcyPropertyAccount_JurisdictionId_Id on [BankruptcyPropertyAccount] (Jurisdiction_Id, Id) include (AccountNumber)
  
  
