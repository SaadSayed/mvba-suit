IF not exists (
select * 
from Information_SCHEMA.columns
where Table_name='LetterTemplate'
)
begin
	CREATE TABLE dbo.LetterTemplate
		(
		Id int NOT NULL,
		Name nvarchar(255) NOT NULL,
		Description nvarchar(255) NOT NULL,
		EnterpriseId int NOT NULL,
		DisplayOrderNumber int NOT NULL,
		Active bit NOT NULL
		)  ON [PRIMARY]

			exec('
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (472, ''Statement'', ''Statement'', 8, 1, 8);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (473, ''Tax Lien'', ''Tax Lien'', 3, 1, 3);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (474, ''Foreclosure'', ''Foreclosure'', 4, 1, 4);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (475, ''Final'', ''Final'', 5, 1, 5);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (476, ''Mild Detail'', ''Mild Detail'', 7, 1, 7);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (477, ''Default Payout'', ''Default Payout'', 6, 1, 6);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (478, ''Correction Letter'', ''Correction Letter'', 11, 1, 11);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (479, ''33.07 Attorney I'', ''33.07 Attorney I'', 0, 0, 25);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (480, ''33.07 Attorney II'', ''33.07 Attorney II'', 0, 0, 26);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (481, ''33.07 Client I'', ''33.07 Client I'', 1, 1, 1);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (482, ''33.07 Client II'', ''33.07 Client II'', 2, 1, 2);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (552, ''33.11'', ''33.11'', 12, 1, 12);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (553, ''Audit'', ''Audit'', 13, 1, 13);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (572, ''Update Only'', ''Update Only'', 14, 1, 14);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (652, ''Statement II'', ''Statement II'', 18, 1, 18);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (632, ''Sale Notice'', ''Notice of Tax Sale'', 16, 1, 16);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (672, ''Suit'', ''Notice of Intent to File Suit'', 19, 1, 19);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (492, ''Half_Pay_I'', ''Half_Pay_I'', 9, 1, 9);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (493, ''Half_Pay_II'', ''Half_Pay_II'', 10, 1, 10);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (612, ''Half_Pay_II_Special'', ''Half Pay II Letter with no Tax Amounts'', 15, 1, 15);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (712, ''Foreclosure - Special'', ''Foreclosure Notice - No dollar amounts'', 20, 1, 20);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (773, ''3311 Special'', ''3311 Special'', 24, 1, 24);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (692, ''Sale Notice II'', ''Alternate Sale Notice for HMA'', 17, 1, 17);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (732, ''Half Pay I Rollback'', ''Half Pay I Rollback'', 21, 1, 21);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (752, ''Deferral'', ''Deferral'', 22, 1, 22);
Insert into LetterTemplate
   (enterpriseid, name, DESCRIPTION, displayordernumber, active, id)
 Values
   (753, ''HALF_PAY_I_SPECIAL'', ''Half Pay I Special'', 23, 1, 23);
	')
end