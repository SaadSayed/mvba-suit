
select JurisdictionCode, ContractSortName JurisdictionName, PayName, LetterName
from Jurisdiction
where JurisdictionCode = 'L241'

update Jurisdiction
set PayName = 'Grace Utley, Wharton County Tax Collector'
where JurisdictionCode = 'L241'

select JurisdictionCode, ContractSortName JurisdictionName, PayName, LetterName
from Jurisdiction
where JurisdictionCode = 'L241'
