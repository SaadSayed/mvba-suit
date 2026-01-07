IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='BatchBatchPropertyAccount' and column_name='DisplayOrderNumber'
)

begin

alter table BatchBatchPropertyAccount 
	add Id int not null default 0,
		DisplayOrderNumber int null

end
