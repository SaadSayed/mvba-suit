IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='StateCourt' and column_name='TexFileId'
)
begin
	EXECUTE sp_rename 'dbo.StateCourt.TexFileId', 'EFileTexasId', 'COLUMN' 
end

