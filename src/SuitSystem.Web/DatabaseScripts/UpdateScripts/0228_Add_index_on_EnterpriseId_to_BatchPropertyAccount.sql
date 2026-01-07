
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BatchPropertyAccount]')
                  and name = 'IX_BatchPropertyAccount_EnterpriseId'
               )
  create nonclustered index IX_BatchPropertyAccount_EnterpriseId on [BatchPropertyAccount] (EnterpriseId)