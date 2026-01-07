declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='NonMvbaClientTract' and column_name='AmountNotProvided' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	 ALTER TABLE NonMvbaClientTract add 
		AmountNotProvided [bit] not null default 0,
		NoTaxesDue [bit] not null default 0

	exec('update NonMvbaClientTract set AmountNotProvided = 1, TotalDue = null where TotalDue = 0')
end