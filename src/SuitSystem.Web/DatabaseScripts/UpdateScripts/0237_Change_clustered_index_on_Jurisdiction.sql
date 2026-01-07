

IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[BankruptcyPropertyAccount]')
             and name = 'FK_BankruptcyPropertyAccountJurisdictionId' 
          )
alter table BankruptcyPropertyAccount drop constraint FK_BankruptcyPropertyAccountJurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[BatchPropertyAccount]')
             and name = 'FK_BatchPropertyAccountJurisdictionId' 
          )
alter table BatchPropertyAccount drop constraint FK_BatchPropertyAccountJurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[Claimant]')
             and name = 'FK_ClaimantJurisdictionId' 
          )
alter table Claimant drop constraint FK_ClaimantJurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[Entity]')
             and name = 'FK_EntityJurisdictionId' 
          )
alter table Entity drop constraint FK_EntityJurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[JurisdictionCollectionCounties]')
             and name = 'FK_JurisdictionCollectionCountiesJurisdictionId' 
          )
alter table JurisdictionCollectionCounties drop constraint FK_JurisdictionCollectionCountiesJurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[Subjurisdiction]')
             and name = 'FK_SubjurisdictionJurisdictionId' 
          )
alter table Subjurisdiction drop constraint FK_SubjurisdictionJurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[TractPropertyAccount]')
             and name = 'FK_TractPropertyAccountJurisdictionId' 
          )
alter table TractPropertyAccount drop constraint FK_TractPropertyAccountJurisdictionId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[YtdCollectionData]')
             and name = 'FK_YtdCollectionDataJurisdictionId' 
          )
alter table YtdCollectionData drop constraint FK_YtdCollectionDataJurisdictionId



DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[Jurisdiction]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table Jurisdiction drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Jurisdiction]')
                  AND name = N'IX_Jurisdiction_JurisdictionCode'
               )
  create clustered index IX_Jurisdiction_JurisdictionCode on [Jurisdiction] (JurisdictionCode)
  
alter table [Jurisdiction] add constraint PK_Jurisdiction_Id primary key (Id)
  

ALTER TABLE [dbo].[BankruptcyPropertyAccount]
  WITH CHECK ADD CONSTRAINT [FK_BankruptcyPropertyAccountJurisdictionId] FOREIGN KEY(Jurisdiction_Id)
  REFERENCES [dbo].[Jurisdiction] ([Id])

ALTER TABLE [dbo].[BatchPropertyAccount]
  WITH CHECK ADD CONSTRAINT [FK_BatchPropertyAccountJurisdictionId] FOREIGN KEY([Jurisdiction_Id])
  REFERENCES [dbo].[Jurisdiction] ([Id])
  
ALTER TABLE [dbo].[Claimant]
  WITH CHECK ADD CONSTRAINT [FK_ClaimantJurisdictionId] FOREIGN KEY([Jurisdiction_Id])
  REFERENCES [dbo].[Jurisdiction] ([Id])

ALTER TABLE [dbo].[Entity]
  WITH CHECK ADD CONSTRAINT [FK_EntityJurisdictionId] FOREIGN KEY([Jurisdiction_Id])
  REFERENCES [dbo].[Jurisdiction] ([Id])
  
ALTER TABLE [dbo].[JurisdictionCollectionCounties]
  WITH CHECK ADD CONSTRAINT [FK_JurisdictionCollectionCountiesJurisdictionId] FOREIGN KEY([Jurisdiction_Id])
  REFERENCES [dbo].[Jurisdiction] ([Id])

ALTER TABLE [dbo].[Subjurisdiction]
  WITH CHECK ADD CONSTRAINT [FK_SubjurisdictionJurisdictionId] FOREIGN KEY([Jurisdiction_Id])
  REFERENCES [dbo].[Jurisdiction] ([Id])
  
ALTER TABLE [dbo].[TractPropertyAccount]
  WITH CHECK ADD CONSTRAINT [FK_TractPropertyAccountJurisdictionId] FOREIGN KEY([Jurisdiction_Id])
  REFERENCES [dbo].[Jurisdiction] ([Id])

ALTER TABLE [dbo].[YtdCollectionData]
  WITH CHECK ADD CONSTRAINT [FK_YtdCollectionDataJurisdictionId] FOREIGN KEY([Jurisdiction_Id])
  REFERENCES [dbo].[Jurisdiction] ([Id])
  