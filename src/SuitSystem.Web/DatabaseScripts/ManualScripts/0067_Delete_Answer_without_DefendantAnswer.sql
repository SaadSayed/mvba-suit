

select *
from Answer a
left join DefendantAnswer da
  on a.id = da.Answer_id
where da.Defendant_id is null


delete a
from Answer a
left join DefendantAnswer da
  on a.id = da.Answer_id
where da.Defendant_id is null


select *
from Answer a
left join DefendantAnswer da
  on a.id = da.Answer_id
where da.Defendant_id is null
