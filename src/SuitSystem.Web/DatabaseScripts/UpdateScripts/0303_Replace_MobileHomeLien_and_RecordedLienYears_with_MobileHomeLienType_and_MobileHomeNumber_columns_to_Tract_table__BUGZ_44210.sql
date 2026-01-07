declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Tract' and column_name='MobileHomeLienType' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table dbo.Tract add
		MobileHomeLienType varchar(50) Null,
		MobileHomeNumber varchar(50)

	exec fnDropDefaultConstraint 'Tract', 'MobileHomeLien'

	ALTER TABLE dbo.Tract
		DROP COLUMN MobileHomeLien, RecordedLienYears
end

