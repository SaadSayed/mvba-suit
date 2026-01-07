declare @numRows int

select @numRows = count(*)
from CaseEvent c1 -- this is the comment that we don't want
join CaseEvent c2 on c1.ReferenceId = c2.Id and c2.[Event] = 'bankruptcyremoved' -- keep this
  
-- print @numRows  

if (@numRows > 0)
begin
	DELETE c1
	FROM CaseEvent c1
	JOIN CaseEvent c2
		ON c1.ReferenceId = c2.Id
		AND c2.[Event] = 'bankruptcyremoved';
end