

select Name, count(*)
from Party
where Name like '%Cherokee%'
  and Name like '%Appraisal District%'
group by Name


update Party
set Name = 'Cherokee Central Appraisal District'
where Name = 'Cherokee County Appraisal District'


select Name, count(*)
from Party
where Name like '%Cherokee%'
  and Name like '%Appraisal District%'
group by Name