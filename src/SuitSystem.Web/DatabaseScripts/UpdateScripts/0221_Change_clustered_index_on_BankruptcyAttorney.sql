

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[BankruptcyAttorney]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table BankruptcyAttorney drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BankruptcyAttorney]')
                  AND name = N'IX_BankruptcyAttorney_BankruptcyCaseId'
               )
  create clustered index IX_BankruptcyAttorney_BankruptcyCaseId on [BankruptcyAttorney] (BankruptcyCase_id)
  
alter table [BankruptcyAttorney] add constraint PK_BankruptcyAttorney_Id primary key (Id)
  