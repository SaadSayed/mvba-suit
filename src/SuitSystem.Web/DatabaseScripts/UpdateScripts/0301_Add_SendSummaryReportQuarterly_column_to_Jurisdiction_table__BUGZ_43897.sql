

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='SendSummaryReportQuarterly' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table Jurisdiction add
	SendSummaryReportQuarterly [bit] Default 0 Not Null
end
