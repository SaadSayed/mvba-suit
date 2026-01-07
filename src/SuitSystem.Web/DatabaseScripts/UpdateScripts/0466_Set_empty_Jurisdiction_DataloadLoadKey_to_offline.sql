declare @numRows int

select @numRows = COUNT(*)
from Jurisdiction j
where j.DataLoadKey is null
  
-- print @numRows  

if (@numRows != 0)
begin
	exec('update Jurisdiction
	      set DataLoadKey = ''offline''
		  where DataLoadKey is null'
	    )
end