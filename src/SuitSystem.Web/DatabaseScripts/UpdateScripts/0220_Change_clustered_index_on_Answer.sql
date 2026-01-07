

IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[DefendantAnswer]')
             and name = 'FK_DefendantAnswerAnswerId' 
          )
alter table DefendantAnswer drop constraint FK_DefendantAnswerAnswerId


DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[Answer]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table Answer drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Answer]')
                  AND name = N'IX_Answer_CaseId'
               )
  create clustered index IX_Answer_CaseId on [Answer] (Case_id)
  
alter table [Answer] add constraint PK_Answer_Id primary key (Id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Answer]')
                  AND name = N'IX_Answer_AttorneyBarNumber'
               )
  create nonclustered index IX_Answer_AttorneyBarNumber on [Answer] (AttorneyBarNumber)
  

IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Answer]')
                  AND name = N'IX_Answer_AttorneyName'
               )
  create nonclustered index IX_Answer_AttorneyName on [Answer] (AttorneyName)
  

ALTER TABLE [dbo].[DefendantAnswer]
  WITH CHECK ADD CONSTRAINT [FK_DefendantAnswerAnswerId] FOREIGN KEY(Answer_Id)
  REFERENCES [dbo].[Answer] ([Id])  