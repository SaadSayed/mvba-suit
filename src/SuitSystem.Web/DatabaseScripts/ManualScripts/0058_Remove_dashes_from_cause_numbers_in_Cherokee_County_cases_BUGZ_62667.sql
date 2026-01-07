

select cty.Name FilingCounty, c.ControlNumber, c.CauseNumber, 
       replace(c.CauseNumber, '-', '') CauseNumberNoDashes
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Cherokee'
  and c.CauseNumber is not null
  and c.CauseNumber like '%-%'
order by c.FileDate desc


update c
set c.CauseNumber = replace(c.CauseNumber, '-', '')
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Cherokee'
  and c.CauseNumber is not null
  and c.CauseNumber like '%-%'


select cty.Name FilingCounty, c.ControlNumber, c.CauseNumber, 
       replace(c.CauseNumber, '-', '') CauseNumberNoDashes
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where cty.Name = 'Cherokee'
  and c.CauseNumber is not null
  and c.CauseNumber like '%-%'
order by c.FileDate desc
