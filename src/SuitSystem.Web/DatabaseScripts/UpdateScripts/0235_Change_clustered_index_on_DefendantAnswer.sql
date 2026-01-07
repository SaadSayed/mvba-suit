
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[DefendantAnswer]')
                  AND name = N'IX_DefendantAnswer_AnswerId_DefendantId'
               )
  create clustered index IX_DefendantAnswer_AnswerId_DefendantId on DefendantAnswer (Answer_id, Defendant_id)
  

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[DefendantAnswer]')
                  and name = 'IX_DefendantAnswer_DefendantId'
               )
  create nonclustered index IX_DefendantAnswer_DefendantId on DefendantAnswer (Defendant_id)

