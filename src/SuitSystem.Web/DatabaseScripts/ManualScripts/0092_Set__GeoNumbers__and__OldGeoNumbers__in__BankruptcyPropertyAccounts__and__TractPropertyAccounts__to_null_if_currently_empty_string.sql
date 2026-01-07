

-- See which jurisdictions have accounts 
-- with empty strings for GeoNumbers or OldGeoNumbers.


select j.JurisdictionCode, bpa.GeoNumber, count(*)
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
where bpa.GeoNumber = ''
group by j.JurisdictionCode, bpa.GeoNumber
order by count(*) desc


select j.JurisdictionCode, bpa.OldGeoNumber, count(*)
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
where bpa.OldGeoNumber = ''
group by j.JurisdictionCode, bpa.OldGeoNumber
order by count(*) desc


select j.JurisdictionCode, tpa.GeoNumber, count(*)
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
where tpa.GeoNumber = ''
group by j.JurisdictionCode, tpa.GeoNumber
order by count(*) desc


select j.JurisdictionCode, tpa.OldGeoNumber, count(*)
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
where tpa.OldGeoNumber = ''
group by j.JurisdictionCode, tpa.OldGeoNumber
order by count(*) desc


-- Set all of the GeoNumbers and OldGeoNumbers for
-- BankruptcyPropertyAccounts and TractPropertyAccounts
-- to null if they are set to empty strings.

update BankruptcyPropertyAccount
set GeoNumber = null
where GeoNumber = ''


update BankruptcyPropertyAccount
set OldGeoNumber = null
where OldGeoNumber = ''

update TractPropertyAccount
set GeoNumber = null
where GeoNumber = ''


update TractPropertyAccount
set OldGeoNumber = null
where OldGeoNumber = ''


-- Verify that no GeoNumbers or OldGeoNumbers
-- are set to empty strings after the update.

select j.JurisdictionCode, bpa.GeoNumber, count(*)
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
where bpa.GeoNumber = ''
group by j.JurisdictionCode, bpa.GeoNumber
order by count(*) desc


select j.JurisdictionCode, bpa.OldGeoNumber, count(*)
from BankruptcyPropertyAccount bpa
  join Jurisdiction j
    on bpa.Jurisdiction_id = j.Id
where bpa.OldGeoNumber = ''
group by j.JurisdictionCode, bpa.OldGeoNumber
order by count(*) desc


select j.JurisdictionCode, tpa.GeoNumber, count(*)
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
where tpa.GeoNumber = ''
group by j.JurisdictionCode, tpa.GeoNumber
order by count(*) desc


select j.JurisdictionCode, tpa.OldGeoNumber, count(*)
from TractPropertyAccount tpa
  join Jurisdiction j
    on tpa.Jurisdiction_id = j.Id
where tpa.OldGeoNumber = ''
group by j.JurisdictionCode, tpa.OldGeoNumber
order by count(*) desc