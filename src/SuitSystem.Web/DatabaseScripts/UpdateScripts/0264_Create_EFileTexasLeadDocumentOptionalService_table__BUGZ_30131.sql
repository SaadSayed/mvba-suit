IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasLeadDocumentOptionalService'
)
begin
	CREATE TABLE [dbo].[EFileTexasLeadDocumentOptionalService](
		[Id] [int] NOT NULL,
		[EFileTexasDocument_id] [int] NOT NULL,
		[Description] [nvarchar](255) NOT NULL,
		[Code] [nvarchar](50) NOT NULL,
		[Multiplier] [int] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[EFileTexasLeadDocumentOptionalService]  WITH CHECK ADD  CONSTRAINT [FK_EFileTexasLeadDocumentOptionalServiceDocumentId] FOREIGN KEY([EFileTexasDocument_id])
	REFERENCES [dbo].[EFileTexasDocument] ([Id])
end
