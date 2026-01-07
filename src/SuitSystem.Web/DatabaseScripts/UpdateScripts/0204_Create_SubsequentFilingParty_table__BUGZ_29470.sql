IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant'
)
begin
	CREATE TABLE [dbo].[EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant](
		[Id] [int] NOT NULL,
		[EFileTexasCaseFilingEnvelope_id] [int] NOT NULL,
		[ParticipantId] int NOT NULL  -- defendant, plaintiff, or intervenor
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelopeSubsequentFilingParticipant]  WITH CHECK ADD  CONSTRAINT [FK_EFileTexasCaseFilingEnvelopeSubsequentFilingParticipantEnvelopeId] FOREIGN KEY([EFileTexasCaseFilingEnvelope_id])
	REFERENCES [dbo].[EFileTexasCaseFilingEnvelope] ([Id])
end
