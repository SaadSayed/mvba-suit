IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='Answer' and column_name='Email'
)
begin

	EXECUTE sp_rename N'dbo.Answer.Email', N'Tmp_AttorneyEmailAddress', 'COLUMN' 
	EXECUTE sp_rename N'dbo.Answer.Tmp_AttorneyEmailAddress', N'AttorneyEmailAddress', 'COLUMN' 

end
