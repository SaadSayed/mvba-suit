
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='WorkingSet' and column_name='ReferenceId' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table WorkingSet add
		ReferenceId int null

	exec ('update WorkingSet
		set ReferenceId = Id')

	exec ('ALTER TABLE [WorkingSet] ALTER COLUMN [ReferenceId] INTEGER NOT NULL')
		
end
