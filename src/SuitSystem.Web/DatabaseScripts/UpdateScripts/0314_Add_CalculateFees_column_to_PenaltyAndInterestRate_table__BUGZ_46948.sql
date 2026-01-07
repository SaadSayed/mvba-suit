

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='PenaltyAndInterestRate' and column_name='CalculateFees' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
  alter table PenaltyAndInterestRate add
	CalculateFees [bit] Default 0 Not Null  
end