IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='LegalDocument'
)
begin
	CREATE TABLE [dbo].[LegalDocument](
		[Id] [int] NOT NULL,
		[Name] [nvarchar](1000) NOT NULL,
		[FilingType] [nvarchar](255) NOT NULL,
		[CaseType] [nvarchar](255) NOT NULL,
		[DocumentType] [nvarchar](500) NOT NULL,
		[BaseFileName] [nvarchar](30) NOT NULL,
		[DisplayOrderNumber] [int] NOT NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY];

	exec('Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(1, ''Citation'', ''subsequent'', ''suitcasetype'', ''citation'', ''citation'', 1);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(2, ''Citation By Posting'', ''subsequent'', ''suitcasetype'', ''citationbyposting'', ''citebypost'', 2);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(3, ''Citation By Publication'', ''subsequent'', ''suitcasetype'', ''citationbypublication'', ''citbypub'', 3);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(4, ''Civil Case Information Sheet'', ''both'', ''suitcasetype'', ''civilcaseinfosheet'', ''civilinfo'', 4);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(5, ''Petition'', ''initial'', ''suitcasetype'', ''petition'', ''petition'', 5);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(6, ''Intervention'', ''subsequent'', ''suitcasetype'', ''intervention'', ''interventn'', 6);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(7, ''Rule 106 Motion and Order'', ''subsequent'', ''suitcasetype'', ''rule106motionorder'', ''rule106'', 7);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(8, ''Notice of Trial - Court Costs (No Amounts)'', ''subsequent'', ''suitcasetype'', ''noticeoftrial-courtcosts-noamounts'', ''nottrlnoam'', 8);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(9, ''Notice of Trial - Court Costs (With Amounts)'', ''subsequent'', ''suitcasetype'', ''noticeoftrial-courtcosts-withamounts'', ''nottrlwtam'', 9);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(10, ''Notice of Trial (No Tax Amounts)'', ''subsequent'', ''suitcasetype'', ''noticeoftrial-notaxamounts'', ''nottrlnotx'', 10);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(11, ''Notice of Trial (With Tax Amounts)'', ''subsequent'', ''suitcasetype'', ''noticeoftrial-withtaxamounts'', ''nottrlwttx'', 11);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(12, ''Dismissal - Motion & Order - Court Costs Paid'', ''subsequent'', ''suitcasetype'', ''dismissal'', ''dismissal'', 12);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(13, ''Dismissal and Dissolution of Tax Warrant - Personal Property'', ''subsequent'', ''taxwarrantcasetype'', ''dismissalanddissolution'', ''dismsdisln'', 13);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(14, ''Dismissal for Want of Prosecution - Order Only'', ''subsequent'', ''suitcasetype'', ''dismissalforwantofprosecution'', ''dismspros'', 14);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(15, ''Dismissal - Motion & Order - Court Costs Due'', ''subsequent'', ''suitcasetype'', ''dismissalwithcosts'', ''dismswtcst'', 15);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(16, ''Nonsuit - Notice Only'', ''subsequent'', ''suitcasetype'', ''nonsuit'', ''nonsuit'', 16);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(17, ''Partial Dismissal - Motion & Order'', ''subsequent'', ''suitcasetype'', ''partialdismissal'', ''partdism'', 17);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(18, ''Partial Nonsuit - Notice Only'', ''subsequent'', ''suitcasetype'', ''partialnonsuit'', ''partnonst'', 18);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(19, ''Abstract of Judgment'', ''subsequent'', ''suitcasetype'', ''abstractofjudgment'', ''abstjudg'', 19);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(20, ''Ad Litem Answer'', ''subsequent'', ''suitcasetype'', ''adlitemanswer'', ''adlitemans'', 20);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(21, ''Certified Tax Affidavit'', ''subsequent'', ''suitcasetype'', ''certifiedtaxaffidavit'', ''certtaxaff'', 21);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(22, ''Court Costs Judgment'', ''subsequent'', ''suitcasetype'', ''courtcostsjudgment'', ''crtcstjudg'', 22);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(23, ''Judgment'', ''subsequent'', ''suitcasetype'', ''suitjudgment'', ''suitjudg'', 23);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(24, ''Order Appointing Attorney Ad Litem'', ''subsequent'', ''suitcasetype'', ''orderappointingattorneyadlitem'', ''ordappnt'', 24);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(25, ''Order Approving Fee For Attorney Ad Litem'', ''subsequent'', ''suitcasetype'', ''orderapprovingadlitemfees'', ''ordapprv'', 25);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(26, ''Statement of Evidence'', ''subsequent'', ''suitcasetype'', ''statementofevidence'', ''stmtevid'', 26);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(27, ''Take Nothing Judgment'', ''subsequent'', ''suitcasetype'', ''takenothingjudgment'', ''taknotjudg'', 27);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(28, ''Disclaimer'', ''subsequent'', ''suitcasetype'', ''disclaimer'', ''disclaimer'', 28);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(29, ''Response to Request For Disclosure'', ''subsequent'', ''suitcasetype'', ''disclosure'', ''disclosure'', 29);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(30, ''Application For Tax Search and Seizure Warrant (Mineral)'', ''initial'', ''taxwarrantcasetype'', ''mineralapp'', ''mnrlapp'', 30);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(31, ''Affidavit For Tax Search and Seizure Warrant Application (Mineral)'', ''initial'', ''taxwarrantcasetype'', ''mineralappaffidavit'', ''mnrlappaff'', 31);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(32, ''Notice Of Order For Issuance of Tax Search and Seizure Warrant (Mineral)'', ''subsequent'', ''taxwarrantcasetype'', ''mineralnoticeorder'', ''mnrlnotord'', 32);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(33, ''Order For Issuance of Tax Search and Seizure Warrant (Mineral)'', ''subsequent'', ''taxwarrantcasetype'', ''mineralorder'', ''mnrlorder'', 33);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(34, ''Application For Tax Search and Seizure Warrant (Personal Property)'', ''subsequent'', ''taxwarrantcasetype'', ''perspropapp'', ''persprpapp'', 34);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(35, ''Affidavit For Tax Search and Seizure Warrant Application (Personal Property)'', ''subsequent'', ''taxwarrantcasetype'', ''perspropappaffidavit'', ''persprpaff'', 35);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(36, ''Order For Issuance of Tax Search and Seizure Warrant (Personal Property)'', ''subsequent'', ''taxwarrantcasetype'', ''persproporder'', ''persprpord'', 36);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(37, ''Tax Search and Seizure Warrant (Personal Property)'', ''subsequent'', ''taxwarrantcasetype'', ''perspropwarrant'', ''persprpwrt'', 37);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(38, ''Notice of Levy (Personal Property)'', ''subsequent'', ''taxwarrantcasetype'', ''persproptaxwarrantnoticeoflevy'', ''persprptax'', 38);
Insert into [LegalDocument](Id, Name, FilingType, CaseType, DocumentType, BaseFileName, DisplayOrderNumber) Values(39, ''Notice of Sheriffs Sale (Personal Property)'', ''subsequent'', ''taxwarrantcasetype'', ''persproptaxwarrantnoticeofsheriffssale'', ''persprpsal'', 39);
');
end
