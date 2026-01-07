

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[SettingEvent]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table SettingEvent drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[SettingEvent]')
                  AND name = N'IX_SettingEvent_SettingId'
               )
  create clustered index IX_SettingCase_SettingId on [SettingEvent] (Setting_id)
  
alter table [SettingEvent] add constraint PK_SettingEvent_Id primary key (Id)

