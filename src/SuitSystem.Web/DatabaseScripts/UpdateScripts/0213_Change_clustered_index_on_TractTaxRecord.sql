

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[TractTaxRecord]')

		
IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table TractTaxRecord drop constraint ' + @PrimaryKeyConstraintName)

IF NOT EXISTS ( SELECT * FROM sys.indexes 
                WHERE object_id = OBJECT_ID(N'[dbo].[TractTaxRecord]')
                  AND name = N'IX_TractTaxRecord_TractPropertyAccountId_TaxYear_SubjurisdictionId'
               )
create clustered index IX_TractTaxRecord_TractPropertyAccountId_TaxYear_SubjurisdictionId on TractTaxRecord (TractPropertyAccount_id, TaxYear, Subjurisdiction_id)

alter table TractTaxRecord add constraint PK_TractTaxRecord_Id primary key (Id)
