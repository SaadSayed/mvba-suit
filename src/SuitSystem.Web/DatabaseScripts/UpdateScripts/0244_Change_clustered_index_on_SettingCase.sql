

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[SettingCase]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table SettingCase drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[SettingCase]')
                  AND name = N'IX_SettingCase_SettingId_CaseId'
               )
  create clustered index IX_SettingCase_SettingId_CaseId on [SettingCase] (Setting_id, Case_id)
  
alter table [SettingCase] add constraint PK_SettingCase_Id primary key (Id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[SettingCase]')
                  AND name = N'IX_SettingCase_CaseId'
               )
  create nonclustered index IX_SettingCase_CaseId on [SettingCase] (Case_id)  