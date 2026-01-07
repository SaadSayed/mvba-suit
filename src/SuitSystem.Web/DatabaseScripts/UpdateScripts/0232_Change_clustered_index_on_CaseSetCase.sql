

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[CaseSetCase]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table CaseSetCase drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[CaseSetCase]')
                  AND name = N'IX_CaseSetCase_CaseSetId_CaseId'
               )
  create clustered index IX_CaseSetCase_CaseSetId_CaseId on [CaseSetCase] (CaseSet_id, Case_id)
  
alter table [CaseSetCase] add constraint PK_CaseSetCase_Id primary key (Id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[CaseSetCase]')
                  AND name = N'IX_CaseSetCase_CaseId'
               )
  create nonclustered index IX_CaseSetCase_CaseId on [CaseSetCase] (Case_id)  