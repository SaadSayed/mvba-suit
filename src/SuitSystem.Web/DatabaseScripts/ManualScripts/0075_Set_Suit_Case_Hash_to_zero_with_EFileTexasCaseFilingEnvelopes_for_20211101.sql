

select distinct c.Id, c.ControlNumber, c.Hash
from [Case] c
  join EFileTexasCaseFilingEnvelope e
    on c.Id = e.Case_id
where e.DateSent >= '11/01/2021'

update c
set Hash = 0
from [Case] c
  join EFileTexasCaseFilingEnvelope e
    on c.Id = e.Case_id
where e.DateSent >= '11/01/2021'
