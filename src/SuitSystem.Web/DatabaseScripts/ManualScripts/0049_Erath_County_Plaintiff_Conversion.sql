
-- Plaintiffs


select COUNT(*)
from Party p
  join Subjurisdiction s
	on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
	on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L072'


select p.*
from Party p
  join Subjurisdiction s
	on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
	on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L072'


update p
set Name = 'County of Erath'
from Party p
  join Subjurisdiction s
	on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
	on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L072'

-- 540

select p.*
from Party p
  join Subjurisdiction s
	on p.ClientSubjurisdiction_id = s.Id
  join Jurisdiction j
	on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L072'
  and Name != 'County of Erath'
