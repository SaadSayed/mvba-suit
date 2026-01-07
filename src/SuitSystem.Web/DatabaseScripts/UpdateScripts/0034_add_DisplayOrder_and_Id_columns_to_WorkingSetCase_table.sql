IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='WorkinSetCase' and column_name='DisplayOrderNumber'
)

begin

alter table WorkingSetCase 
	add Id int not null default 0,
	DisplayOrderNumber int null

end
