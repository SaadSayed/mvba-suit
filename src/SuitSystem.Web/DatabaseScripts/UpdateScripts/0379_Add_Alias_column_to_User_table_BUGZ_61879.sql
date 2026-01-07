declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='Alias' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[User] ADD
		Alias nvarchar(255) NULL
	-- we do it in this order instead of simply inserting jdale b/c line 1 was already run in prod

	declare @numWashington int
	select @numWashington = count(*) from [user] where LoginName = 'jwashington'
	if (@numWashington = 0)
	begin
		exec('insert into [user]
		select 98566471, ''Jaimee'', ''jmw'',	''Washington'',''jwashington'',	NULL,	''Jaimee'',	NULL,	''P.O. Box 1269'',	''Round Rock'',	''tx'',	''78680'',	''1269'',	0,	0,	1, 0,	''jwashington@mvbalaw.com'',	''Jf5qJEGPjJ34jD67D3lk3Q=='',	0,	''jwashington@mvbalaw.com'',	0,	''jwashington'',	0,	0,	0,	''jdale''
		')
	end

	declare @numDale int
	select @numDale = count(*) from [user] where LoginName = 'jdale'
	if (@numDale = 0)
	begin
		exec('insert into [user]
		select 98566470, ''Jaimee'', ''jmd'',	''Dale'',''jdale'',	NULL,	''Jaimee'',	NULL,	''P.O. Box 1269'',	''Round Rock'',	''tx'',	''78680'',	''1269'',	0,	0,	1, 0,	''jdale@mvbalaw.com'',	''Jf5qJEGPjJ34jD67D3lk3Q=='',	0,	''jwashington@mvbalaw.com'',	0,	''jdale'',	0,	0,	0,	null
		')
	end
end