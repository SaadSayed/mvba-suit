

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[CaseEvent]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table CaseEvent drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[CaseEvent]')
                  AND name = N'IX_CaseEvent_CaseId'
               )
create clustered index IX_CaseEvent_CaseId on CaseEvent (Case_id)

alter table CaseEvent add constraint PK_CaseEvent_Id primary key (Id)