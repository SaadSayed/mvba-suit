
select Id, Name, len(Name), left(Name, len(Name) - 2)
from EFileTexasPartyTypeConfiguration
where Name like '% *'

update EFileTexasPartyTypeConfiguration
set Name = left(Name, len(Name) - 2)
where Name like '% *'


select Id, Name, len(Name), left(Name, len(Name) - 2)
from EFileTexasPartyTypeConfiguration
where Name like '% *'

select Name, COUNT(*)
from EFileTexasPartyTypeConfiguration
group by Name
order by COUNT(*) desc

