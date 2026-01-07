



select bpa.AccountNumber 
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L107'
  and replace(translate(bpa.AccountNumber, ' !"#$%&''()*+,-./:;<=>?@[\]^_`{|}~', replicate(' ', 33)), ' ', '') != bpa.AccountNumber

update bpa
set AccountNumber = replace(translate(bpa.AccountNumber, ' !"#$%&''()*+,-./:;<=>?@[\]^_`{|}~', replicate(' ', 33)), ' ', '')
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L107'
  and replace(translate(bpa.AccountNumber, ' !"#$%&''()*+,-./:;<=>?@[\]^_`{|}~', replicate(' ', 33)), ' ', '') != bpa.AccountNumber



select tpa.AccountNumber
       from TractPropertyAccount tpa
         join Jurisdiction j
           on tpa.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L107'
  and replace(translate(tpa.AccountNumber, ' !"#$%&''()*+,-./:;<=>?@[\]^_`{|}~', replicate(' ', 33)), ' ', '') != tpa.AccountNumber


update tpa
set AccountNumber = replace(translate(tpa.AccountNumber, ' !"#$%&''()*+,-./:;<=>?@[\]^_`{|}~', replicate(' ', 33)), ' ', '')
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L107'
  and replace(translate(tpa.AccountNumber, ' !"#$%&''()*+,-./:;<=>?@[\]^_`{|}~', replicate(' ', 33)), ' ', '') != tpa.AccountNumber


select bpa.AccountNumber 
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L107'
  and replace(translate(bpa.AccountNumber, ' !"#$%&''()*+,-./:;<=>?@[\]^_`{|}~', replicate(' ', 33)), ' ', '') != bpa.AccountNumber


select tpa.AccountNumber
       from TractPropertyAccount tpa
         join Jurisdiction j
           on tpa.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L107'
  and replace(translate(tpa.AccountNumber, ' !"#$%&''()*+,-./:;<=>?@[\]^_`{|}~', replicate(' ', 33)), ' ', '') != tpa.AccountNumber
