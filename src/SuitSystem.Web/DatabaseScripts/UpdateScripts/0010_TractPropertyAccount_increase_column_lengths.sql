IF EXISTS (
	select * from information_schema.columns
	where table_name = 'TractPropertyAccount' and
	COLUMN_NAME = 'DeedReference' and
	CHARACTER_MAXIMUM_LENGTH = 255
)
begin
	alter table TractPropertyAccount
	alter column LegalDescription nvarchar(4000)
	
	alter table TractPropertyAccount
	alter column DeedReference nvarchar(2000)
	
	alter table TractPropertyAccount
	alter column AssessedName nvarchar(2000)
end
