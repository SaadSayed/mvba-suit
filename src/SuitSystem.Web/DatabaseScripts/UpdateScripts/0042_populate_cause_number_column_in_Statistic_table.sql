

declare @expectedColumnCount int,
		@actualColumnCount int,		
		@expectedRowsWithValues int,
		@actualRowsWithValues int

set @expectedColumnCount = 1

select @actualColumnCount = count(*)
	from Information_SCHEMA.columns
	where ( Table_name='Statistic' and column_name='CauseNumber' )
  
	  
set @expectedRowsWithValues = 0

select @actualRowsWithValues = count(*)
from Statistic
where CauseNumber is not null
  
--print @expectedColumnCount
--print @actualColumnCount
--print @expectedRowsWithValues
--print @actualRowsWithValues

IF ( (@actualColumnCount = @expectedColumnCount)
  and (@actualRowsWithValues = @expectedRowsWithValues) )
begin

	update s
	set s.CauseNumber = c.CauseNumber
	from Statistic s
	  left join [Case] c
		on s.Case_Id = c.Id
		    
end
    
