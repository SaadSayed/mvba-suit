declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BatchHistory' and column_name='Comment' )
  
if (@numRows = 0)
begin
	exec('delete from BatchHistory')

	EXEC sp_rename 'BatchHistory.Details', 'HistoryType', 'COLUMN';
	ALTER TABLE dbo.[BatchHistory] ADD Comment nvarchar(1000) NULL

end
