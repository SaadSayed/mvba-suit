IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='TexFileFilingCodeConfiguration'
)
begin

	exec sp_rename 'TexFileFilingCodeConfiguration', 'EFileTexasFilingCodeConfiguration'

end

IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasFilingCodeConfiguration' and column_name='TexFileDocumentTypeCode'
)
begin
	EXEC sp_rename 'dbo.EFileTexasFilingCodeConfiguration.TexFileDocumentTypeCode', 'EFileTexasDocumentTypeCode', 'COLUMN' 
end


IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasFilingCodeConfiguration' and column_name='TexFileDocumentTypeName'
)
begin
	EXEC sp_rename 'dbo.EFileTexasFilingCodeConfiguration.TexFileDocumentTypeName', 'EFileTexasDocumentTypeName', 'COLUMN' 
end

