declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='User' and column_name='CanViewLitigation' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[User]
			ADD CanViewLitigation [bit] NOT NULL DEFAULT 0 WITH VALUES,
			    CanChangeLitigation [bit] NOT NULL DEFAULT 0 WITH VALUES	
	exec('update [User] set CanViewLitigation = 1 where LastName = ''cain'' or LASTname = ''tepper''')
	exec('update [User] set CanChangeLitigation = 1 where LastName = ''cain'' or LASTname = ''tepper''')
end