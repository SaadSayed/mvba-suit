


select *
from EFileTexasDocumentFiling
where DateCompleted is not null
and FilingStatusCode is null

select cty.Name FilingCounty, c.CauseNumber, c.ControlNumber, c.PlaintiffStyling, env.FilingEnvelopeId,
       env.DateSent, env.EnvelopeName, f.FilingName, f.DateCompleted, f.FilingStatusCode
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  join EFileTexasCaseFilingEnvelope env
    on env.Case_id = c.Id
  join EFileTexasDocumentFiling f
    on env.Id = f.EFileTexasCaseFilingEnvelope_id
where f.DateCompleted is not null
  and f.FilingStatusCode is null
 order by f.DateCompleted


update EFileTexasDocumentFiling
set FilingStatusCode = 'accepted'
where DateCompleted is not null
  and FilingStatusCode is null


