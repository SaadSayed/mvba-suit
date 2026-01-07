IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='JudgmentTaxRecord' and column_name='DueDate'
)
begin

	ALTER TABLE dbo.JudgmentTaxRecord ADD
		DueDate datetime NULL
	
	exec('
	update jtr
	set jtr.duedate = c.judgmentdate 
	from judgmenttaxrecord jtr
	join tractpropertyaccount tpa on tpa.id = jtr.tractpropertyaccount_id
	join tract t on tpa.tract_id = t.id
	join [case] c on t.case_id = c.id
	where jtr.tractpropertyaccount_id is not null
	')

end
