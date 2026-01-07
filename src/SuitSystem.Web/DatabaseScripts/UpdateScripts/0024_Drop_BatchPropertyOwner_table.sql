IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='BatchPropertyOwner'
)
begin

drop table BatchPropertyOwner

end
