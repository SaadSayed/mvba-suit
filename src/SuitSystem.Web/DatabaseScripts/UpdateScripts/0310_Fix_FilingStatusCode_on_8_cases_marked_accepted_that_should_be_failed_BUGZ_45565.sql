update EFileTexasDocumentFiling
set FilingStatusCode = 'cancelled'
where FilingStatusCode is null and EFileTexasCaseFilingEnvelope_id in
(
	select ID 
	from EFileTexasCaseFilingEnvelope 
	where DateCancelled is not null
)

update EFileTexasDocumentFiling
set FilingStatusCode = 'draft'
where FilingStatusCode is null and EFileTexasCaseFilingEnvelope_id in
(
	select ID 
	from EFileTexasCaseFilingEnvelope 
	where DateSent is null and DateQueued is null
)

update EFileTexasDocumentFiling
set FilingStatusCode = 'submitting'
where FilingStatusCode is null and EFileTexasCaseFilingEnvelope_id in
(
	select ID 
	from EFileTexasCaseFilingEnvelope 
	where DateSent is null and DateQueued is not null
)

update EFileTexasDocumentFiling
set FilingStatusCode = 'submitted'
where FilingStatusCode is null and EFileTexasCaseFilingEnvelope_id in
(
	select ID 
	from EFileTexasCaseFilingEnvelope 
	where DateSent is not null and DateCancelled is null and DateCompleted is null
)

update EFileTexasDocumentFiling
set filingstatuscode = 'failed',
Reason = 'Odyssey File & Serve could not open the Microsoft Word file because it is protected by a password.  Please remove the password and resubmit the filing.'
where ID = 74907875

update EFileTexasDocumentFiling
set filingstatuscode = 'failed',
Reason = 'Odyssey File & Serve could not open the Microsoft Word file because it is protected by a password.  Please remove the password and resubmit the filing.'
where ID = 74907878

update EFileTexasDocumentFiling
set filingstatuscode = 'failed',
Reason = 'Odyssey File & Serve could not open the Microsoft Word file because it is protected by a password.  Please remove the password and resubmit the filing.'
where ID = 74907881

update EFileTexasDocumentFiling
set filingstatuscode = 'failed',
Reason = 'Odyssey File & Serve could not open the Microsoft Word file because it is protected by a password.  Please remove the password and resubmit the filing.'
where ID = 74907890

update EFileTexasDocumentFiling
set filingstatuscode = 'failed',
Reason = 'Odyssey File & Serve could not open the Microsoft Word file because it is protected by a password.  Please remove the password and resubmit the filing.'
where ID = 75283308

update EFileTexasDocumentFiling
set filingstatuscode = 'failed',
Reason = 'Odyssey File & Serve could not open the Microsoft Word file because it is protected by a password.  Please remove the password and resubmit the filing.'
where ID = 75440382

update EFileTexasDocumentFiling
set filingstatuscode = 'failed',
Reason = 'Invalid Color Space Used in Document.  Please either rescan as image data or remove any embedded ICC profile references.'
where ID = 75730673

update EFileTexasDocumentFiling
set filingstatuscode = 'failed',
Reason = 'Invalid Color Space Used in Document.  Please either rescan as image data or remove any embedded ICC profile references.'
where ID = 76080021