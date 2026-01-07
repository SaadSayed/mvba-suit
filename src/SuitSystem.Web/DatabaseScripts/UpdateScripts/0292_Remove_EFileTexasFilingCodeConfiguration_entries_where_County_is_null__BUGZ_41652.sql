
delete
from EFileTexasfilingcomponentConfiguration
where EFileTexasFilingCodeConfiguration_id in (
	select id
	from EFileTexasFilingCodeConfiguration
	where county_id is null
)

delete
from EFileTexasFilingCodeConfiguration
where county_id is null
