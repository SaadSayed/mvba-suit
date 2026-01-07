
DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[Citation]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table Citation drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Citation]')
                  AND name = N'IX_Citation_DefendantId'
               )
  create clustered index IX_Citation_DefendantId on Citation (Defendant_id)
  

alter table Citation add constraint PK_Citation_Id primary key (Id)