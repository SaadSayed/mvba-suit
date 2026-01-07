

-- Verify that there are no cases with CaseStatus PreSuit, but have File Dates or Cause Numbers

select *
from [Case] c
where c.CaseStatus = 'presuit'
  and ( c.FileDate is not null
    or c.CauseNumber is not null
	)

-- Verify that there are no cases without File Dates or Cause Numbers that do
-- not have a Case Status of PreSuit

select c.ControlNumber, c.Inactive, c.DateCreated, c.CaseStatus, c.CauseNumber, c.FileDate
from [Case] c
where c.CaseStatus != 'presuit'
  and ( c.FileDate is null
    or c.CauseNumber is null
	) 
order by c.DateCreated

-- There are 29, all with a case status of dismissed. That is okay.

-- Confirm that there are no cases with cause numbers, but not file dates

select c.ControlNumber, c.Inactive, c.DateCreated, c.CaseStatus, c.CauseNumber, c.FileDate
from [Case] c
where FileDate is null
  and CauseNumber is not null

-- None. Yay!


-- Suspicious Fees on PreSuits:

-- Confirm that there are no Case Fees for presuits that have a
-- CaseFee.Type that is not titleresearchfee, but looks like a 
-- Title Research Fee.

select c.ControlNumber, c.SuitType, c.CauseNumber, c.DateCreated CaseDateCreated,
			   IsNull(cf.Type,'') "Case Fee Type",
			   IsNull(cf.Description, '') "Case Fee Description", IsNull(cf.Amount, 0) FeeAmount,
			   case when cf.Id is null then 0 else 1 end FeeRecords,
			   'http://impact/#/suitCase/' +c.ControlNumber CaseUrl
from [Case] c
  join County cty 
    on c.FilingCounty_id = cty.Id
  left join CaseFee cf
    on c.Id = cf.Case_id
where c.CaseStatus = 'presuit'		
  and cf.Type is not null
  and cf.Type != 'titleresearchfee'
  and IsNull(cf.Description, '') not like '%Mowing Lien%'
  and IsNull(cf.Description, '') not like '%Municipal Lien%'
  and IsNull(cf.Description, '') != 'FFA Airplane Research Fee'
  and IsNull(cf.Description, '') != 'Municiapl Lien - City of Abilene'
  and IsNull(cf.Description, '') != 'Court Costs'
  and IsNull(cf.Description, '') != 'Publication Fee'
  and IsNull(cf.Description, '') != 'Non-sufficient Funds'
  and IsNull(cf.Description, '') != 'Lot Cleaning Lien'
  and IsNull(cf.Description, '') != 'City Lien'
  and IsNull(cf.Description, '') != 'Ad Litem Fee'


-- There are 0 fees that are not Title Research Fees, but the have a description
-- that indicates they are, in fact, Title Research Fees or have the same amount
-- as Title Research Fees.

select count(*)
from [Case] c
  join CaseFee cf
    on c.Id = cf.Case_id
where c.CaseStatus = 'PreSuit'
  and cf.Type = 'titleresearchfee'
  and cf.Amount = 225;

-- 33,972 fees


select cf.Type, cf.Amount, count(*)
from [Case] c
  join CaseFee cf
    on c.Id = cf.Case_id
where c.CaseStatus = 'PreSuit'
  and cf.Type = 'titleresearchfee'
group by cf.Type, cf.Amount
order by cf.Amount


update cf
set cf.Amount = 275
from [Case] c
  join CaseFee cf
    on c.Id = cf.Case_id
where c.CaseStatus = 'PreSuit'
  and cf.Type = 'titleresearchfee'
  and cf.Amount = 225;

-- 33,972 fees updated.


select cf.Type, cf.Amount, count(*) Cases
from [Case] c
  join CaseFee cf
    on c.Id = cf.Case_id
where c.CaseStatus = 'PreSuit'
  and cf.Type = 'titleresearchfee'
group by cf.Type, cf.Amount
order by cf.Amount

select cty.Name FilingCounty, c.ControlNumber, c.CauseNumber, c.DateCreated, 
       c.PlaintiffStyling, c.DefendantStyling, cf.Type FeeType, cf.Amount,
	   'http://impact/#/suitCase/' + c.ControlNumber CaseUrl
from [Case] c
  join CaseFee cf
    on c.Id = cf.Case_id
  join County cty
    on c.FilingCounty_id = cty.Id
where c.CaseStatus = 'PreSuit'
  and cf.Type = 'titleresearchfee'
  and cf.Amount != 275
  and cty.Name not in ('Reeves', 'Ward')
order by FilingCounty, DateCreated

