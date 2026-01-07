
select *
from Jurisdiction
where Id in (9054, 9057)

-- How many cases have accounts in the affected jurisdictions?
select distinct c.Id Case_id, c.ControlNumber, c.CauseNumber
into #wmbLeonCases
from [Case] c
  join Tract t
    on c.Id = t.Case_id
  join TractPropertyAccount tpa
    on t.Id = tpa.Tract_id
where tpa.Jurisdiction_id in (9054, 9057)

-- 36 cases

select *
from #wmbLeonCases
order by CauseNumber, ControlNumber

-- Are there any cases that have ClientSubjurisdictions from the affected jurisdictions
-- that do not have any property accounts?

select *
from #wmbLeonCases wlc
  right join Party p
    on wlc.Case_id = p.Case_id
where wlc.Case_id is null
  and ClientSubjurisdiction_id in ( select Id
									from Subjurisdiction
									where Jurisdiction_id in (9054, 9057)
									)
									
-- None! This means we can focus on the 80 affected cases.									


-- For these cases, how many tracts do not have any property accounts?

select *
from Tract t
  left join TractPropertyAccount tpa
    on t.Id = tpa.Tract_id
where t.Case_id in ( select distinct c.Id Case_id
					 from [Case] c
					   join Tract t
					     on c.Id = t.Case_id
					   join TractPropertyAccount tpa
						 on t.Id = tpa.Tract_id
					 where tpa.Jurisdiction_id in (9054, 9057)
					)
  and tpa.Tract_id is null
  
-- None. That is what we expect.
  
 
-- Identify TractTaxRecords for accounts in affected jurisdictions:
   
select *
from TractTaxRecord ttr
  join TractPropertyAccount tpa
    on ttr.TractPropertyAccount_id = tpa.Id
where tpa.Jurisdiction_id in (9054, 9057)

-- 303 rows

-- Delete TractTaxRecords for accounts in affected jurisdictions:

delete ttr
from TractTaxRecord ttr
  join TractPropertyAccount tpa
    on ttr.TractPropertyAccount_id = tpa.Id
where tpa.Jurisdiction_id in (9054, 9057)

-- 303 rows deleted

-- Identify JudgmentTaxRecords for accounts in affected jurisdictions:

select *
from JudgmentTaxRecord jtr
  join TractPropertyAccount tpa
    on jtr.TractPropertyAccount_id = tpa.Id
where tpa.Jurisdiction_id in (9054, 9057)

-- 114 rows

-- Delete JudgmentTaxRecords for accounts in affected jurisdictions:

delete jtr
from JudgmentTaxRecord jtr
  join TractPropertyAccount tpa
    on jtr.TractPropertyAccount_id = tpa.Id
where tpa.Jurisdiction_id in (9054, 9057)

-- 114 rows deleted

-- Identify TractPropertyAccounts in affected jurisdictions

select *
from TractPropertyAccount tpa
where tpa.Jurisdiction_id in (9054, 9057)

-- 66 rows

-- Delete TractPropertyAccounts in affected jurisdictions

delete
from TractPropertyAccount
where Jurisdiction_id in (9054, 9057)

-- 66 rows deleted

-- Identify DefendantTract relationships for Tracts that no longer
-- have TractPropertyAccounts.

select *
from Tract t
  join #wmbLeonCases wlc
    on t.Case_id = wlc.Case_id
  join DefendantTract dt
    on t.Id = dt.Tract_id
  left join TractPropertyAccount tpa
    on t.Id = tpa.Tract_id
where tpa.Tract_id is null

-- 3 rows

-- Delete DefendantTract relationships for Tracts that no longer
-- have TractPropertyAccounts.

delete dt
from Tract t
  join #wmbLeonCases wlc
    on t.Case_id = wlc.Case_id
  join DefendantTract dt
    on t.Id = dt.Tract_id
  left join TractPropertyAccount tpa
    on t.Id = tpa.Tract_id
where tpa.Tract_id is null

-- 3 rows deleted

-- Identify Tracts that no longer have TractPropertyAccounts

select *
from Tract t
  join #wmbLeonCases wlc
    on t.Case_id = wlc.Case_id
  left join TractPropertyAccount tpa
    on t.Id = tpa.Tract_id
where tpa.Tract_id is null

-- 4 rows

-- Delete Tracts that no longer have TractPropertyAccounts

delete t
from Tract t
  join #wmbLeonCases wlc
    on t.Case_id = wlc.Case_id
  left join TractPropertyAccount tpa
    on t.Id = tpa.Tract_id
where tpa.Tract_id is null

-- 4 rows deleted

-- Identify Parties (Plaintiffs) for ClientSubjurisdictions in the 
-- affected Jurisdictions

select *
from Party p
  join #wmbLeonCases wlc
    on p.Case_id = wlc.Case_id
where ClientSubjurisdiction_id in ( select Id
									from Subjurisdiction
									where Jurisdiction_id in (9054, 9057)
									)
									
-- 35 rows									


-- Delete Parties (Plaintiffs) for ClientSubjurisdictions in the 
-- affected Jurisdictions
									
delete p
from Party p
  join #wmbLeonCases wlc
    on p.Case_id = wlc.Case_id
where ClientSubjurisdiction_id in ( select Id
									from Subjurisdiction
									where Jurisdiction_id in (9054, 9057)
									)
									
-- 35 rows deleted									

-- Cases without Parties (Plaintiffs)

select wlc.Case_id, c.ControlNumber, c.CauseNumber
from #wmbLeonCases wlc
  join [Case] c
    on wlc.Case_id = c.Id
  left join Party p
    on wlc.Case_id = p.Case_id
where p.Case_id is null

-- no rows

-- Defendants without Tracts 

select wlc.Case_id, c.ControlNumber, c.CauseNumber, d.*
from #wmbLeonCases wlc
  join [Case] c
    on wlc.Case_id = c.Id
  join Defendant d
    on c.Id = d.Case_id
  left join DefendantTract dt
    on d.Id = dt.Defendant_id
where dt.Defendant_id is null

-- 9 rows

-- How many bankruptcies involve the affected jurisdictions
    
select * --distinct bc.Id BankruptcyCase_id, bc.CaseNumber
from BankruptcyCase bc
  join BankruptcyTract bt
    on bc.Id = bt.BankruptcyCase_id
  join BankruptcyPropertyAccount bpa
    on bt.Id = bpa.BankruptcyTract_id
where bpa.Jurisdiction_id in (9054, 9057)

-- no row