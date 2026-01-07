declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Setting' and column_name='OtherLocation' )
  
if (@numRows = 0)
begin
  
	alter table Setting add
		SettingLocationType [nvarchar](100) NOT NULL default 'individualcourt',
		OtherLocation [nvarchar](500) NULL;
end
