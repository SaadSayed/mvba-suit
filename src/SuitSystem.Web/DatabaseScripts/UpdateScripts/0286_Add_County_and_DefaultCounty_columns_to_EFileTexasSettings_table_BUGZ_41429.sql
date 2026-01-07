declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasSettings' and column_name='DefaultCourtId' )
  
-- print @numRows  

if (@numRows = 1)
begin
  
	alter table EFileTexasSettings add
		[CountyConfiguration] [bit] DEFAULT 1,
		[CountyId] [int] NULL
			
	EXEC sp_rename 'EFileTexasSettings.DefaultCourtId', 'StateCourtId', 'COLUMN'

end