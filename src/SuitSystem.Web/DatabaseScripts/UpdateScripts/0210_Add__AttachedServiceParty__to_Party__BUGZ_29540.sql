declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Party' and column_name='AttachedServiceParty' )
  
if (@numRows = 0)
begin
  
	alter table [Party] add
		AttachedServiceParty [bit] default 0;
end
