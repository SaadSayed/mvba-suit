IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='EFileTexasDocumentFiling' and column_name='FilingStatusCode'
)
begin

ALTER TABLE dbo.EFileTexasDocumentFiling ADD
	FilingStatusCode nvarchar(50) NULL

exec('update EFileTexasDocumentFiling set FilingStatusCode = ''accepted'' where Accepted=1')
exec('update EFileTexasDocumentFiling set FilingStatusCode = ''rejected'' where Accepted=0 and DateCompleted is not null')

exec fnDropDefaultConstraint 'EFileTexasDocumentFiling', 'Accepted'

ALTER TABLE dbo.EFileTexasDocumentFiling
	DROP COLUMN Accepted

end
