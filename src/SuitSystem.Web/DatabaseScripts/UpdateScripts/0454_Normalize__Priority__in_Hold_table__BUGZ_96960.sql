declare @numRows int

select @numRows = count(*)
from Hold
where priority in (5, 14)
  
if (@numRows = 0)
begin

    update Hold
	set Priority = Priority - 1
	where Priority > 14

	update Hold
	set Priority = Priority - 1
	where Priority > 5

end
