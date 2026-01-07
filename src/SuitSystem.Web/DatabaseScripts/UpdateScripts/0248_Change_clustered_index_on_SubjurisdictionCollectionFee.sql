

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[SubjurisdictionCollectionFee]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table SubjurisdictionCollectionFee drop constraint ' + @PrimaryKeyConstraintName)

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[SubjurisdictionCollectionFee]')
                  AND name = N'IX_SubjurisdictionCollectionFee_SubjurisdictionId_EffectiveYear'
               )
  create clustered index IX_SubjurisdictionCollectionFee_SubjurisdictionId_EffectiveYear on [SubjurisdictionCollectionFee] (Subjurisdiction_id, EffectiveYear)
  
alter table [SubjurisdictionCollectionFee] add constraint PK_SubjurisdictionCollectionFee_Id primary key (Id)

