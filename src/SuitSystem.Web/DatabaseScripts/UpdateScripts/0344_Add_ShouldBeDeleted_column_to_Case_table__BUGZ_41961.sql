declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Case' and column_name='ShouldBeDeleted' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE dbo.[Case] ADD ShouldBeDeleted [bit] NOT NULL
			DEFAULT 0 WITH VALUES

	exec('
	update [dbo].[Case]
		set ShouldBeDeleted = 1
		where CauseNumber like ''%Do not%''
		  or CauseNumber like ''%delete%''
		  or CauseNumber like ''%Duplicate%''
		  or CauseNumber like ''%Aeridy%''
		  or CauseNumber like ''%Purge%''
		  or CauseNumber like ''%xxxx%''
		  or PlaintiffStyling like ''%Do not%''
		  or PlaintiffStyling like ''%delete%''
		  or PlaintiffStyling like ''%Duplicate%''
		  or PlaintiffStyling like ''%Aeridy%''
		  or PlaintiffStyling like ''%Purge%''
		  or PlaintiffStyling like ''%xxxx%''
		  or DefendantStyling like ''%Do not%''
		  or DefendantStyling like ''%delete%''
		  or DefendantStyling like ''%Duplicate%''
		  or DefendantStyling like ''%Aeridy%''
		  or ( DefendantStyling like ''%Purge%'' 
			and DefendantStyling not like ''%Spurge%'')
		  or DefendantStyling like ''%xxxx%''
	')

end