

select COUNT(*)
from Subjurisdiction
where AttorneyFeeRate = 0

update Subjurisdiction
set AttorneyFeeRate = 0.15
where AttorneyFeeRate = 0

select j.JurisdictionCode, j.ContractSortName JurisdictionName, s.SubjurisdictionCode, s.ContractSortName SubjurisdictionName, s.AttorneyFeeRate
from Subjurisdiction s
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where s.AttorneyFeeRate = 0    
order by JurisdictionCode, subjurisdictionCode