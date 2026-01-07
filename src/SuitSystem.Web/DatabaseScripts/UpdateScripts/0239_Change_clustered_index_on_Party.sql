

IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[NonMvbaClientTract]')
             and name = 'FK_NonMvbaClientTractPartyId' 
          )
alter table NonMvbaClientTract drop constraint FK_NonMvbaClientTractPartyId


DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[Party]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table Party drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Party]')
                  AND name = N'IX_Party_CaseId'
               )
  create clustered index IX_Party_CaseId on Party (Case_id)
  
alter table Party add constraint PK_Party_Id primary key (Id)

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Party]')
                  AND name = N'IX_Party_ExternalAttorneyBarNumber'
               )
  create nonclustered index IX_Party_ExternalAttorneyBarNumber on Party (ExternalAttorneyBarNumber)
  
  
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Party]')
                  AND name = N'IX_Party_ExternalAttorneyName'
               )
  create nonclustered index IX_Party_ExternalAttorneyName on Party (ExternalAttorneyName)  
  

ALTER TABLE [dbo].[NonMvbaClientTract]
  WITH CHECK ADD CONSTRAINT [FK_NonMvbaClientTractPartyId] FOREIGN KEY([Party_id])
  REFERENCES [dbo].[Party] ([Id])
