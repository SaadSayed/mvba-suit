IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasCaseFilingEnvelopeServiceContact'
)
begin
	CREATE TABLE [dbo].[EFileTexasCaseFilingEnvelopeServiceContact](
		[Id] [int] NOT NULL,
		[EFileTexasCaseFilingEnvelope_id] [int] NOT NULL,
		[ServiceContactGuid] [nvarchar](255) NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[EFileTexasCaseFilingEnvelopeServiceContact]  WITH CHECK ADD  CONSTRAINT [FK_EFileTexasCaseFilingEnvelopeServiceContactEnvelopeId] FOREIGN KEY([EFileTexasCaseFilingEnvelope_id])
	REFERENCES [dbo].[EFileTexasCaseFilingEnvelope] ([Id])
end
