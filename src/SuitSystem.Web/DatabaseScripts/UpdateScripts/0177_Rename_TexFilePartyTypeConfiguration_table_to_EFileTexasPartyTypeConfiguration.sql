IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='TexFilePartyTypeConfiguration'
)
begin

	exec sp_rename 'TexFilePartyTypeConfiguration', 'EFileTexasPartyTypeConfiguration'

end