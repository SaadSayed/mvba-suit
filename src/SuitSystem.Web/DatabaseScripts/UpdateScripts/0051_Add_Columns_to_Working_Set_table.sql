
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='WorkingSet' and column_name='Name' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table WorkingSet add
	Name [nvarchar](255) Default('InitialWorkingSet') NOT NULL,
	WorkingSetType [nvarchar](255) Default('none') NOT NULL,
	Active [bit] Default(1) NOT NULL
end
