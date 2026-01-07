IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='TexFileConfiguration'
)
begin

	exec sp_rename 'TexFileConfiguration', 'EFileTexasConfiguration'

end