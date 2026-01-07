

declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Case' and column_name='SigningAttorney_id' )
  
-- print @numRows  

if (@numRows > 0)
begin  
	ALTER TABLE dbo.[Case] DROP CONSTRAINT FK_CaseSigningAttorneyId;	
	ALTER TABLE dbo.[Case] DROP COLUMN SigningAttorney_id;
	ALTER TABLE dbo.[Case] DROP CONSTRAINT FK_CaseSecondaryAttorneyId;
	ALTER TABLE dbo.[Case] DROP COLUMN SecondaryAttorney_id;
end
