IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasDocumentFiling' and column_name='RejectReason'
)
begin

EXECUTE sp_rename N'dbo.EFileTexasDocumentFiling.RejectReason', N'Reason', 'COLUMN' 

end
