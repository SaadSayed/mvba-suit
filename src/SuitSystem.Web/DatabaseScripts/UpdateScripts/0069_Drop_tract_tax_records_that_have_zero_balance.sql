delete      
  FROM [TractTaxRecord]
  where (BaseTax = 0 and MaintenanceOperationsTax = 0
  and InterestSinkingTax = 0)

delete 
  FROM [JudgmentTaxRecord]
  where (BaseTax = 0 and MaintenanceOperationsTax = 0
  and InterestSinkingTax = 0)
