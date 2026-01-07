declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='County' and column_name='RemovePunctuationForCauseNumberSearch' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table County add
		[RemovePunctuationForCauseNumberSearch] [bit] NOT NULL default(1)

	exec('update County set RemovePunctuationForCauseNumberSearch = 0 where Name = ''travis''');
end