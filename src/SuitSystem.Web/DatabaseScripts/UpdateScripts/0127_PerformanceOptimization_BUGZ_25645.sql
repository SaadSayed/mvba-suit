create index IX_Jurisdiction_ID_BaseTaxType
on Jurisdiction (Id) include (BaseTaxType)

exec dbo.fnDropPrimaryKey 'BankruptcyCaseEvent'
alter table dbo.[BankruptcyCaseEvent] add constraint PK_BankruptcyCaseEvent primary key nonclustered (id)

create clustered index IX_BkrptCaseEvent_CaseId
on dbo.BankruptcyCaseEvent (BankruptcyCase_id);


exec dbo.fnDropPrimaryKey 'BankruptcyTaxRecord'
alter table dbo.[BankruptcyTaxRecord] add constraint PK_BankruptcyTaxRecord primary key nonclustered (id)

create clustered index IX_BkrptTaxRec_PropAcctId
on dbo.BankruptcyTaxRecord (BankruptcyPropertyAccount_id);


exec dbo.fnDropPrimaryKey 'BankruptcyClaimTaxRecord'
alter table dbo.[BankruptcyClaimTaxRecord] add constraint PK_BankruptcyClaimTaxRecord primary key nonclustered (id)

create clustered index IX_BkrptClaimTaxRecord_PropAcctId
on dbo.BankruptcyClaimTaxRecord (BankruptcyPropertyAccount_id);

exec dbo.fnDropPrimaryKey 'BankruptcyPropertyAccount'
alter table dbo.[BankruptcyPropertyAccount] add constraint PK_BankruptcyPropertyAccount primary key nonclustered (id)

create clustered index IX_BkrptPropertyAccount_TractId
on dbo.BankruptcyPropertyAccount (BankruptcyTract_id);

create index IX_BkrptPropertyAccount_JurId
on BankruptcyPropertyAccount (Id, Jurisdiction_id) include (AccountNumber)


exec dbo.fnDropPrimaryKey 'BankruptcyTract'
alter table dbo.[BankruptcyTract] add constraint PK_BankruptcyTract primary key nonclustered (id)

create clustered index IX_BkrptTract_BkrptCaseId
on dbo.BankruptcyTract (BankruptcyCase_id);

UPDATE STATISTICS Jurisdiction
UPDATE STATISTICS BankruptcyCaseEvent
UPDATE STATISTICS BankruptcyTract
UPDATE STATISTICS BankruptcyPropertyAccount
UPDATE STATISTICS BankruptcyTaxRecord
UPDATE STATISTICS BankruptcyClaimTaxRecord

