
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BatchBatchPropertyAccount]')
                  AND name = N'IX_BatchBatchPropertyAccount_BatchId_BatchPropertyAccountId'
               )
  create clustered index IX_BatchBatchPropertyAccount_BatchId_BatchPropertyAccountId on BatchBatchPropertyAccount (Batch_id, BatchPropertyAccount_id)
  

alter table BatchBatchPropertyAccount add constraint PK_BatchBatchPropertyAccount_Id primary key (Id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BatchBatchPropertyAccount]')
                  and name = 'IX_BatchBatchPropertyAccount_BatchPropertyAccountId'
               )
  create nonclustered index IX_BatchBatchPropertyAccount_BatchPropertyAccountId on BatchBatchPropertyAccount (BatchPropertyAccount_id)

