

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[PenaltyAndInterestRate]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table PenaltyAndInterestRate drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[PenaltyAndInterestRate]')
                  AND name = N'IX_PenaltyAndInterestRate_Name_EffectiveTaxYear'
               )
  create clustered index IX_PenaltyAndInterestRate_Name_EffectiveTaxYear on [PenaltyAndInterestRate] (Name, EffectiveTaxYear)
  
alter table [PenaltyAndInterestRate] add constraint PK_PenaltyAndInterestRate_Id primary key (Id)
