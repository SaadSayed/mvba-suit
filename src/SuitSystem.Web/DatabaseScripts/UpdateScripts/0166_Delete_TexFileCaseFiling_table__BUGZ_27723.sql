IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='TexFileCaseFiling'
)
begin
	Drop TABLE [dbo].[TexFileCaseFiling];
end
