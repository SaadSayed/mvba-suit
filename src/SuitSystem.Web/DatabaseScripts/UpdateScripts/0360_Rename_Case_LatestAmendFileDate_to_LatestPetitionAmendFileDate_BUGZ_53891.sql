IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='Case' and column_name='LatestAmendFileDate'
)
begin

EXECUTE sp_rename N'dbo.Case.LatestAmendFileDate', N'LatestPetitionAmendFileDate', 'COLUMN' 

end
