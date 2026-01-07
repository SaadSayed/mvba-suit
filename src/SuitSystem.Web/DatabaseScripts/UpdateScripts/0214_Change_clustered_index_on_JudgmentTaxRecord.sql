
DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[JudgmentTaxRecord]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table JudgmentTaxRecord drop constraint ' + @PrimaryKeyConstraintName)

  
IF NOT EXISTS ( SELECT * FROM sys.indexes 
                WHERE object_id = OBJECT_ID(N'[dbo].[JudgmentTaxRecord]')
                  AND name = N'IX_JudgmentTaxRecord_TractPropertyAccountId_TaxYear_SubjurisdictionId'
               )
create clustered index IX_JudgmentTaxRecord_TractPropertyAccountId_TaxYear_SubjurisdictionId on JudgmentTaxRecord (TractPropertyAccount_id, TaxYear, Subjurisdiction_id)


alter table JudgmentTaxRecord add constraint PK_JudgmentTaxRecord_Id primary key (Id)
                       