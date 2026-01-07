declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Claimant' and column_name='Inactive' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Claimant add
		[Inactive] [bit]  DEFAULT 0

	exec('update Claimant set Inactive = 0')	
end