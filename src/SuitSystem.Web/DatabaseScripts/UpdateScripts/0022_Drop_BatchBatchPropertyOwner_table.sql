IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='BatchBatchPropertyOwner'
)
begin

drop table BatchBatchPropertyOwner

end
