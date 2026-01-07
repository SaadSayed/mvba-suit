

-- Remove TractPropertyAccounts that do not have 

select c.ControlNumber, c.CauseNumber, c.DateCreated, c.FileDate, 
       j.ContractSortName,
	   tpa.AccountNumber, tpa.AssessedName,
       'http://impact/Case/Details/' + cast(c.Id as varchar) CaseUrl,
	   'http://impact/app/#/tract/' + cast(c.Id as varchar) + '/' + cast(t.Id as varchar) + '/edit' TractUrl,
	   'http://impact/app/#/tractPropertyAccount/' + cast(c.Id as varchar) + '/' + cast(t.Id as varchar) + '/' + cast(tpa.Id as varchar) + '/edit' TractPropertyAccountUrl
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  join Tract t
    on tpa.Tract_id = t.Id
  join [Case] c
    on t.Case_id = c.Id
where j.JurisdictionCode = 'L067C1'

-- 52 accounts


select distinct Tract_id
into #Tracts
from TractPropertyAccount tpa
  join Jurisdiction j
	on tpa.Jurisdiction_id = j.Id
  join Tract t
	on tpa.Tract_id = t.Id
  join [Case] c
	on t.Case_id = c.Id
where j.JurisdictionCode = 'L067C1'
order by Tract_id

-- How many tracts are involved, how many accounts for those tracts?
-- Want to see if there will be any empty tracts after deleting the accounts.

select t.Id, COUNT(*)
from Tract t
  join TractPropertyAccount tpa
    on t.Id = tpa.Tract_id
where t.Id in ( select Tract_id
                from #Tracts
            )
group by t.Id 
order by COUNT(*)


select *
from JudgmentTaxRecord
where TractPropertyAccount_Id in (select distinct tpa.Id
									from TractPropertyAccount tpa
									  join Jurisdiction j
										on tpa.Jurisdiction_id = j.Id
									  join Tract t
										on tpa.Tract_id = t.Id
									  join [Case] c
										on t.Case_id = c.Id
									where j.JurisdictionCode = 'L067C1'
								)

-- 165 judgment tax records

delete
from JudgmentTaxRecord
where TractPropertyAccount_Id in (select distinct tpa.Id
									from TractPropertyAccount tpa
									  join Jurisdiction j
										on tpa.Jurisdiction_id = j.Id
									  join Tract t
										on tpa.Tract_id = t.Id
									  join [Case] c
										on t.Case_id = c.Id
									where j.JurisdictionCode = 'L067C1'
								)

-- There are a couple of Tract Tax Records. These were removed before.
-- Not sure why they are in the backup from 2/26/2019. These tax records do not appear
-- in production as of the morning of 2/27/2019. Were they removed manually?

select c.ControlNumber, tpa.AccountNumber, 
	   ttr.TaxYear, s.SubjurisdictionCode, 
	   s.ContractSortName SubjurisdictionName,
       ttr.DelinquencyDate, ttr.BaseTax, 
	   ttr.MaintenanceOperationsTax, ttr.InterestSinkingTax, 
	   ttr.CancelIndicator, ttr.PaidIndicator
from TractTaxRecord ttr
  join TractPropertyAccount tpa
    on ttr.TractPropertyAccount_id = tpa.Id
  join Tract t
    on tpa.Tract_id = t.Id
  join [Case] c
    on t.Case_id = c.Id
  join Subjurisdiction s
    on ttr.Subjurisdiction_id = s.Id
where ttr.TractPropertyAccount_id in (select distinct tpa.Id
									from TractPropertyAccount tpa
									  join Jurisdiction j
										on tpa.Jurisdiction_id = j.Id
									  join Tract t
										on tpa.Tract_id = t.Id
									  join [Case] c
										on t.Case_id = c.Id
									where j.JurisdictionCode = 'L067C1'
								)


delete
from TractTaxRecord
where TractPropertyAccount_id in (select distinct tpa.Id
									from TractPropertyAccount tpa
									  join Jurisdiction j
										on tpa.Jurisdiction_id = j.Id
									  join Tract t
										on tpa.Tract_id = t.Id
									  join [Case] c
										on t.Case_id = c.Id
									where j.JurisdictionCode = 'L067C1'
								)

delete
from TractPropertyAccount
where Id in (select distinct tpa.Id
				from TractPropertyAccount tpa
				  join Jurisdiction j
					on tpa.Jurisdiction_id = j.Id
				  join Tract t
					on tpa.Tract_id = t.Id
				  join [Case] c
					on t.Case_id = c.Id
				where j.JurisdictionCode = 'L067C1'
			)


-- Are there any empty tracts?

select t.Id, COUNT(*)
from Tract t
  join TractPropertyAccount tpa
    on t.Id = tpa.Tract_id
where t.Id in ( select Tract_id
                from #Tracts
            )
group by t.Id 
having COUNT(*) = 0

-- None.


-- Are there any tract property accounts left for City of Gorman?

select c.ControlNumber, c.CauseNumber, c.DateCreated, c.FileDate, 
       j.ContractSortName,
	   tpa.AccountNumber, tpa.AssessedName,
       'http://impact/Case/Details/' + cast(c.Id as varchar) CaseUrl,
	   'http://impact/app/#/tract/' + cast(c.Id as varchar) + '/' + cast(t.Id as varchar) + '/edit' TractUrl,
	   'http://impact/app/#/tractPropertyAccount/' + cast(c.Id as varchar) + '/' + cast(t.Id as varchar) + '/' + cast(tpa.Id as varchar) + '/edit' TractPropertyAccountUrl
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
  join Tract t
    on tpa.Tract_id = t.Id
  join [Case] c
    on t.Case_id = c.Id
where j.JurisdictionCode = 'L067C1'




select c.ControlNumber, c.CauseNumber, c.DateCreated, c.FileDate, c.JudgmentDate,
       j.ContractSortName JurisdictionName, p.ClientType, p.PartyType, p.Name,
       'http://impact/Case/Details/' + cast(c.Id as varchar) url
from Party p
  join Subjurisdiction s
    on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
  join [Case] c
    on p.Case_id = c.Id
where j.JurisdictionCode = 'L067C1'
order by DateCreated desc

-- 45 parties

delete
from Party
where Id in ( select p.Id
				from Party p
				  join Subjurisdiction s
					on p.ClientSubjurisdiction_id = s.Id
				  join Jurisdiction j
					on s.Jurisdiction_id = j.Id
				  join [Case] c
					on p.Case_id = c.Id
				where j.JurisdictionCode = 'L067C1'
             )


select c.ControlNumber, c.CauseNumber, c.DateCreated, c.FileDate, c.JudgmentDate,
       j.ContractSortName, p.ClientType, p.PartyType, p.Name,
       'http://impact/Case/Details/' + cast(c.Id as varchar) url
from Party p
  join Subjurisdiction s
    on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
  join [Case] c
    on p.Case_id = c.Id
where j.JurisdictionCode = 'L067C1'
