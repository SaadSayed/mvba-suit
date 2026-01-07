

select e.*
from EFileTexasCaseFilingEnvelope e
  left join EFileTexasDocumentFiling f
    on e.Id = f.EFileTexasCaseFilingEnvelope_id
where f.id is null

delete e
from EFileTexasCaseFilingEnvelope e
  left join EFileTexasDocumentFiling f
    on e.Id = f.EFileTexasCaseFilingEnvelope_id
where f.id is null


select e.*
from EFileTexasCaseFilingEnvelope e
  left join EFileTexasDocumentFiling f
    on e.Id = f.EFileTexasCaseFilingEnvelope_id
where f.id is null
