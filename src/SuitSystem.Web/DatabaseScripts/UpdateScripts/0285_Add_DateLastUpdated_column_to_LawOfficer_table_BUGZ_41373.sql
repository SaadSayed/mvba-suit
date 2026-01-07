declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='LawOfficer' and column_name='DateLastUpdated' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table LawOfficer add
		[DateLastUpdated] [datetime] NULL

	exec('
update LawOfficer set DateLastUpdated = ''2014-10-28T14:11:18'' where Id=10049372
update LawOfficer set DateLastUpdated = ''2014-11-17T15:02:45'' where Id=10049339
	')

end