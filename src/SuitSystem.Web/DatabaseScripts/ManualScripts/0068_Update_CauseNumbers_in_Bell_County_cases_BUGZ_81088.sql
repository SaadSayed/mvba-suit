
select len(c.CauseNumber), count(*)
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Bell'
  and c.CauseNumber like '%-C'
group by len(c.CauseNumber)

select c.CauseNumber OldCauseNumber, replace(replace(c.CauseNumber, ',', ''), '-C', '') NewCauseNumber 
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Bell'
  and c.CauseNumber is not null
  and rtrim(c.CauseNumber) like '%-C'

update c 
set c.CauseNumber = replace(replace(c.CauseNumber, ',', ''), '-C', '')
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Bell'
  and c.CauseNumber is not null
  and rtrim(c.CauseNumber) like '%-C'



select len(c.CauseNumber), count(*)
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Bell'
  and rtrim(c.CauseNumber) like '%-B'
group by len(c.CauseNumber)


select c.CauseNumber OldCauseNumber, replace(replace(c.CauseNumber, ',', ''), '-B', '') NewCauseNumber 
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Bell'
  and c.CauseNumber is not null
  and rtrim(c.CauseNumber) like '%-B'


update c 
set c.CauseNumber = replace(replace(c.CauseNumber, ',', ''), '-B', '')
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Bell'
  and c.CauseNumber is not null
  and rtrim(c.CauseNumber) like '%-B'


select c.CauseNumber
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Bell'
  and c.CauseNumber is not null
order by c.CauseNumber

select c.ControlNumber, c.CauseNumber
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Bell'
  and c.CauseNumber is not null
  and (len(c.CauseNumber) != 6
    or c.CauseNumber like '%-%'
	or c.CauseNumber like '%,%'
	or c.CauseNumber like '%C%'
	or c.CauseNumber like '%B%'
	)
