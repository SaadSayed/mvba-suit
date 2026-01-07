IF EXISTS (
	select * from information_schema.columns
	where table_name = 'BatchPropertyAccount' and
	COLUMN_NAME = 'DeedReference' and
	CHARACTER_MAXIMUM_LENGTH = 255
)
begin
	alter table BatchPropertyAccount
	alter column LegalDescription nvarchar(4000)
	
	alter table BatchPropertyAccount
	alter column DeedReference nvarchar(2000)
	
	alter table BatchPropertyAccount
	alter column AssessedName nvarchar(2000)
end
