

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[CaseFee]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table CaseFee drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[CaseFee]')
                  AND name = N'IX_CaseFee_CaseId'
               )
  create clustered index IX_CaseFee_CaseId on CaseFee (Case_id)
  
alter table CaseFee add constraint PK_CaseFee_Id primary key (Id)
  
