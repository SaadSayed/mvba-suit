declare @numRows int

select @numRows = count(*)
from [Attorney]
where [Key] ='lgordon'
  
-- print @numRows  

if (@numRows = 1)
begin
	Delete from Attorney where [Key] = 'lgordon';
end