

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[TeaData]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table TeaData drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[TeaData]')
                  AND name = N'IX_TeaData_SchoolDistrictId_FiscalYearEndingDate'
               )
  create clustered index IX_TeaData_SchoolDistrictId_FiscalYearEndingDate on [TeaData] (SchoolDistrict_Id, FiscalYearEndingDate)
  
alter table [TeaData] add constraint PK_TeaData_Id primary key (Id)
