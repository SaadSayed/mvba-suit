
IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[OtherName]')
             and name = 'FK_OtherNameParticipantId' 
          )
alter table OtherName drop constraint FK_OtherNameParticipantId


DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[Participant]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table Participant drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Participant]')
                  AND name = N'IX_Participant_BankruptcyCaseId'
               )
  create clustered index IX_Participant_BankruptcyCaseId on Participant (BankruptcyCase_id)


alter table Participant add constraint PK_Participant_Id primary key (Id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[Participant]')
                  and name = 'IX_Participant_ParticipantType'
               )
  create nonclustered index IX_Participant_ParticipantType on Participant (ParticipantType) INCLUDE(Id, Name, BankruptcyCase_id)
	
ALTER TABLE [dbo].[OtherName]
  WITH CHECK ADD CONSTRAINT [FK_OtherNameParticipantId] FOREIGN KEY([Participant_id])
  REFERENCES [dbo].[Participant] ([Id])	