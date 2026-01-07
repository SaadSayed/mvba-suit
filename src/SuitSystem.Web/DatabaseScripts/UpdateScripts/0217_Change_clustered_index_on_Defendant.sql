
IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[Citation]')
             and name = 'FK_CitationDefendantId' 
          )
alter table Citation drop constraint FK_CitationDefendantId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[DefendantAnswer]')
             and name = 'FK_DefendantAnswerDefendantId' 
          )
alter table DefendantAnswer drop constraint FK_DefendantAnswerDefendantId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[DefendantTract]')
             and name = 'FK_DefendantTractDefendantId' 
          )
alter table DefendantTract drop constraint FK_DefendantTractDefendantId


DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[Defendant]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table Defendant drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Defendant]')
                  AND name = N'IX_Defendant_CaseId'
               )
create clustered index IX_Defendant_CaseId on Defendant (Case_id)


alter table Defendant add constraint PK_Defendant_Id primary key (Id)


ALTER TABLE [dbo].[Citation]
  WITH CHECK ADD CONSTRAINT [FK_CitationDefendantId] FOREIGN KEY([Defendant_id])
  REFERENCES [dbo].[Defendant] ([Id])

ALTER TABLE [dbo].[DefendantAnswer]
  WITH CHECK ADD CONSTRAINT [FK_DefendantAnswerDefendantId] FOREIGN KEY([Defendant_id])
  REFERENCES [dbo].[Defendant] ([Id])

ALTER TABLE [dbo].[DefendantTract]
  WITH CHECK ADD CONSTRAINT [FK_DefendantTractDefendantId] FOREIGN KEY([Defendant_id])
  REFERENCES [dbo].[Defendant] ([Id])
