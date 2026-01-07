declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='EFileTexasCaseFilingEnvelope' and column_name='Accepted' )
  
if (@numRows = 1)
begin

	ALTER TABLE dbo.EFileTexasDocumentFiling
		add [DateCompleted] [datetime] NULL;

	update EFileTexasDocumentFiling
	set RejectReason = 
	(
		select top(1) RejectReason 
		from EFileTexasCaseFilingEnvelope e 
		where e.id = EFileTexasCaseFilingEnvelope_id
	)

	update EFileTexasDocumentFiling
	set ReviewComments = 
	(
		select top(1) ReviewComments 
		from EFileTexasCaseFilingEnvelope e 
		where e.id = EFileTexasCaseFilingEnvelope_id
	)

	update EFileTexasDocumentFiling
	set Accepted = 
	(
		select top(1) Accepted 
		from EFileTexasCaseFilingEnvelope e 
		where e.id = EFileTexasCaseFilingEnvelope_id
	)

	exec('
	update EFileTexasDocumentFiling
	set DateCompleted = 
	(
		select top(1) DateCompleted 
		from EFileTexasCaseFilingEnvelope e 
		where e.id = EFileTexasCaseFilingEnvelope_id
	)')

    DECLARE @ConstraintName nvarchar(200) -- delete default constraint named by sql server
	select @ConstraintName = d.name
	from sys.tables t
		join
		sys.default_constraints d
			on d.parent_object_id = t.object_id
		join
		sys.columns c
			on c.object_id = t.object_id
			and c.column_id = d.parent_column_id
	where t.name = 'EFileTexasCaseFilingEnvelope'
	and c.name = 'Accepted'
		
	IF @ConstraintName IS NOT NULL EXEC('alter table EFileTexasCaseFilingEnvelope drop  CONSTRAINT ' + @ConstraintName)
   
	ALTER TABLE dbo.EFileTexasCaseFilingEnvelope
		DROP COLUMN RejectReason, ReviewComments, Accepted, DateCompleted
end
