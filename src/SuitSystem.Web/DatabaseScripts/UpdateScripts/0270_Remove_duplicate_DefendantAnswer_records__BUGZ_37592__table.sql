

with [DefendantAnswer ordered by rowid] as
( select ROW_NUMBER() over (partition by defendant_id, answeR_id order by defendant_id, answer_id) as rowid,
       Defendant_id, 
       Answer_id
from DefendantAnswer
  )
delete
from [DefendantAnswer ordered by rowid]
where rowid > 1  