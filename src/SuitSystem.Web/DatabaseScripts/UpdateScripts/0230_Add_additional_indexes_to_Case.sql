
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Case]')
                  and name = 'IX_Case_BankruptcyCaseId'
               )
  create nonclustered index IX_Case_BankruptcyCaseId on [Case] (BankruptcyCase_id)
  

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Case]')
                  and name = 'IX_Case_CauseListControlNumber'
               )
  create nonclustered index IX_Case_CauseListControlNumber on [Case] (CauseListControlNumber)  
  
  
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Case]')
                  and name = 'IX_Case_ControlNumber'
               )
  create nonclustered index IX_Case_ControlNumber on [Case] (ControlNumber)  