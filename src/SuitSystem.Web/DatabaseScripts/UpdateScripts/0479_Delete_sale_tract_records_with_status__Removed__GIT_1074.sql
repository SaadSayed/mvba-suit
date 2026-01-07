declare @numRows int

select @numRows = count(*)
from SaleTract 
where [Status] = 'Removed'
  
-- print @numRows  

if (@numRows > 0)
begin
	DELETE
	from SaleTract 
	where [Status] = 'Removed'
end