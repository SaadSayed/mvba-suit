
IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Attorney' and column_name='Initials'
)
begin
	ALTER TABLE dbo.Attorney ADD
		Initials [nvarchar](255) null

exec('update attorney set initials = u.initials from [user] u where attorney.enterpriseid = u.enterpriseid')		
end		





