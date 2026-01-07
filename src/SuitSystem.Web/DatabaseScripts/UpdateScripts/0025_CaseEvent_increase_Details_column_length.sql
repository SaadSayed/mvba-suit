IF EXISTS (
	select * from information_schema.columns
	where table_name = 'CaseEvent' and
	COLUMN_NAME = 'Details' and
	CHARACTER_MAXIMUM_LENGTH = 255
)
begin
	alter table CaseEvent
	alter column Details nvarchar(4000)
end
