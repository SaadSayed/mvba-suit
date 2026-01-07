

select c.ControlNumber, ce.*
from CaseEvent ce
  join [Case] c
    on ce.Case_id = c.Id
where c.ControlNumber = 'RWKRQS'
  and ce.CreateDate >= '07/01/2021'
  and ce.CreateDate < '07/02/2021'
order by ce.CreateDate desc



select c.ControlNumber, ce.*
from CaseEvent ce
  join [Case] c
    on ce.Case_id = c.Id
where c.ControlNumber = 'RWKRQS'
  and ce.CreateDate >= '07/01/2021'
  and ce.CreateDate < '07/02/2021'
  and Event = 'fileedit'
order by ce.CreateDate desc


delete ce
from CaseEvent ce
  join [Case] c
    on ce.Case_id = c.Id
where c.ControlNumber = 'RWKRQS'
  and ce.CreateDate >= '07/01/2021'
  and ce.CreateDate < '07/02/2021'
  and Event = 'fileedit'
