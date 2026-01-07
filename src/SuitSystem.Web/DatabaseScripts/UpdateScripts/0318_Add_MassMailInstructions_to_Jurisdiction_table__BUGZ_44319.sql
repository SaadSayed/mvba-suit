declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Jurisdiction' and column_name='MassMailInstructions' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	ALTER TABLE [dbo].[Jurisdiction]
			ADD MassMailInstructions nvarchar(1000) NULL

	exec('update Jurisdiction set MassMailInstructions = ''**All materials mailed to us for manual update (usually a spiral-bound book), needs to go to Cathy or Gil once updates are made -- he maintains these hardcopy originals in his records** per Gil 9/22/09 DAG
**ALWAYS run a DDL to compare to the spiral book -- this is the ONLY way to mark older accounts as paid 8/10/10 DAG
***Copy Denton office on all letter correspondence -- send copies of sample letters as well - per Gil Bragg--8/11/10 DAG***'' where enterpriseid = 133
update Jurisdiction set MassMailInstructions = ''Standard $ Min Denton Lthd. Mail on Suits & Hold=P'' where enterpriseid = 138
update Jurisdiction set MassMailInstructions = ''$ min changed to $0 per Sandle Cagle''''s request (by email from Julie Keller 7/2/09) DAG'' where enterpriseid = 142
update Jurisdiction set MassMailInstructions = ''Verify Holds Standard $ Min San Angelo Lthd. Mail on Suits'' where enterpriseid = 155
update Jurisdiction set MassMailInstructions = ''Verify Holds No $ Min Mail on Suits & Hold=P'' where enterpriseid = 167
update Jurisdiction set MassMailInstructions = ''Verify Holds Standard $ Min Mail on Suits'' where enterpriseid = 78
update Jurisdiction set MassMailInstructions = ''ALWAYS provide at least 1 week to review sample letters.  Per Maria email to DAG 5/12/16
**when 1st tape including ''''08 taxes is uploaded, mark additional deferrals as faxed in November 08 - see Devri''''s folder for listing**ALWAYS ask for deferral list before mailout - they are not included on tapes-per Cindy 11/08'' where enterpriseid = 284
update Jurisdiction set MassMailInstructions = ''TESTING'' where enterpriseid = 185
update Jurisdiction set MassMailInstructions = ''**use 33.07 II template** - DAG 05/2010
"It just hit me that when we do 33.11 notices for Pine Tree next March we need to be sure and process both personal and mobile home accounts.  We don''''t have that many files where we separate out the mobile homes and I’m probably going to forget that by then, so wherever you keep your special instructions we need to make a note of that." - per Cindy email 9/10/10 -- email saved in ''''mass mailing'''' folder in Outlook
**Send Final Notices at the same time as 33.11 notices in February - DAG 02/11/2013
**AUG/SEPT -- Liz Vaughn wants a "SUIT LETTER" mailing for accounts with 2015''''s ONLY due (no prior years). - per email from Liz to Cindy/Devri Aug 1 2016'' where enterpriseid = 197
update Jurisdiction set MassMailInstructions = ''AUG/SEPT -- Liz Vaughn wants a "SUIT LETTER" mailing for accounts with 2015''''s ONLY due (no prior years). - per email from Liz to Cindy/Devri Aug 1 2016'' where enterpriseid = 198
update Jurisdiction set MassMailInstructions = ''Verify Holds Standard $ Min Mail on Suits & Hold=P'' where enterpriseid = 200
update Jurisdiction set MassMailInstructions = ''All mass notices should use McLennan County Tax Office Address as follows:McLennan County Tax OfficeP. O. Box 406, Waco, TX 76703215 N. 5th St., Waco, TX 76701(254) 757-5133'' where enterpriseid = 375
update Jurisdiction set MassMailInstructions = ''All mass notices should use McLennan County Tax Office Address as follows:McLennan County Tax OfficeP. O. Box 406, Waco, TX 76703215 N. 5th St., Waco, TX 76701(254) 757-5133'' where enterpriseid = 377
update Jurisdiction set MassMailInstructions = ''*Min amount changed from $0 to $5 per Linda Little via Liz Vaughn email 7/26/11)*
**AUG/SEPT -- Liz Vaughn wants a "SUIT LETTER" mailing for accounts with 2015''''s ONLY due (no prior years). - per email from Liz to Cindy/Devri Aug 1 2016'' where enterpriseid = 79
update Jurisdiction set MassMailInstructions = ''***Get approval from Sandy AS WELL as Brittany in Denton office -- 12/11/09 DAG
"If all goes as planned,  the April file will also show Celina ISD.  They are a new client effective March 1, 2010.  I will want to do a FINAL notice for WISD and ST. PAUL.
I will also want to do an INITIAL notice just like I did when we picked up the City of San Marcos.  I will give Devri the form letter."-Gil Bragg 3/25 email'' where enterpriseid = 88
update Jurisdiction set MassMailInstructions = ''Verify Holds (seem to be flagged w/ y) Standard $ Min Denton Lthd. Mail on Suits'' where enterpriseid = 89
update Jurisdiction set MassMailInstructions = ''Standard $ Min Denton Lthd. Mail on Suits'' where enterpriseid = 124
update Jurisdiction set MassMailInstructions = ''Standard $ Min Verify Holds Denton Lthd. Mail on Suits & Hold=P'' where enterpriseid = 131
update Jurisdiction set MassMailInstructions = ''May Notices should be run to include prior years ("target year, with or without prior years") - per Ronnie Burran call to DAG 5/10/2016'' where enterpriseid = 482
update Jurisdiction set MassMailInstructions = ''No Payout Language Ever!! No Telephone # Standard $ Min Mail on Suits & Hold=P FAX Sample to MaryAnn before mailout'' where enterpriseid = 513
update Jurisdiction set MassMailInstructions = ''**FAX all sample letters -- Debbie''''s email won''''t accept PDF attachments**'' where enterpriseid = 11
update Jurisdiction set MassMailInstructions = ''Codes: NC--No Clear Title PNS--Partial Nonsuit QP--Quarterly Pays Get O65 List No $ Min Mail on Suits & Hold=P'' where enterpriseid = 12
update Jurisdiction set MassMailInstructions = ''Verify Holds Standard $ Min Mail on Suits'' where enterpriseid = 20
update Jurisdiction set MassMailInstructions = ''Verify Holds Standard $ Min Mail on Suits'' where enterpriseid = 21
update Jurisdiction set MassMailInstructions = ''min changed to $0 per Charlene Black via Robert Meyers email 02/09/12 - DAG'' where enterpriseid = 334
update Jurisdiction set MassMailInstructions = ''min changed to $0 per Charlene Black via Robert Meyers email 02/09/12 - DAG'' where enterpriseid = 336
update Jurisdiction set MassMailInstructions = ''Mass notices should use McLennan County Tax Office address:McLennan County Tax OfficeP. O. Box 406, Waco, TX 76703215 N. 5th St., Waco, TX 76701(254) 757-5133'' where enterpriseid = 370
update Jurisdiction set MassMailInstructions = ''No $ Min'' where enterpriseid = 301
update Jurisdiction set MassMailInstructions = ''Verify Holds Standard $ Min Mail on Suits & Hold=P FAX Sample ltr. to Georgetown'' where enterpriseid = 553
update Jurisdiction set MassMailInstructions = ''This is a test'' where enterpriseid = 660
update Jurisdiction set MassMailInstructions = ''Standard $ Min Longview Lthd. Mail on Suits & Hold=P Code IP=Installment Payment'' where enterpriseid = 199
update Jurisdiction set MassMailInstructions = ''Verify Holds Standard $ Min Mail on Suits'' where enterpriseid = 22
update Jurisdiction set MassMailInstructions = ''Standard $ Min Waco Lthd.'' where enterpriseid = 32
update Jurisdiction set MassMailInstructions = ''SEPTEMBER 2013 MAILING (2nd Notice) -- Per SJV, include 1/2 pays.  Also, print a complete DDL for SJV & leave on his desk. -- DAG 08/15/2013
***July mailing:  Per SJV via Susan Mott 6/24/11 -- send 2 different letters in July -- standard July mailing for 2012 WITH priors -- if 2012 ONLY, use the "Mild" template for a milder touch. REPEAT this for July 2013 mailing***
Use (979) 775-1888 or (979) 775-1979 for phone numbers on our letterhead.
**ALWAYS use 2 mos. calculations**
**May notices - use 33.07 II**NOT FOR 2011 MAILING -- mvba did NOT send 33.11 notices for Brazos for the 2010 tax year.  Per Susan Mott email 1/26/11
***HALF PAY MAILINGS*** Use the Half Pay I & II - "Special" templates.  This removes all reference to specific dollar amounts -- we''''ve consistently had calculation issues.  Instructed by SJV -- DAG 08/11/10'' where enterpriseid = 46
update Jurisdiction set MassMailInstructions = ''Don''''t mail Final Notices until LATE Feb or early March (issues w/ final posting of payments) - per Dan via Lori - Devri 2/12/16
**May CHANGE -- NO LONGER INCLUDE ALPINE ISD per HMA email to Devri 5/5/2016
**May 2015 Notices -- INCLUDE Alpine ISD per HMA instruction to Devri 5/12/2015
**For MAY (3307) notices, INCLUDE Alpine ISD taxes & delete spec. paragraph 1.  All other mailings, see below. - per HMA email to DAG 04/14/2014
-"Dan has instructions from the Brewster County judge that we will no longer include Alpine ISD in our notices, even when they are processed on Brewster County letterhead.  He suggested that we include some special language that the letter does not include any taxes due Alpine ISD" -- per Cindy email 4/26/10 - DAG'' where enterpriseid = 50
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits & Hold=P FAX Sample Letter to Julia Scott'' where enterpriseid = 252
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits & Hold=P FAX Sample Letter to Julia Scott'' where enterpriseid = 254
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits & Hold=P FAX Sample Letter to Julia Scott'' where enterpriseid = 255
update Jurisdiction set MassMailInstructions = ''Standard $ Min Mail on Suits Do YRTotals w/ DTR'' where enterpriseid = 203
update Jurisdiction set MassMailInstructions = ''**3307 May Notice -- include current + prior years** per Darlene via Lori 5/24/2016'' where enterpriseid = 205
update Jurisdiction set MassMailInstructions = ''For FEBRUARY 2012 Mailing:  Per Gilley via phone 2/09/12, he wants TWO mailings:  Statements from the Tax office if ONLY 2011 (no priors) due (aka: For the target year indicated (Cannot have tax records prior to target year)).  If ''''11+prior or just prior years due, send final notice.  dag 2/09/12
**MAY NOTICES - before running, run export report to remove judgment dates for those accounts where ONLY current year is due, but judgment was taken in prior years.  It is adding atty fees to current year, when actual judgment years have been paid. -- Devri 05/13/2013
**JULY -- always run a DDL for Gilley when July notices are sent -- DAG 7/8/2016**
**Send "letter report" to Liz after EVERY mailing -- she needs a detailed list of each letter generated.  Per convo w/ Gilley 8/26/11 - DAG'' where enterpriseid = 204
update Jurisdiction set MassMailInstructions = ''**ALWAYS Put 2 months of calculation on letters
always use $1.00 minimum per Veronica King email to Devri 5/5/2015
**AUG/SEPT -- Liz Vaughn wants a "SUIT LETTER" mailing for accounts with 2015''''s ONLY due (no prior years). - per email from Liz to Cindy/Devri Aug 1 2016'' where enterpriseid = 218
update Jurisdiction set MassMailInstructions = ''YRTotals w/ DTR No $ Min Abilene Lthd. Mail on Suits'' where enterpriseid = 231
update Jurisdiction set MassMailInstructions = ''*Tax Office Letterhead use Standard Address: 712 S. Stagecoach Trail, San Marcos, Texas 78666 (099-1) - Use Tax Office Phone # for Tax Office Letters
**Letters with MVBA Letterhead: P.O. Box 2469 San Marcos 78667-2469 (069-0) - Use (512) 353-3755 for Phone #
****MAY NOTICES INCLUDE ALL SUBJURISDCTIONS -- EVEN THOUSE WE DONT REPRESENT!!!! PER MR. BRAGG**** -DAG
**MAY NOTICES should exclude special paragraph #1 -- language below -- Per email from Kelli to Devri 5/6/2015**
***TAX LIEN NOTICES -- if mailed after 7/31, then ALWAYS include quarter-pay accounts -- per email from Keli Whigham 8/13/2013 - DAG'' where enterpriseid = 236
update Jurisdiction set MassMailInstructions = ''**Send marked/edited DDL to Anna Fontana in Athens after each mailing for her records** -- per Anna email to DAG 8/24/2011'' where enterpriseid = 240
update Jurisdiction set MassMailInstructions = ''All mass notices should use McLennan County Tax Office Address as follows:McLennan County Tax OfficeP. O. Box 406, Waco, TX 76703215 N. 5th St., Waco, TX 76701(254) 757-5133'' where enterpriseid = 381
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits & Hold=P FAX Sample Letter to Julia Scott'' where enterpriseid = 256
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits & Hold=P FAX Sample Letter to Julia Scott'' where enterpriseid = 257
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits & Hold=P FAX Sample Letter to Julia Scott'' where enterpriseid = 258
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits & Hold=P FAX Sample Letter to Julia Scott'' where enterpriseid = 259
update Jurisdiction set MassMailInstructions = ''Standard $ Min Abilene Lthd. Mail on Suits'' where enterpriseid = 690
update Jurisdiction set MassMailInstructions = ''**Use 3307 II Template**
Statements, 33.11 and 33.07 lts (on T.O. ltrhead) will have green return envelopes inserted. T.O. will supply env. - change max ltrs per env from 4 to 3 before these mailouts.++make sure Aeridy has total envelope count for stock purposes.
**Always run Statements (with or without prior years) at same time as 33.11**
***Check with Cindy regarding Quarter Pays -- they need to be removed from system before next mailing per Suzanne - email sent to Cindy 9/10/09***DAG
**After running May notices (3307), compile data for Williamson''''s annual audit -- see June 25, 2014 emails to Devri in "mass mailing" folder -- DAG 6/25/2014**
**JULY mailing needs to have a $25 minimum -- per email from Suzanne to Devri 7/22/2016**
***OCTOBER/NOVEMBER MAILINGS -- always INCLUDE quarter pay accounts -- per Suzanne email 11/10/11 DAG***'' where enterpriseid = 541
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits & Hold=P FAX Sample Letter to Julia Scott'' where enterpriseid = 260
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits & Hold=P FAX Sample Letter to Julia Scott'' where enterpriseid = 263
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits & Hold=P FAX Sample Letter to Julia Scott'' where enterpriseid = 264
update Jurisdiction set MassMailInstructions = ''Never mail letters from our office Send to TAC List ISD & CED sep. Check if $ Min wanted in May. Sort letters alpha no payout language'' where enterpriseid = 34
update Jurisdiction set MassMailInstructions = ''Copy Eva McAfee on EVERYTHING - DAG 7/25/2012'' where enterpriseid = 407
update Jurisdiction set MassMailInstructions = ''Verify Holds Standard $ Min San Angelo Lthd. Mail on all except BR & Hold=P'' where enterpriseid = 423
update Jurisdiction set MassMailInstructions = ''Verify Holds $1.00 Min Insert Spanish Paragraph Mail on Suits & Hold=P'' where enterpriseid = 425
update Jurisdiction set MassMailInstructions = ''Get list of quarter pays from TAC in July'' where enterpriseid = 169
update Jurisdiction set MassMailInstructions = ''Standard $ Min Waco Lthd. Verify Holds'' where enterpriseid = 173
update Jurisdiction set MassMailInstructions = ''No mailouts'' where enterpriseid = 329
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits'' where enterpriseid = 293
update Jurisdiction set MassMailInstructions = ''CC Michelle Snider in Longview on all samples
**AUG/SEPT -- Liz Vaughn wants a "SUIT LETTER" mailing for accounts with 2015''''s ONLY due (no prior years). - per email from Liz to Cindy/Devri Aug 1 2016
**get extra proofs from BI to include both Evadale and Jasper letters -- client needs to verify figures for both jurisdicitons.** - DAG 08/11/2014'' where enterpriseid = 277
update Jurisdiction set MassMailInstructions = ''**Use 33.07 II Template**
We will start mailing 33.11''''s in 2013 for the 2012 taxes.  Per John O''''Connell email to DAG 06.25.12
-- Min changed from $5 to $0 per Jullie Keller email 6/04/2013 -- DAG 6/4/13'' where enterpriseid = 364
update Jurisdiction set MassMailInstructions = ''Verify Holds San Angelo Lthd. Standard $ Min Mail on Suits & Hold=P'' where enterpriseid = 427
update Jurisdiction set MassMailInstructions = ''**County will take over collections for the City of Jewett beginning April 1, 2014 - per Virginia Sitton phone call 2/12/14 11AM - Devri'' where enterpriseid = 322
update Jurisdiction set MassMailInstructions = ''No $ Min Waco Lthd.'' where enterpriseid = 324
update Jurisdiction set MassMailInstructions = ''No $ Min Waco Lthd.'' where enterpriseid = 325
update Jurisdiction set MassMailInstructions = ''***HALF PAY CLIENT!!***
**Print July Notice of Tax Lien letters on colored stock.  Specify in email to vendor.  - per TAC request via Scott Howard call to Devri on July 1, 2014 ** - DAG
Get holds from TAC with 1st file of year'' where enterpriseid = 471
update Jurisdiction set MassMailInstructions = ''Standard $ Min Mail on Suits and Hold=P'' where enterpriseid = 2
update Jurisdiction set MassMailInstructions = ''Standard $ Min Mail on Suits & Hold=P'' where enterpriseid = 6
update Jurisdiction set MassMailInstructions = ''Codes: NS--Nonsuit CA--Contracual Agreement RJ--Release of Judgment Standard $ Min Mail on Suits & Hold=P'' where enterpriseid = 10
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits PA-DE Payout Defaul RB Rollback Ck w/ Javier to see if we mail on payouts'' where enterpriseid = 290
update Jurisdiction set MassMailInstructions = ''No $ Min Mail on Suits PA-DE Payout Defaul RB Rollback Ck w/ Javier to see if we mail on payouts'' where enterpriseid = 291
update Jurisdiction set MassMailInstructions = ''**Final Notices sent in Feb/March need to be run to include current "target" year only if prior year taxes are also due
**Darby wants "proofs" of EVERY single letter produced for the May notices for her records. ALSO get written confirmation of mailout date from vendor. 
***ALSO include 3 months calculations (through July) Per Darby email 8/11/11 & 4/23/12 & 8/2/12 & 5/2/13** - DAG'' where enterpriseid = 61
update Jurisdiction set MassMailInstructions = ''**33.11 Notices are to be mailed for the Rockdale ISD only -- beginning in 2015.  Per Craig Morgan email to Devri 02/09/2015**
***HALF PAY CLIENT!***
**Copy Craig Morgan on all emailed samples for his records -- approval will still come from Kolette - per email 7/19/10 DAG'' where enterpriseid = 388
update Jurisdiction set MassMailInstructions = ''Standard $ Min Mail on Suits & Hold=P'' where enterpriseid = 389
update Jurisdiction set MassMailInstructions = ''Denton Lthd. Standard $ Min Mail on Suits & Hold=P'' where enterpriseid = 406
update Jurisdiction set MassMailInstructions = ''CC Eva McAfee on everything'' where enterpriseid = 408
update Jurisdiction set MassMailInstructions = ''Default payout letters should reference branch office phone #, not jurisdiction #
**May Notices should be for current tax year ONLY - do NOT include prior years as well - per ELO 5/21/09**UPDATE -- INCLUDE PRIOR YEARS as well per convo w/ ELO after discussing w/ Linda & Noe 05/14/2015- DAG**
**use 33.07 II template** - DAG 05/2010**NOT FOR 2011/2012/2013/2014/2016 MAILING -- mvba did NOT send 33.11 notices for Bastrop for the 2010, 2011, 2012 or 2013, 2015 tax years.  Per Ellen/Cindy email 02/22/11
**ALWAYS use 2 mos calculations per Linda Harmon via Jeanette G. 2/25/10 - DAG**'' where enterpriseid = 815
update Jurisdiction set MassMailInstructions = ''**Foreclosure Notice mailing 1st of September from Aug 2015 file - per HMA 8/11/15
**use 33.07 II template** - DAG 05/2010
For Final Notices in March, need to mail all real, all mineral, and only personal property that has at least last year''''s taxes due -- always run "Prior to Target Year" per Annette email 03/07/11 DAG -- NEVER include current year''''s taxes per HMA 2/29/12
**special language paragraph #1 was added by HMA per phone convo w/ Devri 7/10/2015**
**SEPTEMBER each year - have Weston run program to remove residual 1/4 & 1/2 pay flags from all accounts.  + run export report & manually remove all "Y" holds - per Maria email 9/17/2013 DAG
***FEBRUARY 2010 - send Final Notices at same time at 33.11''''s per Annette & Harvey via email 2/16/10 DAG'' where enterpriseid = 387
update Jurisdiction set MassMailInstructions = ''San Angelo Lthd. Find out if they are doing their own May Notices'' where enterpriseid = 439
update Jurisdiction set MassMailInstructions = ''**Use 3307 II**'' where enterpriseid = 452
update Jurisdiction set MassMailInstructions = ''Verify Holds (T.O. may be unable to determine) No $ Min Mail on Suits & Hold=P'' where enterpriseid = 466
update Jurisdiction set MassMailInstructions = ''***Get approval from Sandy AS WELL as Brittany in Denton office -- 12/11/09 DAG
**use 33.07 II template** - DAG 02/2011'' where enterpriseid = 1039
update Jurisdiction set MassMailInstructions = ''Replace "payment must be made to" paragraph with the following:The HIll CAD collects for Penelope ISD.  Payment must be made to the Hill County Appraisal District and sent directly to the Chief Appraiser, P. O. Box 416, Hillsboro, TX 76645, 254-582-2508.'' where enterpriseid = 876
update Jurisdiction set MassMailInstructions = ''All mass notices should use McLennan tax office address as follows:McLennan County Tax OfficeP. O. Box 406, Waco, TX 76703215 N. 5th St, Waco, TX 76701(254) 757-5133'' where enterpriseid = 372
update Jurisdiction set MassMailInstructions = ''**Terry Treadway at Gorman ISD is wanting us to do a mass mailout mid-February instead of March for her** - per Jacey Storm email to Devri 1/31/2014'' where enterpriseid = 149
update Jurisdiction set MassMailInstructions = ''**After EACH mailout, email TAC the "letters" report detailing every letter sent -- she uses it for proof of mailing -- per Eva email 8/9/11**
Mass notices should include all sub-jurs, even non-clients, per SJV 8/2008.
May Notices - see prior year''''s work order for special instructions
Do standard delinquent mailing at same time as May notices 2011 -- per email DAG 4/28/11
***Spec Parag. 1 (below) is for JULY NOTICES ONLY - per SJV 7/9/10 - DAG::
"**IF YOU HAVE RECEIVED A LETTER FROM A PRIVATE LENDER REGARDING YOUR DELINQUENT TAXES AND THE TRANSFER OF THE TAX LIEN ON YOUR PROPERTY, PLEASE CONTACT THE TAX OFFICE ABOUT YOUR OPTIONS BEFORE ELECTING TO HAVE A PRIVATE LENDER PAY YOUR DELINQUENT TAXES.**"'' where enterpriseid = 209
update Jurisdiction set MassMailInstructions = ''Always mail at same time as Nueces Canyon'' where enterpriseid = 430
update Jurisdiction set MassMailInstructions = ''**Per TAC, wants letters sent to ALL holds for ALL letters**
Insert the following in Special Paragraph 2 for Tax Lien Notices in July:
"If this statement is NOT correct, please respond, giving details to the County Auditor, Janet Martin, Erath County Courthouse, Stephenville, Texas 76401, who is now performing our annual audit."'' where enterpriseid = 158
update Jurisdiction set MassMailInstructions = ''Replace "payment must be made to" paragraph with the following:"The Hill CAD collects for City of Whitney.  Payment must be made to the Hill County Appraisal District and sent directly to the Chief Appraiser, P. O. Box 416, Hillsboro, Texas 76645, 254-582-2508"'' where enterpriseid = 875
update Jurisdiction set MassMailInstructions = ''**Use 3307 II Template**
33.11 Notices start February 2015, per HMA email to DAG 02/13/2015 ** Request list of VIT accounts from Leslee so we can exclude them from 33.11 -- Cindy MAY be able to create a secondary file of only VIT accounts -- refer to 2016 email communications**
**Run Statements (for ALL years - per Leslie email to DAG 2/22/16) at same time as 3311 -- exclude current year BPP due to 3311 run**
2014 MAY NOTICES need to be run from the 5/19 file - per Leslie email to Devri 2/20/14
**STATEMENTS should ALWAYS be run for ALL years - per HMA 3/2/09**
**STATEMENTS & MAY NOTICES change phone # to Jurisdiction for Tax Office LTR HEAD mailings**'' where enterpriseid = 26
update Jurisdiction set MassMailInstructions = ''Replace "payment must be made to" paragraph with the following:The Hill CAD collects for Mt. Calm ISD.  Payment must be made to the Hill County Appraisal District and sent directly to the Chief Appraiser, P. O. Box 416, Hillsboro, Texas 76645, 254-582-2508.'' where enterpriseid = 877
update Jurisdiction set MassMailInstructions = ''ALWAYS run export & flag exempt accounts:  City of Lacy, City of McGregor, City of Waco, Lavega ISD, McLennan County, State of Texas'' where enterpriseid = 371
update Jurisdiction set MassMailInstructions = ''Mass notices should use the McLennan County Tax Office address as follows:McLennan County Tax OfficeP. O. Box 406, Waco, TX 76703215 N. 5th St., Waco, TX 76701(254) 757-5133'' where enterpriseid = 373
update Jurisdiction set MassMailInstructions = ''All mass notices should use McLennan County Tax Office Address as follows:McLennan County Tax OfficeP. O. Box 406, Waco, TX 76703215 N. 5th St., Waco, TX 76701(254) 757-5133'' where enterpriseid = 378
update Jurisdiction set MassMailInstructions = ''All mass notices should use McLennan County Tax Office Address as follows:McLennan County Tax OfficeP. O. Box 406, Waco, TX 76703215 N. 5th St., Waco, TX 76701(254) 757-5133'' where enterpriseid = 379
update Jurisdiction set MassMailInstructions = ''**Always use 2 months calculations in letters** Per Phalby - use $1.00 only in May notices.
AUG/SEPT -- Liz Vaughn wants a "SUIT LETTER" mailing for accounts with 2015''''s ONLY due (no prior years). - per email from Liz to Cindy/Devri Aug 1 2016'' where enterpriseid = 219
update Jurisdiction set MassMailInstructions = ''Send all letter samples to both Angie Boyd and Sandy Burkett for approvl 11/09 DAG
Per TAC - always mail "Y" on holds
Per TAC - list all subjurisdictions in body of letter
***Wilbarger CAD & Wilbarger County letters must ALWAYS be mailed on the same day -- coordinate w/ client & Cindy to make this happen EACH TIME***3/9/09'' where enterpriseid = 537
update Jurisdiction set MassMailInstructions = ''**OCTOBER 2015 -- LIZ WANTS LETTERS TO DO OUT IN OCTOBER, INCLUDING CALCULATIONS FOR NOVEMBER -- PER 9/4/15 EMAIL TO DAG**
****AUG/SEPT -- Liz Vaughn wants a "SUIT LETTER" mailing for accounts with 2015''''s ONLY due (no prior years). - per email from Liz to Cindy/Devri Aug 1 2016'' where enterpriseid = 238
update Jurisdiction set MassMailInstructions = ''**Mark Mansfield ISD as ''''Exempt''''
Copy of all Letters to Pshyara in Denton 11/09 DAG'' where enterpriseid = 959
update Jurisdiction set MassMailInstructions = ''Put Palestine Office Address for letterhead on all mailouts (replace letterhead address in work order) - 703 N. Mallard, Suite 104A, Palestine, Texas 75801-2923
**Special Parag. 2 is for all mailings EXCEPT May**
**MAY NOTICES** Include ALL subjurisdictions, even the ones we don''''t represent. Manually override - per email from Cindy/Robert Meyers 04/29/2014 - DAG'' where enterpriseid = 1
update Jurisdiction set MassMailInstructions = ''**use 33.07 II template** - DAG 02/2011
**Send July Notices on colored paper - per John O''''Connell email to Devri 7/2/2014** -DAG
$$ min changed to $0 per John O''''Connel email 7/7/11 -- DAG'' where enterpriseid = 74
update Jurisdiction set MassMailInstructions = ''***Get approval from Sandy AS WELL as Pshyara in Denton office -- 12/11/09 DAG
"If all goes as planned,  the April file will also show Celina ISD.  They are a new client effective March 1, 2010.  I will want to do a FINAL notice for WISD and ST. PAUL.
I will also want to do an INITIAL notice just like I did when we picked up the City of San Marcos.  I will give Devri the form letter."- Gil Bragg email 3/25/10'' where enterpriseid = 91
update Jurisdiction set MassMailInstructions = ''Drop Box for Letters: P.O. Box 659480, San Antonio, TX 78265-9480 (080-3)
**Always send Karen an export list of all holds based on new upload - she will flag/unflag any new holds before we process letters -- per email 7/14/09 DAG**'' where enterpriseid = 92
update Jurisdiction set MassMailInstructions = ''floydcad@sbcglobal.net
**use 33.07 II template** - DAG 05/2010'' where enterpriseid = 939
update Jurisdiction set MassMailInstructions = ''Verify Holds Standard $ Min Mail on Suits & Hold=P FAX Sample ltr. to Georgetown'' where enterpriseid = 552
update Jurisdiction set MassMailInstructions = ''Christie Latham replaced Terry Sullivan effective 1/1/2014 - DAG'' where enterpriseid = 460
update Jurisdiction set MassMailInstructions = ''**Verify figures on all letters closely -- figures were missing entirely from their July 2015 mailing -- per Trecia email to Devri 7/16/15**
**Statements should be sent at the same time as 33.11 Notices in Feb 2015 - see Liz Vaughn email 1/30/2015 - DAG** 
**May notices - use 33.07 II
**Drop minimum to $0 for every OTHER July mailing -- starting with JULY 2013.  Per Liz Vaughn email 11/28/2011 - DAG
**AUG/SEPT -- Liz Vaughn wants a "SUIT LETTER" mailing for accounts with 2015''''s ONLY due (no prior years). - per email from Liz to Cindy/Devri Aug 1 2016'' where enterpriseid = 196
update Jurisdiction set MassMailInstructions = ''****Change letter per envelope count from 4 to 3 for all Mexia ISD mailings & change back afterwards -- there is a special 1 page insert that needs to be inserted with ALL letters.  Business Ink has the insert, but master copies are in the Mexia (L147AD) mass mailing folder.  Periodically update the board member names.  Robert Meyers approved/provided everything.*** -- per Aeridy email to Devri 11/6/2013'' where enterpriseid = 332
update Jurisdiction set MassMailInstructions = ''tax_collector@coryellcounty.org'' where enterpriseid = 107
update Jurisdiction set MassMailInstructions = ''**Use 3307 II**'' where enterpriseid = 1099
update Jurisdiction set MassMailInstructions = ''**Per Jan Evans (TAC), definitely send May & July notices -- any other tape received needs to be verified for mailing -- they often will NOT want standard spring/fall mailings. 4/7/09 DAG***  
**Per Jan Evans, change dollar minimum from $5 to $0 - wants letters sent on everything.  Per email 5/19/09 DAG**'' where enterpriseid = 207
update Jurisdiction set MassMailInstructions = ''**Use 3307 II Template**
**Always run Half Pay I at same time as May (3307) notices**
**Exclude VIT accounts for 3311''''s (delq date of 4/1 as opposed to Feb 1) -- see FEb 29 2015 email from Kim Kinder to DAG: .  "They have a mortgage code of 8888 and mortgage key of 114.  Can you exclude those in the future on February mailings only?"   
**Mid-year, create a batch of >65 Deferral accounts & send a "Deferral" mailing -- see email for instructions from KKinder to DAG 12/17/2014 -- Board Mandated**
Put both New Boston and Texarkana phone #''''s on letter.
- May notices and Half Pay letters need to be run at same time.  
**Always include 3 mos calculations in letters**
*November/December mailing -- request that Weston remove residual 1/2 & 1/4 pay flags from Bowie accounts PRIOR to mailing -- per Kim Kinder email 11/17/11*-DAG
*November/December mailing - send special "Deferral" letter at the same time as Final Notices - requested by KKinder*'' where enterpriseid = 40
update Jurisdiction set MassMailInstructions = ''**Use 3307 II**
**See 2016 processing instruction scans for both 3311 & 3307 (Feb & May) -- Wharton CAD calculates BPP Mobile Homes w/ different delinquency dates (MH''''s Only) -- special handling required for BOTH mailings.
**OVERRIDE:  Include all subjurisdictions incl. "FEE" and "ABS"
**Per email from Matthew to DAG 2/12/2016 "do four mass mailings a year for Wharton: February, May, July and November.  If the final notice worked in 2014, let’s go ahead and send those along with the 33.11’s" 
**Copy Leslie McCluskie on all templates** - DAG 3/28/14'' where enterpriseid = 529
update Jurisdiction set MassMailInstructions = ''Always mail at same time as Leakey ISD'' where enterpriseid = 1179
update Jurisdiction set MassMailInstructions = ''**Use 3307 II Template**
Spec Parag 2 (following) for JULY NOTICES ONLY per SJV 7/9/10 - DAG :
"**IF YOU HAVE RECEIVED A LETTER FROM A PRIVATE LENDER REGARDING YOUR DELINQUENT TAXES AND THE TRANSFER OF THE TAX LIEN ON YOUR PROPERTY, PLEASE CONTACT THE TAX OFFICE ABOUT YOUR OPTIONS BEFORE ELECTING TO HAVE A PRIVATE LENDER PAY YOUR DELINQUENT TAXES.**
**MAY NOTICES -- have Cindy flip switch to TURN OFF Attorney Fees (15% - aka 33.48''''s) before processing mailing - Calhoun does NOT collect Atty Fees on current year taxes, regardless of suit status.  - per Noe 5/13/2014 email to Devri
--Dollar minimum changed from $5 to $0 via Noe email 06/04/2013 (based on Jerry Daum instruction) -- DAG 6/4/13
--Dollar minimum changed back from $0 to $5 via Becky Canas conversation 11/7/2013 (based on new Jerry Daum instruction) -- DAG 11/7/13'' where enterpriseid = 70
update Jurisdiction set MassMailInstructions = ''**33.11 in Feb -- always include calculations through April per Natalie P email to Devri 1/13/16**
**Use 3307 II**
--CC: Wendy Lancaster-Grove on all mailings after approval--
**MAY NOTICES (3307) - Always include 3 months calculations - per Liza 05/08/2013*
**Special paragraph 2 is ONLY for November (Foreclosure) mailing: **Please note that 2014 taxes may be due in addition to the delinquent tax years reflected on this notice.** - DAG 11/09/12
**APRIL 2013 mailing -- include 2012 taxes in Final Notice, only if priors due** - per John OConnell 3/20/13 DAG**
**After approval, copy Wendy Grove (wendy.grove@mvbalaw.com) on sample letters for advance notice of mailing. -- per Wendy request via Tanya Martinez 11/19/2012
**Office changed to Waco per Robert email 7/9/13, but use Brownwood office # for mass mailings: "Please use the Brownwood office phone number 325-643-2560." -- see email from 7/9/2013 DAG**'' where enterpriseid = 1059
update Jurisdiction set MassMailInstructions = ''**Use 33.07 II**  -- May notices -- always include prior years per J Huddleston 5/12/16
***Calculation issue report by Matthew 8/4/2016 -- HOLD ALL MAILINGS until he is consulted.  Possible "supplement" figures are being dropped??  -- DAG 8/4/16**'' where enterpriseid = 1199
')
end