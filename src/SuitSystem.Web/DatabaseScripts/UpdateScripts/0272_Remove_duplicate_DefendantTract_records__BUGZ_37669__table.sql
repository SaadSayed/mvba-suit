

with [DefendantTract ordered by rowid] as
( select ROW_NUMBER() over (partition by defendant_id, tract_id order by defendant_id, tract_id) as rowid,
       Defendant_id, 
       Tract_id
from DefendantTract
  )
delete
from [DefendantTract ordered by rowid]
where rowid > 1  