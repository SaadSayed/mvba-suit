declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Setting' and column_name='SettingType' )
  
if (@numRows = 0)
begin
  
	alter table Setting add
		SettingType [nvarchar](100) NULL;

	exec('update [dbo].[Setting] set SettingType = ''mvba''')	
end