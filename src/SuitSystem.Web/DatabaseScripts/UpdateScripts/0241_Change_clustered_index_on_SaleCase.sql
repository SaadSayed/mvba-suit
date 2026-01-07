
DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[SaleCase]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table SaleCase drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[SaleCase]')
                  AND name = N'IX_SaleCase_SaleId'
               )
  create clustered index IX_SaleCase_SaleId on SaleCase (Sale_id)
  
alter table SaleCase add constraint PK_SaleCase_Id primary key (Id)

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[SaleCase]')
                  AND name = N'IX_SaleCase_CaseId'
               )
  create nonclustered index IX_SaleCase_CaseId on SaleCase (Case_id)  
