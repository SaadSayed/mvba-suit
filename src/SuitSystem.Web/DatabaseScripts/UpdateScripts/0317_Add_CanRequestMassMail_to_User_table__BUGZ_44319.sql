declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='CanRequestMassMail' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD CanRequestMassMail [bit] NOT NULL
			DEFAULT 0 WITH VALUES

	exec('
	update [dbo].[User]
		set CanRequestMassMail = 1
		where EnterpriseId in (
				11,
				102,
				106,
				107,
				151,
				391,
				1328
			)
	')
end