

IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[DefendantTract]')
             and name = 'FK_DefendantTractTractId' 
          )
alter table DefendantTract drop constraint FK_DefendantTractTractId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[NonMvbaClientTract]')
             and name = 'FK_NonMvbaClientTractTractId' 
          )
alter table NonMvbaClientTract drop constraint FK_NonMvbaClientTractTractId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[SaleTract]')
             and name = 'FK_SaleTractTractId' 
          )
alter table SaleTract drop constraint FK_SaleTractTractId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[TractCoPlaintiff]')
             and name = 'FK_TractCoPlaintiffTractId' 
          )
alter table TractCoPlaintiff drop constraint FK_TractCoPlaintiffTractId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[TractPropertyAccount]')
             and name = 'FK_TractPropertyAccountTractId' 
          )
alter table TractPropertyAccount drop constraint FK_TractPropertyAccountTractId


DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[Tract]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table Tract drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Tract]')
                  AND name = N'IX_Tract_CaseId'
               )
  create clustered index IX_Tract_CaseId on Tract (Case_id)
  
alter table Tract add constraint PK_Tract_Id primary key (Id)
  

ALTER TABLE [dbo].[DefendantTract]
  WITH CHECK ADD CONSTRAINT [FK_DefendantTractTractId] FOREIGN KEY([Tract_id])
  REFERENCES [dbo].[Tract] ([Id])

ALTER TABLE [dbo].[NonMvbaClientTract]
  WITH CHECK ADD CONSTRAINT [FK_NonMvbaClientTractTractId] FOREIGN KEY([Tract_id])
  REFERENCES [dbo].[Tract] ([Id])

ALTER TABLE [dbo].[SaleTract]
  WITH CHECK ADD CONSTRAINT [FK_SaleTractTractId] FOREIGN KEY([Tract_id])
  REFERENCES [dbo].[Tract] ([Id])
  
ALTER TABLE [dbo].[TractCoPlaintiff]
  WITH CHECK ADD CONSTRAINT [FK_TractCoPlaintiffTractId] FOREIGN KEY([Tract_id])
  REFERENCES [dbo].[Tract] ([Id])
  
ALTER TABLE [dbo].[TractPropertyAccount]
  WITH CHECK ADD CONSTRAINT [FK_TractPropertyAccountTractId] FOREIGN KEY([Tract_id])
  REFERENCES [dbo].[Tract] ([Id])  
  
