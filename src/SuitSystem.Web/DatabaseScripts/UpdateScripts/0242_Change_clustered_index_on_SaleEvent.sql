
DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[SaleEvent]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table SaleEvent drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[SaleEvent]')
                  AND name = N'IX_SaleEvent_SaleId'
               )
  create clustered index IX_SaleEvent_SaleId on SaleEvent (Sale_id)
  
alter table SaleEvent add constraint PK_SaleEvent_Id primary key (Id)

