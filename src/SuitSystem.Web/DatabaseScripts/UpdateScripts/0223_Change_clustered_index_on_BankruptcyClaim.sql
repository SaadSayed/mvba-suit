

DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[BankruptcyClaim]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table BankruptcyClaim drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BankruptcyClaim]')
                  AND name = N'IX_BankruptcyClaim_BankruptcyCaseId'
               )
  create clustered index IX_BankruptcyClaim_ClaimantId on [BankruptcyClaim] (Claimant_id)
  
alter table [BankruptcyClaim] add constraint PK_BankruptcyClaim_Id primary key (Id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BankruptcyClaim]')
                  AND name = N'IX_BankruptcyClaim_BankruptcyPropertyAccountId'
               )
  create nonclustered index IX_BankruptcyClaim_BankruptcyPropertyAccountId on [BankruptcyClaim] (BankruptcyPropertyAccount_id)
  

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BankruptcyClaim]')
                  AND name = N'IX_BankruptcyClaim_BankruptcyCaseEventId'
               )
  create nonclustered index IX_BankruptcyClaim_BankruptcyCaseEventId on [BankruptcyClaim] (BankruptcyCaseEvent_id)