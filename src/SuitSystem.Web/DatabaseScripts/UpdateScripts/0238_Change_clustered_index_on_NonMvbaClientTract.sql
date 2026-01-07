
DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[NonMvbaClientTract]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table NonMvbaClientTract drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[NonMvbaClientTract]')
                  AND name = N'IX_NonMvbaClientTractTractId'
               )
  create clustered index IX_NonMvbaClientTractTractId on [NonMvbaClientTract] (Tract_id)
  
alter table [NonMvbaClientTract] add constraint PK_NonMvbaClientTract_Id primary key (Id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[NonMvbaClientTract]')
                  AND name = N'IX_NonMvbaClientTractPartyId'
               )
  create nonclustered index IX_NonMvbaClientTractPartyId on [NonMvbaClientTract] (Party_id)
  
  