IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='BatchBatchPropertyOwner'
)
begin

	insert into BatchBatchPropertyAccount
	select bbpo.Batch_id, bpa.Id
	from BatchBatchPropertyOwner bbpo 
	join BatchPropertyAccount bpa on bbpo.BatchPropertyOwner_id = bpa.BatchPropertyOwner_id
	
end
