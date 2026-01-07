IF exists (
select * 
from Information_SCHEMA.columns
where Table_name='LegalDocument' and column_name='CaseType' 
)
begin
	alter table LegalDocument add
		[IsSuitCaseType] [bit] NOT NULL DEFAULT 0,
		[IsTaxWarrantCaseType] [bit] NOT NULL DEFAULT 0,
		[IsBankruptcyCaseType] [bit] NOT NULL DEFAULT 0

	exec('Update [LegalDocument] set IsSuitCaseType = 0, IsBankruptcyCaseType = 0, IsTaxWarrantCaseType = 0;
		Update [LegalDocument] set IsSuitCaseType = 1 where CaseType = ''suitcasetype'';
		Update [LegalDocument] set IsTaxWarrantCaseType = 1 where CaseType = ''taxwarrantcasetype'';
	');
		
	alter table LegalDocument drop column [CaseType];
	
	exec('Insert into [LegalDocument](Id, Name, FilingType, IsBankruptcyCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(40, ''Admin Claim'', ''none'', ''1'', ''adminexpenseclaim'', ''adminexpenseclaim'', 40);
		Insert into [LegalDocument](Id, Name, FilingType, IsBankruptcyCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(41, ''Correspondence'', ''none'', ''1'', ''none'', ''correspondence'', 41);
		Insert into [LegalDocument](Id, Name, FilingType, IsBankruptcyCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(42, ''Debtor Filings'', ''none'', ''1'', ''none'', ''debtorfilings'', 42);
		Insert into [LegalDocument](Id, Name, FilingType, IsBankruptcyCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(43, ''Motion to Dismiss'', ''none'', ''1'', ''none'', ''motiontodismiss'', 43);
		Insert into [LegalDocument](Id, Name, FilingType, IsBankruptcyCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(44, ''Notice Of Filing'', ''none'', ''1'', ''noticeofbankruptcyfiling'', ''noticeofbankruptcyfiling'', 44);
		Insert into [LegalDocument](Id, Name, FilingType, IsBankruptcyCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(45, ''Objection to Plea'', ''none'', ''1'', ''none'', ''objectiontoplea'', 45);
		Insert into [LegalDocument](Id, Name, FilingType, IsBankruptcyCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(46, ''Objection to Sale'', ''none'', ''1'', ''none'', ''objectiontosale'', 46);
		Insert into [LegalDocument](Id, Name, FilingType, IsBankruptcyCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(47, ''POC'', ''none'', ''1'', ''proofofclaim'', ''proofofclaim'', 47);
		Insert into [LegalDocument](Id, Name, FilingType, IsBankruptcyCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(48, ''Plan'', ''none'', ''1'', ''none'', ''plan'', 48);
		Insert into [LegalDocument](Id, Name, FilingType, IsSuitCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(49, ''Answer/Correspondence'', ''none'', ''1'', ''none'', ''answer'', 49);
		Insert into [LegalDocument](Id, Name, FilingType, IsSuitCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(50, ''Sale'', ''none'', ''1'', ''none'', ''sale'', 50);
		Insert into [LegalDocument](Id, Name, FilingType, IsSuitCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(51, ''Title'', ''none'', ''1'', ''none'', ''title'', 51);
		Insert into [LegalDocument](Id, Name, FilingType, IsSuitCaseType, IsBankruptcyCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(52, ''Entire File'', ''none'', ''1'', ''1'', ''none'', ''entirefile'', 52);
		Insert into [LegalDocument](Id, Name, FilingType, IsSuitCaseType, IsBankruptcyCaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(53, ''Other'', ''none'', ''1'', ''1'', ''none'', ''other'', 53);
	');
end