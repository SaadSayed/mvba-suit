
select BankruptcyCollectionFeeRate, count(*)
from Subjurisdiction
group by BankruptcyCollectionFeeRate

update Subjurisdiction
set BankruptcyCollectionFeeRate = 0.00
where BankruptcyCollectionFeeRate != 0.00


select BankruptcyCollectionFeeRate, count(*)
from Subjurisdiction
group by BankruptcyCollectionFeeRate
