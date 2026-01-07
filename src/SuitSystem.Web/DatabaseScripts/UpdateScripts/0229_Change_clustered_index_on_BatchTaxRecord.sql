
DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[BatchTaxRecord]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table BatchTaxRecord drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BatchTaxRecord]')
                  AND name = N'IX_BatchTaxRecord_BatchPropertyAccountId'
               )
  create clustered index IX_BatchTaxRecord_BatchPropertyAccountId on BatchTaxRecord (BatchPropertyAccount_id)
  

alter table BatchTaxRecord add constraint PK_BatchTaxRecord_Id primary key (Id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BatchTaxRecord]')
                  and name = 'IX_BatchTaxRecord_EnterpriseId'
               )
  create nonclustered index IX_BatchTaxRecord_EnterpriseId on BatchTaxRecord (EnterpriseId)

