

IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[BankruptcyClaim]')
             and name = 'FK_BankruptcyClaimClaimantId' 
          )
alter table BankruptcyClaim drop constraint FK_BankruptcyClaimClaimantId



DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[Claimant]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table Claimant drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Claimant]')
                  AND name = N'IX_Claimant_BankruptcyCaseId'
               )
  create clustered index IX_Claimant_BankruptcyCaseId on [Claimant] (BankruptcyCase_id)
  
alter table [Claimant] add constraint PK_Claimant_Id primary key (Id)
  

ALTER TABLE [dbo].[BankruptcyClaim]
  WITH CHECK ADD CONSTRAINT [FK_BankruptcyClaimClaimantId] FOREIGN KEY(Claimant_id)
  REFERENCES [dbo].[Claimant] ([Id])

  