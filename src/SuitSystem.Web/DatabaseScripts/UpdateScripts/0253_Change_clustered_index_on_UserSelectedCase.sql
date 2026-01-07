

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[UserSelectedCase]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table UserSelectedCase drop constraint ' + @PrimaryKeyConstraintName)

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[UserSelectedCase]')
                  AND name = N'IX_UserSelectedCase_UserId_CaseId'
               )
  create clustered index IX_UserSelectedCase_UserId_CaseId on UserSelectedCase (User_id, Case_id)

alter table UserSelectedCase add constraint IX_UserSelectedCase_Id primary key (Id)

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[UserSelectedCase]')
                  AND name = N'IX_UserSelectedCase_CaseId'
               )
  create nonclustered index IX_UserSelectedCase_CaseId on UserSelectedCase (Case_id)

