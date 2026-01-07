update [case]
set CaseStatus = 'dismissed'
where id in
(
	select 
		c.id
	from [case] c
	left join 
	(
		select case_id, max(createdate) dismissed
		from caseevent
		where event = 'casedismissed'
		group by case_id, event
	) cd on c.id = cd.Case_id
	left join 
	(
		select case_id, max(createdate) reactivated
		from caseevent
		where event = 'casereactivated' or event = 'suitremoved'
		group by case_id, event
	) cr on c.id = cr.Case_id
	where ((cr.reactivated is null and cd.dismissed is not null) or (cr.reactivated < ISNULL(cd.dismissed,'1/1/1969'))) 
	and c.CaseStatus = 'pending'
)