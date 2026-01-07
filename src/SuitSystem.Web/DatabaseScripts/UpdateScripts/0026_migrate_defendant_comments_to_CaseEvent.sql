IF EXISTS (
	select * from information_schema.columns
	where table_name = 'Defendant' and
	COLUMN_NAME = 'Comments'
)
begin
	exec('insert into CaseEvent
		select 
		    CAST((123456789*RAND(CAST(NEWID() AS BINARY(6))))+1 AS INT),
			''defendantcomment'', 
			null, 
			c.dateCreated, 
			c.dateCreated, 
			d.comments + char(13) + char(10) + ''(this comment was automatically migrated to case history from the defendant)'', 
			d.id, 
			c.id, 
			(select id from [user] where loginname = ''mvbadevl'') 
		from defendant d
		join [case] c on c.id = d.case_id
		where NULLIF(ltrim(rtrim(REPLACE(REPLACE(REPLACE(d.comments, CHAR(10), ''''), CHAR(13), ''''), CHAR(9), ''''))), '''') is not null')
end

IF EXISTS (
	select * from information_schema.columns
	where table_name = 'Defendant' and
	COLUMN_NAME = 'Comments'
)
begin
	exec('alter table Defendant drop column Comments')
end
