IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='Hold'
)
begin
	CREATE TABLE [dbo].[Hold](
		[Id] [int] NOT NULL,
		[EnterpriseId] [int] NULL,
		[Description] [nvarchar](255) NULL,
		[HoldCode] [nvarchar](255) NULL,
		[Name] [nvarchar](255) NOT NULL,
		[Priority] [int] NOT NULL,
		[ReportingOnly] [bit] NULL
	PRIMARY KEY CLUSTERED 
	(
		[Id] ASC
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]


	exec('
	insert into hold select 1, 16, ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Work In Progress'', 1, 1
	insert into hold select 2, 14, ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Return'', 2, 1
	insert into hold select 3, 7, ''general hold for any other reason'', ''Y'', ''Other'', 4, 0
	insert into hold select 4, 4, NULL, ''P'', ''Payout Agreement'', 7, 0
	insert into hold select 5, 2, NULL, ''H'', ''Hardship'', 6, 0
	insert into hold select 6, 3, NULL, ''E'', ''Exempt'', 9, 0
	insert into hold select 7, 1, ''appraisal district litigation'', ''A'', ''AD Litigation'', 8, 0
	insert into hold select 8, 6, NULL, ''O'', ''Over 65 Deferral'', 17, 0
	insert into hold select 9, 13, ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Half Payment'', 10, 1
	insert into hold select 10, 12, ''Not a real hold.  Used to categorize taxes for B-Totals report.'', ''Q'', ''Quarter Payment'', 11, 1
	insert into hold select 11, 15, ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Cause'', 12, 1
	insert into hold select 12, 11, ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Judgment'', 13, 1
	insert into hold select 13, 10, ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Bankruptcy'', 16, 1
	insert into hold select 14, 9, NULL, NULL, ''Trust Property'', 18, 1
	insert into hold select 15, 20, ''Accounts where the property owner has an attorney'', ''C'', ''Contested Case'', 3, 0
	insert into hold select 16, 19, NULL, ''R'', ''Homestead Payout'', 15, 0
	')
end
