

select c.ControlNumber, c.CauseNumber, c.CaseStatus, t.AccountNumber TractAccountNumber, 
       tpa.AccountNumber TractPropAccountNumber, 
	   sum(case when ttr.TractPropertyAccount_id is null then 0 else 1 end) TractTaxRecords,
	   sum(ttr.BaseTax) BaseTax, 'http://impact/Case/Details/' + CAST(c.Id as varchar) CaseLink
from tractpropertyaccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  left join TractTaxRecord ttr
    on tpa.Id = ttr.TractPropertyAccount_id
  join Tract t
    on tpa.Tract_id = t.Id
  join [Case] c
    on t.Case_id = c.Id
where j.JurisdictionCode = 'L067C1'
group by c.Id, c.ControlNumber, c.CauseNumber, c.CaseStatus, t.AccountNumber,
       tpa.AccountNumber
order by c.CauseNumber, tpa.AccountNumber


select COUNT(*)
from tractpropertyaccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  left join TractTaxRecord ttr
    on tpa.Id = ttr.TractPropertyAccount_id
where j.JurisdictionCode = 'L067C1'
  and ttr.TractPropertyAccount_id is null

select TractInactive, TractPropertyAccountInactive, COUNT(*) accounts, SUM(TaxRecords) TaxRecords
from ( select t.Inactive TractInactive, tpa.Inactive TractPropertyAccountInactive, tpa.Id, COUNT(*) TaxRecords
		from tractpropertyaccount tpa
		  join Jurisdiction j
			on tpa.Jurisdiction_id = j.Id
		  join Tract t
		    on tpa.Tract_id = t.Id
		  join TractTaxRecord ttr
			on tpa.Id = ttr.TractPropertyAccount_id
		where j.JurisdictionCode = 'L067C1'
		group by t.Inactive, tpa.Inactive, tpa.Id
	) a
group by TractInactive, TractPropertyAccountInactive


select COUNT(*)
from tractpropertyaccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  join TractTaxRecord ttr
    on tpa.Id = ttr.TractPropertyAccount_id
where j.JurisdictionCode = 'L067C1'


delete ttr
from tractpropertyaccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  join TractTaxRecord ttr
    on tpa.Id = ttr.TractPropertyAccount_id
where j.JurisdictionCode = 'L067C1'


select COUNT(*)
from tractpropertyaccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  join TractTaxRecord ttr
    on tpa.Id = ttr.TractPropertyAccount_id
where j.JurisdictionCode = 'L067C1'
