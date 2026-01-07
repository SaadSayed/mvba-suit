

IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[SettingEvent]')
             and name = 'FK_SettingEventCreatedById' 
          )
alter table SettingEvent drop constraint FK_SettingEventCreatedById


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[BankruptcyCaseEvent]')
             and name = 'FK_BankruptcyCaseEventCreatedById' 
          )
alter table BankruptcyCaseEvent drop constraint FK_BankruptcyCaseEventCreatedById


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[BankruptcyStatistic]')
             and name = 'FK_BankruptcyStatisticOperatorId' 
          )
alter table BankruptcyStatistic drop constraint FK_BankruptcyStatisticOperatorId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[Batch]')
             and name = 'FK_BatchCreatedByUserId' 
          )
alter table Batch drop constraint FK_BatchCreatedByUserId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[CaseEvent]')
             and name = 'FK_CaseEventCreatedById' 
          )
alter table CaseEvent drop constraint FK_CaseEventCreatedById


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[EFileTexasCaseFilingEnvelope]')
             and name = 'FK_EFileTexasCaseFilingEnvelopeSubmitterId' 
          )
alter table EFileTexasCaseFilingEnvelope drop constraint FK_EFileTexasCaseFilingEnvelopeSubmitterId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[EFileTexasCaseFilingEnvelope]')
             and name = 'FK_EFileTexasCaseFilingEnvelopeLastUpdatedById' 
          )
alter table EFileTexasCaseFilingEnvelope drop constraint FK_EFileTexasCaseFilingEnvelopeLastUpdatedById


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[EFileTexasCaseFilingEnvelope]')
             and name = 'FK_EFileTexasCaseFilingEnvelopeCreatedById' 
          )
alter table EFileTexasCaseFilingEnvelope drop constraint FK_EFileTexasCaseFilingEnvelopeCreatedById


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[CoPlaintiffStatistic]')
             and name = 'FK_CoPlaintiffStatisticOperatorId' 
          )
alter table CoPlaintiffStatistic drop constraint FK_CoPlaintiffStatisticOperatorId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[SaleEvent]')
             and name = 'FK_SaleEventCreatedById' 
          )
alter table SaleEvent drop constraint FK_SaleEventCreatedById


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[Statistic]')
             and name = 'FK_StatisticOperatorId' 
          )
alter table Statistic drop constraint FK_StatisticOperatorId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[WorkingSet]')
             and name = 'FK_WorkingSetOwnerId' 
          )
alter table WorkingSet drop constraint FK_WorkingSetOwnerId


IF EXISTS( select * from sys.foreign_keys
           where parent_object_id = object_id(N'[dbo].[UserSelectedCase]')
             and name = 'FK_UserSelectedCaseUserId' 
          )
alter table UserSelectedCase drop constraint FK_UserSelectedCaseUserId




DECLARE @PrimaryKeyConstraintName nvarchar(200)

select @PrimaryKeyConstraintName = name
from sys.objects 
where type_desc in ('PRIMARY_KEY_CONSTRAINT')
  AND parent_object_id = object_id(N'[dbo].[User]')

IF @PrimaryKeyConstraintName IS NOT NULL EXEC('alter table [User] drop constraint ' + @PrimaryKeyConstraintName)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[User]')
                  AND name = N'IX_User_LoginName'
               )
  create clustered index IX_User_LoginName on [User] (LoginName)
  
alter table [User] add constraint PK_User_Id primary key (Id)
  

ALTER TABLE [dbo].[SettingEvent]
  WITH CHECK ADD CONSTRAINT [FK_SettingEventCreatedById] FOREIGN KEY([CreatedBy_Id])
  REFERENCES [dbo].[User] ([Id])

ALTER TABLE [dbo].[BankruptcyCaseEvent]
  WITH CHECK ADD CONSTRAINT [FK_BankruptcyCaseEventCreatedById] FOREIGN KEY([CreatedBy_Id])
  REFERENCES [dbo].[User] ([Id])
  
ALTER TABLE [dbo].[BankruptcyStatistic]
  WITH CHECK ADD CONSTRAINT [FK_BankruptcyStatisticOperatorId] FOREIGN KEY([Operator_Id])
  REFERENCES [dbo].[User] ([Id])

ALTER TABLE [dbo].[Batch]
  WITH CHECK ADD CONSTRAINT [FK_BatchCreatedByUserId] FOREIGN KEY([CreatedByUser_Id])
  REFERENCES [dbo].[User] ([Id])
  
ALTER TABLE [dbo].[CaseEvent]
  WITH CHECK ADD CONSTRAINT [FK_CaseEventCreatedById] FOREIGN KEY([CreatedBy_Id])
  REFERENCES [dbo].[User] ([Id])

ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelope]
  WITH CHECK ADD CONSTRAINT [FK_EFileTexasCaseFilingEnvelopeSubmitterId] FOREIGN KEY([Submitter_Id])
  REFERENCES [dbo].[User] ([Id])
  
ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelope]
  WITH CHECK ADD CONSTRAINT [FK_EFileTexasCaseFilingEnvelopeLastUpdatedById] FOREIGN KEY([LastUpdatedBy_Id])
  REFERENCES [dbo].[User] ([Id])

ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelope]
  WITH CHECK ADD CONSTRAINT [FK_EFileTexasCaseFilingEnvelopeCreatedById] FOREIGN KEY([CreatedBy_Id])
  REFERENCES [dbo].[User] ([Id])
  
ALTER TABLE [dbo].[CoPlaintiffStatistic]
  WITH CHECK ADD CONSTRAINT [FK_CoPlaintiffStatisticOperatorId] FOREIGN KEY([Operator_Id])
  REFERENCES [dbo].[User] ([Id])

ALTER TABLE [dbo].[SaleEvent]
  WITH CHECK ADD CONSTRAINT [FK_SaleEventCreatedById] FOREIGN KEY([CreatedBy_Id])
  REFERENCES [dbo].[User] ([Id])
  
ALTER TABLE [dbo].[Statistic]
  WITH CHECK ADD CONSTRAINT [FK_StatisticOperatorId] FOREIGN KEY([Operator_Id])
  REFERENCES [dbo].[User] ([Id])

ALTER TABLE [dbo].[WorkingSet]
  WITH CHECK ADD CONSTRAINT [FK_WorkingSetOwnerId] FOREIGN KEY([Owner_Id])
  REFERENCES [dbo].[User] ([Id])
  
ALTER TABLE [dbo].[UserSelectedCase]
  WITH CHECK ADD CONSTRAINT [FK_UserSelectedCaseUserId] FOREIGN KEY([User_Id])
  REFERENCES [dbo].[User] ([Id])
