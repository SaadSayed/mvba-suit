
-- Update the bankruptcy statistic event date column.

update BankruptcyStatistic
set EventDate = DATEADD(dd, DATEDIFF(dd, 0, CreateDate), 0)

update BankruptcyStatistic set EventDate = '2/16/2012'
-- select cast(createdate as nvarchar), * from BankruptcyStatistic
where bankruptcycase_id = 14881869
  and cast(createdate as nvarchar) = 'Apr 13 2012  9:58AM' -- 4/13/2012 9:58:55 AM
