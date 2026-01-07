select j.jurisdictionCode, j.ContractSortName JurisdictionName,
       s.SubjurisdictionCode, s.ContractSortName SubjurisdictionName,
	   s.AttorneyFeeRate
from Subjurisdiction s
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L093AD'

update s
set AttorneyFeeRate = 0.15
from Subjurisdiction s
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L093AD'


select j.jurisdictionCode, j.ContractSortName JurisdictionName,
       s.SubjurisdictionCode, s.ContractSortName SubjurisdictionName,
	   s.AttorneyFeeRate
from Subjurisdiction s
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where j.JurisdictionCode = 'L093AD'


