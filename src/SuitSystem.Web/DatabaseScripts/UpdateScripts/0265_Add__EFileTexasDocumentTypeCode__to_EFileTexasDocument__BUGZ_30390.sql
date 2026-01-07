declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasDocument' and column_name='FilingComponentCode' )
  
if (@numRows = 0)
begin
  
	alter table [EFileTexasDocument] add
		FilingComponentCode [nvarchar](50) NULL ;

	exec('update [EFileTexasDocument] set FilingComponentCode = ''332'' where EFileTexasDocumentType = ''leaddocument''')
	exec('update [EFileTexasDocument] set FilingComponentCode = ''331'' where EFileTexasDocumentType = ''attachment''')

--	ALTER TABLE [EFileTexasDocument] ALTER COLUMN [FilingComponentCode] [nvarchar](50) NOT NULL ;
end