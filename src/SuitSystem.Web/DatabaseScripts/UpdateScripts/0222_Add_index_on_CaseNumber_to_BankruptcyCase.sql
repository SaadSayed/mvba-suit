
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BankruptcyCase]')
                  and name = 'IX_BankruptcyCase_CaseNumber'
               )
  create nonclustered index IX_BankruptcyCase_CaseNumber on BankruptcyCase (CaseNumber)
  

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BankruptcyCase]')
                  and name = 'IX_BankruptcyCase_CourtId'
               )
  create nonclustered index IX_BankruptcyCase_CourtId on BankruptcyCase (Court_Id)  