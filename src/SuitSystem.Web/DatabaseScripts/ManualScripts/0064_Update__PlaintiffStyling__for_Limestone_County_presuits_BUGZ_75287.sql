
-- drop table #LimestonePlaintiffStylingUpdate

-- Limestone presuit cases that have a plaintiff styling of 'The County of Limestone, Texas'

select cty.Name FilingCounty, c.ControlNumber, c.PlaintiffStyling,
	   c.CaseStatus, c.FileDate, 'http://impact/#/suitCase/' + c.ControlNumber CaseUrl
into #LimestonePlaintiffStylingUpdate
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where c.CaseStatus = 'presuit'
  and c.SuitType = 'suit'
  and c.FileDate is null
  and c.PlaintiffStyling = 'The County of Limestone, Texas'

-- 238

select *
from #LimestonePlaintiffStylingUpdate
order by ControlNumber

update c
set PlaintiffStyling = 'The County of Limestone, Texas, et al'
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where c.CaseStatus = 'presuit'
  and c.SuitType = 'suit'
  and c.FileDate is null
  and c.PlaintiffStyling = 'The County of Limestone, Texas'

-- Any presuits updated that don't have the correct Plaintiff Styling?

select cty.Name FilingCounty, c.ControlNumber, c.PlaintiffStyling,
	   c.CaseStatus, c.FileDate, 'http://impact/#/suitCase/' + c.ControlNumber CaseUrl
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  join #LimestonePlaintiffStylingUpdate upd
    on c.ControlNumber = upd.ControlNumber
where c.PlaintiffStyling != 'The County of Limestone, Texas, et al'

-- None. Yay!


-- Presuits updated:

select cty.Name FilingCounty, c.ControlNumber, c.PlaintiffStyling,
	   c.CaseStatus, c.FileDate, 'http://impact/#/suitCase/' + c.ControlNumber CaseUrl
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
  join #LimestonePlaintiffStylingUpdate upd
    on c.ControlNumber = upd.ControlNumber
order by ControlNumber


-- Any presuits not updated?

select cty.Name FilingCounty, c.ControlNumber, c.PlaintiffStyling,
	   c.CaseStatus, c.FileDate, 'http://impact/#/suitCase/' + c.ControlNumber CaseUrl
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where c.CaseStatus = 'presuit'
  and c.SuitType = 'suit'
  and c.FileDate is null
  and c.PlaintiffStyling = 'The County of Limestone, Texas'

-- None. Yay!

select cty.Name FilingCounty, c.ControlNumber, c.PlaintiffStyling,
	   c.CaseStatus, c.FileDate, 'http://impact/#/suitCase/' + c.ControlNumber CaseUrl,
	   c.Hash
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where c.CaseStatus = 'presuit'
  and c.SuitType = 'suit'
  and c.FileDate is null
  and c.PlaintiffStyling = 'The County of Limestone, Texas, et al'

update c
set Hash = 0
from [Case] c
  join County cty
    on c.FilingCounty_id = cty.Id
where c.CaseStatus = 'presuit'
  and c.SuitType = 'suit'
  and c.FileDate is null
  and c.PlaintiffStyling = 'The County of Limestone, Texas, et al'


