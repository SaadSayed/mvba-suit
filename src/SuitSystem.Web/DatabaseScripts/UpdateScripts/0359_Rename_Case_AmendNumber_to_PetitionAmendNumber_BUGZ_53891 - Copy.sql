IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='Case' and column_name='AmendNumber'
)
begin

EXECUTE sp_rename N'dbo.Case.AmendNumber', N'PetitionAmendNumber', 'COLUMN' 

end
