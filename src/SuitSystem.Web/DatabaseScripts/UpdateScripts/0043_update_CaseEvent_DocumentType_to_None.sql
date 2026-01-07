IF EXISTS (
	select * from CaseEvent
	where document is null
)

begin

	update CaseEvent
	set Document = 'none'
	where Document is null
end
