declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Defendant' and column_name='GivenName' )
  
if (@numRows = 0)
begin
  
	ALTER TABLE dbo.Defendant ADD
		GivenName nvarchar(255) NULL,
		MiddleName nvarchar(255) NULL,
		Surname nvarchar(255) NULL,
		NameSuffix nvarchar(255) NULL;

end
