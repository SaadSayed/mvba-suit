IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Attorney' and column_name='PhoneNumber'
)
begin
	ALTER TABLE dbo.Attorney ADD
		PhoneNumber [nvarchar](255) null,
		PhoneExtension [nvarchar](255) null

exec('update attorney set phoneNumber = ''(512) 323-3200'', PhoneExtension = ''253'' where Name = ''Gordon, Lee ''')
exec('update attorney set phoneNumber = ''(512) 323-3200'', PhoneExtension = ''258'' where Name = ''Reed, P. Michael''')		
end		



