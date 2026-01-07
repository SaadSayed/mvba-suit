declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='TexFileFilingCodeConfiguration' and column_name='LegalDocument' )
  
if (@numRows = 0)
begin
	exec('Delete from TexFileFilingComponentConfiguration;Delete from TexFileFilingCodeConfiguration;');
	ALTER TABLE [TexFileFilingCodeConfiguration] DROP COLUMN [DocumentType];
	alter table [TexFileFilingCodeConfiguration] add
		[LegalDocument_id] [int] NOT NULL;

	ALTER TABLE [dbo].[TexFileFilingCodeConfiguration]  WITH CHECK ADD  CONSTRAINT [FK_TexFileFilingCodeConfigurationLegalDocumentId] FOREIGN KEY([LegalDOcument_id])
	REFERENCES [dbo].[LegalDocument] ([Id])
end
