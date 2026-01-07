update c
	set c.JudgmentDate = ce.EventDate
from [case] c
join CaseEvent ce on c.id = ce.Case_id
where c.JudgmentDate is null
	and c.JudgmentType is not null
	and ce.[event] in ('judgmenttaken', 'courtcostsjudgmenttaken')