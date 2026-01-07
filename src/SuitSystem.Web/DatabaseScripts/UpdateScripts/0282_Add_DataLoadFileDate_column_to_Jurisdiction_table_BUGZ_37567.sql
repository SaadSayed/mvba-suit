declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='DataLoadFileDate' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Jurisdiction add
		[DataLoadFileDate] [datetime] NULL
end