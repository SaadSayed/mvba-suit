declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Statistic' and column_name='SuitType' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Statistic add
		SuitType [nvarchar](255) null

	exec('update Statistic set SuitType = (select SuitType from [Case] where Id = Case_id)')
end