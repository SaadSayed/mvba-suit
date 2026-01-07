declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Claimant' and column_name='DisplayOrderNumber' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Claimant add
		[DisplayOrderNumber] [int]  DEFAULT 0

	exec('update Claimant set DisplayOrderNumber = 0')	
end