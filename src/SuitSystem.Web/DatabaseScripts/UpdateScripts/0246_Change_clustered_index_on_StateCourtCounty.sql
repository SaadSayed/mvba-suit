
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[StateCourtCounty]')
                  AND name = N'IX_StateCourtCounty_CountyId_StateCourtId'
               )
  create clustered index IX_StateCourtCounty_CountyId on StateCourtCounty (County_Id, StateCourt_id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[StateCourtCounty]')
                  and name = 'IX_StateCourtCounty_StateCourtId'
               )
  create nonclustered index IX_StateCourtCounty_StateCourtId on StateCourtCounty (StateCourt_id) INCLUDE(County_id)	