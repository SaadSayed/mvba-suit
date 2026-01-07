declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='County' and column_name='ClerkHandlesCiteByPost' )
  
if (@numRows = 0)
begin
  
	alter table County add
		ClerkHandlesCiteByPost [bit]  DEFAULT 0;
	exec('update County set ClerkHandlesCiteByPost = 1 where Name = ''Wharton''')
end
