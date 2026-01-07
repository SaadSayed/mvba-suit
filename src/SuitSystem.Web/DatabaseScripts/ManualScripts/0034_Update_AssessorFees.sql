

select count(*)
from [Case] c
  join CaseFee cf
    on c.Id = cf.Case_id
where FileDate is null
  and cf.Type = 'titleresearchfee'
  and cf.Amount in (150, 175);

-- 18,122 fees


select cf.Type, cf.Amount, count(*)
from [Case] c
  join CaseFee cf
    on c.Id = cf.Case_id
where FileDate is null
  and cf.Type = 'titleresearchfee'
group by cf.Type, cf.Amount


update cf
set cf.Amount = 225
from [Case] c
  join CaseFee cf
    on c.Id = cf.Case_id
where FileDate is null
  and cf.Type = 'titleresearchfee'
  and cf.Amount in (150, 175);

-- 18,122 fees updated.


select cf.Type, cf.Amount, count(*)
from [Case] c
  join CaseFee cf
    on c.Id = cf.Case_id
where FileDate is null
  and cf.Type = 'titleresearchfee'
group by cf.Type, cf.Amount

