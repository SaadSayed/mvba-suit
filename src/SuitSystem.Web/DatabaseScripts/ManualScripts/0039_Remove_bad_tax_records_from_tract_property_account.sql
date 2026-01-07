

select j.JurisdictionCode + ': ' + j.ContractSortName PropertyAccountJurisdiction, 
       sj.JurisdictionCode + ': ' + sj.ContractSortName  TaxRecordJurisdiction,
       s.SubjurisdictionCode + ': ' + s.ContractSortName Subjurisdiction,
    c.ControlNumber,
    c.CauseNumber, 
    t.AccountNumber TractAccountNumber,
    tpa.AccountNumber AccountNumber,
    'http://impacttest/Case/Details/' + cast(c.Id as varchar) CaseUrl,
    'http://impacttest/Tract/Edit/' + cast(t.Id as varchar) TractUrl,
    'http://impacttest/TractPropertyAccount/Edit/' + cast(tpa.Id as varchar) AccountUrl
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  join TractTaxRecord tta
    on tpa.Id = tta.TractPropertyAccount_id
  join Subjurisdiction s
    on tta.Subjurisdiction_id = s.Id
  join Jurisdiction sj
    on s.Jurisdiction_id = sj.Id
  join Tract t
    on tpa.Tract_id = t.Id
  join [Case] c 
    on t.Case_id = c.Id
where sj.Id != j.Id
order by j.JurisdictionCode, s.SubjurisdictionCode, c.ControlNumber, c.CauseNumber, t.AccountNumber


delete ttr
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  join TractTaxRecord ttr
    on tpa.Id = ttr.TractPropertyAccount_id
  join Subjurisdiction s
    on ttr.Subjurisdiction_id = s.Id
  join Jurisdiction sj
    on s.Jurisdiction_id = sj.Id
where sj.Id != j.Id


select j.JurisdictionCode + ': ' + j.ContractSortName PropertyAccountJurisdiction, 
       sj.JurisdictionCode + ': ' + sj.ContractSortName  TaxRecordJurisdiction,
       s.SubjurisdictionCode + ': ' + s.ContractSortName Subjurisdiction,
    c.ControlNumber,
    c.CauseNumber, 
    t.AccountNumber TractAccountNumber,
    tpa.AccountNumber AccountNumber,
    'http://impacttest/Case/Details/' + cast(c.Id as varchar) CaseUrl,
    'http://impacttest/Tract/Edit/' + cast(t.Id as varchar) TractUrl,
    'http://impacttest/TractPropertyAccount/Edit/' + cast(tpa.Id as varchar) AccountUrl
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  join TractTaxRecord tta
    on tpa.Id = tta.TractPropertyAccount_id
  join Subjurisdiction s
    on tta.Subjurisdiction_id = s.Id
  join Jurisdiction sj
    on s.Jurisdiction_id = sj.Id
  join Tract t
    on tpa.Tract_id = t.Id
  join [Case] c 
    on t.Case_id = c.Id
where sj.Id != j.Id
order by j.JurisdictionCode, s.SubjurisdictionCode, c.ControlNumber, c.CauseNumber, t.AccountNumber