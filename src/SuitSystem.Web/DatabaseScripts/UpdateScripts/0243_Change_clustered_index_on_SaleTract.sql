

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[SaleTract]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table SaleTract drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[SaleTract]')
                  AND name = N'IX_SaleTract_SaleId'
               )
  create clustered index IX_SaleTract_SaleId on SaleTract (Sale_id)
  
alter table SaleTract add constraint PK_SaleTract_Id primary key (Id)
  
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[SaleTract]')
                  and name = 'IX_SaleTract_TractId'
               )
  create nonclustered index IX_SaleTract_TractId on [SaleTract] (Tract_id)