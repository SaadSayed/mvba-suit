

select j.JurisdictionCode + ': ' + j.ContractSortName BankruptcyPropertyAccountJurisdiction, 
       sj.JurisdictionCode + ': ' + sj.ContractSortName  BankruptcyTaxRecordJurisdiction,
       s.SubjurisdictionCode + ': ' + s.ContractSortName Subjurisdiction,
    bc.CaseNumber, 
    bt.AccountNumber TractAccountNumber,
    bpa.AccountNumber AccountNumber,
    'http://impacttest/BankruptcyCase/Details/' + cast(bc.Id as varchar) BankruptcyCaseUrl,
    'http://impacttest/BankruptcyTract/Edit/' + cast(bt.Id as varchar) BankruptcyTractUrl,
    'http://impacttest/BankruptcyPropertyAccount/Edit/' + cast(bpa.Id as varchar) BankruptcyAccountUrl
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
  join BankruptcyTaxRecord bta
    on bpa.Id = bta.BankruptcyPropertyAccount_id
  join Subjurisdiction s
    on bta.Subjurisdiction_id = s.Id
  join Jurisdiction sj
    on s.Jurisdiction_id = sj.Id
  join BankruptcyTract bt
    on bpa.BankruptcyTract_id = bt.Id
  join BankruptcyCase bc 
    on bt.BankruptcyCase_id = bc.Id
where sj.Id != j.Id
order by j.JurisdictionCode, s.SubjurisdictionCode, bc.CaseNumber, bt.AccountNumber

select count(*) Cases, sum(PropertyAccounts) PropertyAccounts, sum(TaxRecords) TaxRecords
from (select a.BankruptcyCaseId, count(*) PropertyAccounts, sum(TaxRecords) TaxRecords
		from ( select bc.Id BankruptcyCaseId, bpa.Id BankruptcyPropertyAccountId, count(*) TaxRecords
				from BankruptcyPropertyAccount bpa
				  join Jurisdiction j
					on bpa.Jurisdiction_id = j.Id
				  join BankruptcyTaxRecord btr
					on bpa.Id = btr.BankruptcyPropertyAccount_id
				  join Subjurisdiction s
					on btr.Subjurisdiction_id = s.Id
				  join Jurisdiction sj
					on s.Jurisdiction_id = sj.Id
				  join BankruptcyTract bt
					on bpa.BankruptcyTract_id = bt.Id
				  join BankruptcyCase bc 
					on bt.BankruptcyCase_id = bc.Id
				where sj.Id != j.Id
				group by bc.Id, bpa.Id
			  ) a
		group by a.BankruptcyCaseId
	  ) b

-- Cases	PropertyAccounts	TaxRecords
-- 1,094	     4,063	          14,398


delete btr
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
  join BankruptcyTaxRecord btr
    on bpa.Id = btr.BankruptcyPropertyAccount_id
  join Subjurisdiction s
    on btr.Subjurisdiction_id = s.Id
  join Jurisdiction sj
    on s.Jurisdiction_id = sj.Id
  join BankruptcyTract bt
    on bpa.BankruptcyTract_id = bt.Id
  join BankruptcyCase bc 
    on bt.BankruptcyCase_id = bc.Id
where sj.Id != j.Id


select count(*) Cases, sum(PropertyAccounts) PropertyAccounts, sum(TaxRecords) TaxRecords
from (select a.BankruptcyCaseId, count(*) PropertyAccounts, sum(TaxRecords) TaxRecords
		from ( select bc.Id BankruptcyCaseId, bpa.Id BankruptcyPropertyAccountId, count(*) TaxRecords
				from BankruptcyPropertyAccount bpa
				  join Jurisdiction j
					on bpa.Jurisdiction_id = j.Id
				  join BankruptcyTaxRecord btr
					on bpa.Id = btr.BankruptcyPropertyAccount_id
				  join Subjurisdiction s
					on btr.Subjurisdiction_id = s.Id
				  join Jurisdiction sj
					on s.Jurisdiction_id = sj.Id
				  join BankruptcyTract bt
					on bpa.BankruptcyTract_id = bt.Id
				  join BankruptcyCase bc 
					on bt.BankruptcyCase_id = bc.Id
				where sj.Id != j.Id
				group by bc.Id, bpa.Id
			  ) a
		group by a.BankruptcyCaseId
	  ) b


select j.JurisdictionCode + ': ' + j.ContractSortName BankruptcyPropertyAccountJurisdiction, 
       sj.JurisdictionCode + ': ' + sj.ContractSortName  BankruptcyTaxRecordJurisdiction,
       s.SubjurisdictionCode + ': ' + s.ContractSortName Subjurisdiction,
    bc.CaseNumber, 
    bt.AccountNumber TractAccountNumber,
    bpa.AccountNumber AccountNumber,
    'http://impacttest/BankruptcyCase/Details/' + cast(bc.Id as varchar) BankruptcyCaseUrl,
    'http://impacttest/BankruptcyTract/Edit/' + cast(bt.Id as varchar) BankruptcyTractUrl,
    'http://impacttest/BankruptcyPropertyAccount/Edit/' + cast(bpa.Id as varchar) BankruptcyAccountUrl
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
  join BankruptcyTaxRecord bta
    on bpa.Id = bta.BankruptcyPropertyAccount_id
  join Subjurisdiction s
    on bta.Subjurisdiction_id = s.Id
  join Jurisdiction sj
    on s.Jurisdiction_id = sj.Id
  join BankruptcyTract bt
    on bpa.BankruptcyTract_id = bt.Id
  join BankruptcyCase bc 
    on bt.BankruptcyCase_id = bc.Id
where sj.Id != j.Id
order by j.JurisdictionCode, s.SubjurisdictionCode, bc.CaseNumber, bt.AccountNumber