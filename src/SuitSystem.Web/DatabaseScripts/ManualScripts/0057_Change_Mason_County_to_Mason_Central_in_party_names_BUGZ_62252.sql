

-- Mason County Parties:

select c.ControlNumber, c.CauseNumber, cty.Name FilingCounty, c.DateCreated,
       c.FileDate, p.ClientType, p.PartyType, p.Name, 
	   'http://impact/Case/Details/' + cast(c.Id as varchar) CaseUrl
from Party p
  join [Case] c
    on p.Case_id = c.Id
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Mason'
  or p.Name like '%Mason%'
order by c.DateCreated desc

-- Parties with Mason in the name

select Name, COUNT(*) parties
from Party
where Name like '%Mason%'
group by Name

--Name	parties
--Mason Central Appraisal District	41
--Mason County Appraisal District	48

-- 48 names to change


update party
set name = 'Mason Central Appraisal District' 
where name = 'Mason County Appraisal District'


select Name, COUNT(*) parties
from Party
where Name like '%Mason%'
group by Name

-- All updated to Mason Central Appraisal District