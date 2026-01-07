
IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[BankruptcyClaimTaxRecord]')
             and name = 'FK_BankruptcyClaimTaxRecordSubjurisdictionId' 
          )
alter table BankruptcyClaimTaxRecord drop constraint FK_BankruptcyClaimTaxRecordSubjurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[BankruptcyTaxRecord]')
             and name = 'FK_BankruptcyTaxRecordSubjurisdictionId' 
          )
alter table BankruptcyTaxRecord drop constraint FK_BankruptcyTaxRecordSubjurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[BatchTaxRecord]')
             and name = 'FK_BatchTaxRecordSubjurisdictionId' 
          )
alter table BatchTaxRecord drop constraint FK_BatchTaxRecordSubjurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[JudgmentTaxRecord]')
             and name = 'FK_JudgmentTaxRecordSubjurisdictionId' 
          )
alter table JudgmentTaxRecord drop constraint FK_JudgmentTaxRecordSubjurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[Party]')
             and name = 'FK_PartyClientSubjurisdictionId' 
          )
alter table Party drop constraint FK_PartyClientSubjurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[SubjurisdictionCollectionFee]')
             and name = 'FK_SubjurisdictionCollectionFeeSubjurisdictionId' 
          )
alter table SubjurisdictionCollectionFee drop constraint FK_SubjurisdictionCollectionFeeSubjurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[TractTaxRecord]')
             and name = 'FK_TractTaxRecordSubjurisdictionId' 
          )
alter table TractTaxRecord drop constraint FK_TractTaxRecordSubjurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[YtdCollectionData]')
             and name = 'FK_YtdCollectionDataSubjurisdictionId' 
          )
alter table YtdCollectionData drop constraint FK_YtdCollectionDataSubjurisdictionId



DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[Subjurisdiction]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table Subjurisdiction drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Subjurisdiction]')
                  AND name = N'IX_Subjurisdiction_SubjurisdictionCode'
               )
  create clustered index IX_Subjurisdiction_SubjurisdictionCode on [Subjurisdiction] (SubjurisdictionCode)
  
alter table [Subjurisdiction] add constraint PK_Subjurisdiction_Id primary key (Id)
  

ALTER TABLE [dbo].[BankruptcyClaimTaxRecord]
  WITH CHECK ADD CONSTRAINT [FK_BankruptcyClaimTaxRecordSubjurisdictionId] FOREIGN KEY(Subjurisdiction_Id)
  REFERENCES [dbo].[Subjurisdiction] ([Id])

ALTER TABLE [dbo].[BankruptcyTaxRecord]
  WITH CHECK ADD CONSTRAINT [FK_BankruptcyTaxRecordSubjurisdictionId] FOREIGN KEY(Subjurisdiction_Id)
  REFERENCES [dbo].[Subjurisdiction] ([Id])
  
ALTER TABLE [dbo].[BatchTaxRecord]
  WITH CHECK ADD CONSTRAINT [FK_BatchTaxRecordSubjurisdictionId] FOREIGN KEY(Subjurisdiction_Id)
  REFERENCES [dbo].[Subjurisdiction] ([Id])

ALTER TABLE [dbo].[JudgmentTaxRecord]
  WITH CHECK ADD CONSTRAINT [FK_JudgmentTaxRecordSubjurisdictionId] FOREIGN KEY(Subjurisdiction_Id)
  REFERENCES [dbo].[Subjurisdiction] ([Id])
  
ALTER TABLE [dbo].[Party]
  WITH CHECK ADD CONSTRAINT [FK_PartyClientSubjurisdictionId] FOREIGN KEY(ClientSubjurisdiction_Id)
  REFERENCES [dbo].[Subjurisdiction] ([Id])

ALTER TABLE [dbo].[SubjurisdictionCollectionFee]
  WITH CHECK ADD CONSTRAINT [FK_SubjurisdictionCollectionFeeSubjurisdictionId] FOREIGN KEY(Subjurisdiction_Id)
  REFERENCES [dbo].[Subjurisdiction] ([Id])
  
ALTER TABLE [dbo].[TractTaxRecord]
  WITH CHECK ADD CONSTRAINT [FK_TractTaxRecordSubjurisdictionId] FOREIGN KEY(Subjurisdiction_Id)
  REFERENCES [dbo].[Subjurisdiction] ([Id])

ALTER TABLE [dbo].[YtdCollectionData]
  WITH CHECK ADD CONSTRAINT [FK_YtdCollectionDataSubjurisdictionId] FOREIGN KEY(Subjurisdiction_Id)
  REFERENCES [dbo].[Subjurisdiction] ([Id])