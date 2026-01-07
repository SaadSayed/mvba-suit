declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Attorney' and column_name='EFileTexasServiceContactGuid' )
  
if (@numRows = 0)
begin
  
	alter table [Answer] add
		AttorneyEFileTexasServiceContactGuid [nvarchar](255) null,
		AttorneyEFileTexasServiceContactEmail [nvarchar](255) null,
		AttorneyEFileTexasServiceContactLastUpdated datetime NULL;
	alter table [Party] add
		ExternalAttorneyEFileTexasServiceContactGuid [nvarchar](255) null,
		ExternalAttorneyEFileTexasServiceContactEmail [nvarchar](255) null,
		ExternalAttorneyEFileTexasServiceContactLastUpdated datetime NULL;
	alter table [Attorney] add
		EFileTexasServiceContactGuid [nvarchar](255) null,
		EFileTexasServiceContactEmail [nvarchar](255) null,
		EFileTexasServiceContactLastUpdated datetime NULL;
end
