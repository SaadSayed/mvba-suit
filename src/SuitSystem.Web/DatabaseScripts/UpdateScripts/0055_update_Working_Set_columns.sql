declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='WorkingSet' and column_name='IsCurrent' )
  
-- print @numRows  

if (@numRows = 0)
begin
	EXEC sp_rename
		@objname = 'WorkingSet.Active',
		@newname = 'IsCurrent',
		@objtype = 'COLUMN'

	update WorkingSet
		set WorkingSetType = 'normal';	
end
