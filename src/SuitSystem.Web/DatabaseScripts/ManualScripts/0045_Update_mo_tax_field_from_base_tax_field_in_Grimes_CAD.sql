
-- This is a temporary fix for tax calculation in Grimes until we can 
-- implement the full fix for tax calculation to fall back to Base Tax if 
-- the M&O and IS tax fields are blank, but the Base Tax field is not.
--
-- See http://fogbugz/default.asp?53924
--  
-- Update the tract tax records in Grimes CAD
-- Set the M&O Tax field to the same value as the BaseTax field if the sum
-- of the M&O and IS tax fields do not equal the Base Tax and the M&O and IS
-- tax fields are both blank.
-- 

select j.JurisdictionCode, j.ContractSortName JurisdictionName,
       j.BaseTaxType, ttr.*
from TractTaxRecord ttr
  join Subjurisdiction s
    on ttr.Subjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where ttr.BaseTax != ttr.MaintenanceOperationsTax + ttr.InterestSinkingTax
  and j.ContractSortName = 'Grimes CAD'
  and ttr.MaintenanceOperationsTax = 0
  and ttr.InterestSinkingTax = 0


update ttr
set ttr.MaintenanceOperationsTax = ttr.BaseTax
from TractTaxRecord ttr
  join Subjurisdiction s
    on ttr.Subjurisdiction_id = s.Id
  join Jurisdiction j
    on s.Jurisdiction_id = j.Id
where ttr.BaseTax != ttr.MaintenanceOperationsTax + ttr.InterestSinkingTax
  and j.ContractSortName = 'Grimes CAD'
  and ttr.MaintenanceOperationsTax = 0
  and ttr.InterestSinkingTax = 0