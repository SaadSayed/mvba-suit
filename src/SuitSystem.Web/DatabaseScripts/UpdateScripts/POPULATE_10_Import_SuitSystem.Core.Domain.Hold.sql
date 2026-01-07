declare @numRows int

select @numRows = count(*)
from [Hold]

if (@numRows < 5)
begin
    delete from [Hold];
    exec('
   INSERT INTO [Hold] ([Id], [Key], [Description], [HoldCode], [Name], [Priority], [ReportingOnly], [IsDataload]) VALUES
   (1, ''WorkInProgress'', ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Work In Progress'', 1, 1, 0),
   (2, ''Return'', ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Return'', 2, 1, 0),
   (3, ''Other'', ''general hold for any other reason'', ''Y'', ''Other'', 4, 0, 1),
   (4, ''PayoutAgreement'', NULL, ''P'', ''Payout Agreement'', 7, 0, 1),
   (5, ''Hardship'', NULL, ''H'', ''Hardship'', 6, 0, 1),
   (6, ''Exempt'', NULL, ''E'', ''Exempt'', 9, 0, 1),
   (7, ''ADLitigation'', ''appraisal district litigation'', ''A'', ''AD Litigation'', 8, 0, 1),
   (8, ''Over65Deferral'', NULL, ''O'', ''Over 65 Deferral'', 16, 0, 1),
   (9, ''HalfPayment'', ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Half Payment'', 10, 1, 0),
   (10, ''QuarterPayment'', ''Not a real hold.  Used to categorize taxes for B-Totals report.'', ''Q'', ''Quarter Payment'', 11, 1, 0),
   (11, ''Cause'', ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Cause'', 12, 1, 0),
   (12, ''Judgment'', ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Judgment'', 13, 1, 0),
   (13, ''Bankruptcy'', ''Not a real hold.  Used to categorize taxes for B-Totals report.'', NULL, ''Bankruptcy'', 15, 1, 0),
   (14, ''TrustProperty'', NULL, NULL, ''Trust Property'', 17, 1, 0),
   (15, ''ContestedCase'', ''Accounts where the property owner has an attorney'', ''C'', ''Contested Case'', 3, 0, 1),
   (16, ''HomesteadPayout'', NULL, ''R'', ''Homestead Payout'', 14, 0, 1),
   (17, ''UncollectibleBPP'', NULL, NULL, ''Uncollectible BPP'', 5, 0, 0);

    ')
end