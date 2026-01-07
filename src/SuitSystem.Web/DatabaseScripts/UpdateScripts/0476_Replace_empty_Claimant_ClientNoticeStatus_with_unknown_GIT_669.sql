declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Claimant' and column_name='ClientNoticeStatus' )
  
-- print @numRows  

if (@numRows = 1)
begin
	UPDATE Claimant
	SET ClientNoticeStatus = 'unknown'
	where ClientNoticeStatus = ''
end