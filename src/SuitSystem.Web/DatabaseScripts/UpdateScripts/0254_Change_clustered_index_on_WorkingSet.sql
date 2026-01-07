

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[WorkingSet]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table WorkingSet drop constraint ' + @PrimaryKeyConstraintName)

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[WorkingSet]')
                  AND name = N'IX_WorkingSet_OwnerId'
               )
  create clustered index IX_WorkingSet_OwnerId on [WorkingSet] (Owner_Id)
  
alter table [WorkingSet] add constraint PK_WorkingSet_Id primary key (Id)

