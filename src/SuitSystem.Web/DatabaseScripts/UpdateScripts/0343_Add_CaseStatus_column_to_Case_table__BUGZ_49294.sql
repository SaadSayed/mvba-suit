declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Case' and column_name='CaseStatus' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[Case] ADD CaseStatus nvarchar(255) NULL

	exec('
	update [case]
	set CaseStatus = ''presuit''
	from [case] c
	where c.CauseNumber is null and c.FileDate is null and c.InActive = 0
	')

	exec('
	update [case]
	set CaseStatus = ''pending''
	from [case] c
	left join SaleCase sc on c.Id = sc.Case_id
	where c.CauseNumber is not null and c.FileDate is not null and c.JudgmentDate is null and c.InActive = 0 and sc.Id is null
	')

	exec('
	update [case]
	set CaseStatus = ''judgment''
	from [case] c
	left join SaleCase sc on c.Id = sc.Case_id
	where c.CauseNumber is not null and c.FileDate is not null and c.JudgmentDate is not null and c.InActive = 0 and sc.Id is null
	')

	exec('
	update [case]
	set CaseStatus = ''sale''
	from [case] c
	left join SaleCase sc on c.Id = sc.Case_id
	where c.CauseNumber is not null and c.FileDate is not null and c.JudgmentDate is not null and c.InActive = 0 and sc.Id is not null
	')

	exec('
	update [case]
	set CaseStatus = ''dismissed''
	from [case] c
	left join SaleCase sc on c.Id = sc.Case_id
	where c.CauseNumber is not null and c.FileDate is not null and c.JudgmentDate is null and c.InActive = 1 and sc.Id is null
	')

	exec('
	update [case]
	set CaseStatus = ''released''
	from [case] c
	left join SaleCase sc on c.Id = sc.Case_id
	where c.CauseNumber is not null and c.FileDate is not null and c.JudgmentDate is not null and c.InActive = 1 and sc.Id is null
	')

	-- shouldn't be any...
	exec('
	update [case]
	set CaseStatus = ''other''
	from [case] c
	where c.CaseStatus is null
	')

end