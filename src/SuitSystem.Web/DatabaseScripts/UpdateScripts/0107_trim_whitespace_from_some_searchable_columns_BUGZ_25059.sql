update [case]
set CauseNumber = RTRIM(LTRIM(CauseNumber))
where CauseNumber like '% ' or CauseNumber like ' %' or CauseNumber <> RTRIM(LTRIM(REPLACE(CauseNumber, CHAR(9), ' ')))
-- 13

update [Tract]
set AccountNumber = RTRIM(LTRIM(AccountNumber))
where AccountNumber like '% ' or AccountNumber like ' %' or AccountNumber <> RTRIM(LTRIM(REPLACE(AccountNumber, CHAR(9), ' ')))
-- 43

update [TractPropertyAccount]
set AccountNumber = RTRIM(LTRIM(AccountNumber))
where AccountNumber like '% ' or AccountNumber like ' %' or AccountNumber <> RTRIM(LTRIM(REPLACE(AccountNumber, CHAR(9), ' ')))
-- 9

update [BankruptcyTract]
set AccountNumber = RTRIM(LTRIM(AccountNumber))
where AccountNumber like '% ' or AccountNumber like ' %' or AccountNumber <> RTRIM(LTRIM(REPLACE(AccountNumber, CHAR(9), ' ')))
-- 33

update [BankruptcyPropertyAccount]
set AccountNumber = RTRIM(LTRIM(AccountNumber))
where AccountNumber like '% ' or AccountNumber like ' %' or AccountNumber <> RTRIM(LTRIM(REPLACE(AccountNumber, CHAR(9), ' ')))
-- 11
