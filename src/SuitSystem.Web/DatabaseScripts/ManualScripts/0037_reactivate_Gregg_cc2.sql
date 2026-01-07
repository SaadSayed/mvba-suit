/*
select * from county
where name = 'gregg'
-- 2249

select *
from StateCourt
where CourtType = 'county court at law'
-- 60066
*/

insert into StateCourtCounty select 2249, 60066

update StateCourt set Inactive = 0 where id = 60066