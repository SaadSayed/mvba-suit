declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='BankruptcyClaim' and column_name='YearsDue' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table BankruptcyClaim add
		[YearsDue] [nvarchar](500) NULL,
		[EstimatedYears] [nvarchar](255) NULL
end