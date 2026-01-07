declare @numRows int

select @numRows = count(*)
from BankruptcyCaseEvent c1 -- this is the comment that we don't want
join BankruptcyCaseEvent c2 on c1.ReferenceId = c2.Id and c2.[Event] = 'suitflagremoved' -- keep this
  
-- print @numRows  

if (@numRows > 0)
begin
	DELETE c1
	FROM BankruptcyCaseEvent c1
	JOIN BankruptcyCaseEvent c2
		ON c1.ReferenceId = c2.Id
		AND c2.[Event] = 'suitflagremoved';
end