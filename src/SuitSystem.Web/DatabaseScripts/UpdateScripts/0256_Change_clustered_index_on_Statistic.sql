
DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[Statistic]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table Statistic drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Statistic]')
                  AND name = N'IX_Statistic_JurisdictionCode_EventDate_CreateDate'
               )
  create clustered index IX_Statistic_JurisdictionCode_EventDate_CreateDate on Statistic (JurisdictionCode, EventDate, CreateDate)
  
alter table Statistic add constraint PK_Statistic_Id primary key (Id)

