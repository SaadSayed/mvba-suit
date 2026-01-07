
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[DefendantTract]')
                  AND name = N'IX_DefendantTract_TractId_DefendantId'
               )
  create clustered index IX_DefendantTract_TractId on DefendantTract (Tract_Id, Defendant_id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[DefendantTract]')
                  and name = 'IX_DefendantTract_DefendantId'
               )
  create nonclustered index IX_DefendantTract_DefendantId on DefendantTract (Defendant_id) INCLUDE(Tract_id)	