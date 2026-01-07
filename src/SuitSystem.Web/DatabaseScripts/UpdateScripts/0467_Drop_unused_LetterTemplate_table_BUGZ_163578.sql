declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='LetterTemplate')

if (@numRows > 0)
begin
	DROP TABLE [dbo].[LetterTemplate];
end