

select count(*)
from [Case] c
where c.Hash = 0

-- 18

select count(*)
from [Case] c
where SuitType in ('taxwarrant', 'suit')
  and CauseNumber is null
  and PlaintiffStyling = 'Pecos-Barstow-Toyah Independent School District et al'

-- 1769

update c
set Hash = 0
from [Case] c
where SuitType in ('taxwarrant', 'suit')
  and CauseNumber is null
  and PlaintiffStyling = 'Pecos-Barstow-Toyah Independent School District et al'


-- 1769 rows updated

select count(*)
from [Case] c
where c.Hash = 0

-- 1787 rows. These are the suits that should get updated when running Export Suits from the dashboard.

