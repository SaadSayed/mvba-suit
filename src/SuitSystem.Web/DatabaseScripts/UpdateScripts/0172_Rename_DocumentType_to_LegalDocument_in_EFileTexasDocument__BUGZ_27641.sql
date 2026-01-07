declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasDocument' and column_name='DocumentType' )
  
if (@numRows = 1)
begin
	exec('Delete from EFileTexasDocument;');
	ALTER TABLE [EFileTexasDocument] DROP COLUMN [DocumentType];
	alter table [EFileTexasDocument] add
		[LegalDocument_id] [int] NOT NULL;

	ALTER TABLE [dbo].[EFileTexasDocument]  WITH CHECK ADD  CONSTRAINT [FK_EFileTexasDocumentLegalDocumentId] FOREIGN KEY([LegalDocument_id])
	REFERENCES [dbo].[LegalDocument] ([Id])
end
