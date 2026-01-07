
select COUNT(*)
from tractpropertyaccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  join TractTaxRecord ttr
    on tpa.Id = ttr.TractPropertyAccount_id
where j.JurisdictionCode = 'L099S1'



delete ttr
from tractpropertyaccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  join TractTaxRecord ttr
    on tpa.Id = ttr.TractPropertyAccount_id
where j.JurisdictionCode = 'L099S1'


select COUNT(*)
from tractpropertyaccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  join TractTaxRecord ttr
    on tpa.Id = ttr.TractPropertyAccount_id
where j.JurisdictionCode = 'L099S1'
