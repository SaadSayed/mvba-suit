declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Subjurisdiction' and column_name='AttorneyFeeRate' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Subjurisdiction add
		[AttorneyFeeRate] [decimal](19, 5) NOT NULL default(.15)

	exec('
	update Subjurisdiction 
	set AttorneyFeeRate = .20 
	where id in (
		select s.Id
		from Subjurisdiction s
		join Jurisdiction j on s.Jurisdiction_id = j.Id
		where j.JurisdictionCode in (''L001'', ''L221AD'', ''L025AD'', ''L109'')
	)');
end


