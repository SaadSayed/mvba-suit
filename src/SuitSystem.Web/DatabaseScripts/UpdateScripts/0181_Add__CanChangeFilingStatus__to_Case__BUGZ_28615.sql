declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='CanChangeFilingStatus' )
  
if (@numRows = 0)
begin
  
	alter table [User] add
		CanChangeFilingStatus [bit] not null default 0;
	exec('update [User] set CanChangeFilingStatus = 1 where loginname = ''aeridy''')
end
