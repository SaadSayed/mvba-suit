IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='Attorney' and column_name='TexFileGuid'
)
begin
	EXECUTE sp_rename 'dbo.Attorney.TexFileGuid', 'EFileTexasGuid', 'COLUMN' 
end

