
declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Statistic' and column_name='CauseNumber' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table Statistic add
	CauseNumber [nvarchar](255)

end
