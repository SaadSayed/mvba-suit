
select cty.Name,
	   sum(Case when c.CauseNumber not like 'TX%' then 1 else 0 end) DoesntStartWithTX,
	   sum(Case when c.CauseNumber like 'TX%' and c.CauseNumber like 'TX0%' then 1 else 0 end) StartWithTX0,
	   sum(Case when c.CauseNumber like 'TX%' and c.CauseNumber not like 'TX0%' then 1 else 0 end) StartWithTXNot0,
	   sum(Case when c.CauseNumber is null then 1 else 0 end) NoCauseNumber,
	   count(*) accounts
from [Case] c
  join County cty 
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Grimes'
group by cty.Name


select cty.Name, c.CauseNumber,
       right(c.CauseNumber, len(c.CauseNumber) - 2) CauseNumberNoTX,
	   'TX0' + right(c.CauseNumber, len(c.CauseNumber) - 2) NewCauseNumber
from [Case] c
  join County cty 
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Grimes'
  and c.CauseNumber like 'TX%'
  and c.CauseNumber not like 'TX0%'

update c
set c.CauseNumber = 'TX0' + right(c.CauseNumber, len(c.CauseNumber) - 2),
    c.Hash = 0
from [Case] c
  join County cty 
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Grimes'
  and c.CauseNumber like 'TX%'
  and c.CauseNumber not like 'TX0%'

select cty.Name,
	   sum(Case when c.CauseNumber not like 'TX%' then 1 else 0 end) DoesntStartWithTX,
	   sum(Case when c.CauseNumber like 'TX%' and c.CauseNumber like 'TX0%' then 1 else 0 end) StartWithTX0,
	   sum(Case when c.CauseNumber like 'TX%' and c.CauseNumber not like 'TX0%' then 1 else 0 end) StartWithTXNot0,
	   sum(Case when c.CauseNumber is null then 1 else 0 end) NoCauseNumber,
	   count(*) accounts
from [Case] c
  join County cty 
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Grimes'
group by cty.Name


select cty.Name FilingCounty, c.ControlNumber, c.CauseNumber, c.FileDate,
       c.Id, 'http://impact/#/suitCase/' + Cast(c.Id as varchar) CaseUrl
from [Case] c
  join County cty 
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Grimes'
  and c.CauseNumber not like 'TX%'
