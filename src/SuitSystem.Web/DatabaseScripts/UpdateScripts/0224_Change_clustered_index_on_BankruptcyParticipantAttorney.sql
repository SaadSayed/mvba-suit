
IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BankruptcyParticipantAttorney]')
                  AND name = N'IX_BankruptcyParticipantAttorney_BankruptcyAttorneyId_ParticipantId'
               )
  create clustered index IX_BankruptcyParticipantAttorney_BankruptcyAttorneyId_ParticipantId on BankruptcyParticipantAttorney (BankruptcyAttorney_id, Participant_id)


IF NOT EXISTS ( SELECT * FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'[dbo].[BankruptcyParticipantAttorney]')
                  and name = 'IX_BankruptcyParticipantAttorney_ParticipantId'
               )
  create nonclustered index IX_BankruptcyParticipantAttorney_ParticipantId on BankruptcyParticipantAttorney (Participant_id)

