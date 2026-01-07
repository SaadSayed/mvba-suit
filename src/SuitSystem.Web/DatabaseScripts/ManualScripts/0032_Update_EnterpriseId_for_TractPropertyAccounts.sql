
select *
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.id
where tpa.EnterpriseId = 0 
  and tpa.AccountNumber = 'P000185381'

update tpa
set EnterpriseId = 515252
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.id
where tpa.EnterpriseId = 0 
  and tpa.AccountNumber = 'P000185381'


select *
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.id
where tpa.EnterpriseId = 0 
  and tpa.AccountNumber = 'P000208305'

update tpa
set EnterpriseId = 5747976
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.id
where tpa.EnterpriseId = 0 
  and tpa.AccountNumber = 'P000208305'
