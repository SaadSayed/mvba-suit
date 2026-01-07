using System;
using System.IO;
using System.Text;

using EtlGate;

using JetBrains.Annotations;

using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0020_Create_SubjurisdictionDataloadComments : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0020_Create_SubjurisdictionDataloadComments(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public void Update()
		{
			Console.WriteLine(GetType().Name+" starts...");

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				var ms = new MemoryStream(Encoding.ASCII.GetBytes(Data));
				foreach (var record in new CsvReader(new DelimitedDataReader(new StreamTokenizer())).ReadFrom(ms, hasHeaderRow:true))
				{
					var comment = new SubjurisdictionDataloadComment
					{
						SubjurisdictionKey = record.GetField("SUBJURISDICTION_KEY"),
						Comment = record.GetField("SUBJURISDICTION_COMMENT").Replace(@"\r","\r").Replace(@"\n","\n")
					};
					if (comment.Comment.IsNullOrEmpty(true))
					{
						continue;
					}
					session.Store(comment);
				}
				session.SaveChanges("initialize subjurisdiction dataload comments");
			}

			Console.WriteLine("ends...");
		}

		public bool CanBeReRun => false;

		/// <summary>
		///		  select REPLACE(REPLACE(subjurisdiction_comment, CHR(13), '\r'), CHR(10), '\n') as subjurisdiction_comment, jurisdiction_code || '_' || subjurisdiction_code
		///		  from subjurisdiction s
		///		  	join jurisdiction j on s.jurisdiction_id = j.jurisdiction_id
		///		  	where subjurisdiction_comment is not null
		///		  order by subjurisdiction_code
		///
		/// then replace " with ""
		/// </summary>
		private const string Data = @"""SUBJURISDICTION_COMMENT"",""SUBJURISDICTION_KEY""
""33.11 turned off at Client request, 2/2011."",""L011_000""
""33.07  causes issue with half-pay calculation in special mailing sent in May.  Add the current year at 0% on each sub-jur until the mailing has been approved, then delete.  This allows anybody inadvertently processing suits/letters/bankruptcies etc. to still calculate accurately (so long as they aren't extending calculation into July).\r\nFor July 1/2 pay notice, turn 33.11 off."",""L019C2_000""
""33.11 turned back on 2/2015 per Noe"",""L029AD_000""
""33.11 added to all entities EXCEPT Dublin ISD & Three Way ISD per RLM, 2/16/2017"",""L072_000""
""33.11 fees removed per Scott 5/2008"",""L138AD_000""
""Beginning July 1, 2007, collection % moves to 20%."",""L153AD_000""
""33.11 fees removed per Scott 5/2008\r\n20% fee on all years per TPeacock 7/08.\r\nChanged back per Scott 6/1/2009 to .15 on 2005 & prior, .20 2006 and forward.\r\n33.11 fees reinstated per Scott 2/2015."",""L209AD_000""
""33.11 fee removed per gsh.  Reinstated 33.11 02/2018."",""L223AD_000""
""33.11 fees turned off per Scott 5/2008"",""L132AD_000""
""Represented by Perdue.  Included in May 2014 mailing."",""L001_101""
""33.11 fee removed per gsh. 33.11 reinstated 2/2018"",""L223AD_101""
""Beginning July 1, 2007, collection % moves to 20%."",""L153AD_101""
""Contract changed to 20% 7/1/2019.  (Plus added related PIDs - PID24 Jackson Ridge PID#1 and PID33 WInn Ridge South PID.  Also added Jackson Ridge PID#2 but no taxes being assessed at 7/2019, to be added in another year or 2.)"",""L061_101""
""33.11 fee turned off at client request, 2/2011."",""L011_101""
""Note:  Legacy jurfile is still set to process old suits for 6 month period.  To be terminated Feb 28, 2008."",""L244AD_101""
""7/9/2007 advised by RLM that contract goes to 20% for 2007 tax year."",""L050_102""
""Contract with City of Frankston begins 02/12/2019. Some accounts for the City of Frankston are collected by Henderson County."",""L001_102""
""33.11 fee turned off at client request, 2/2011."",""L011_102""
""33.11 fee removed per gsh. Reinstated 33.11 2/2018."",""L223AD_102""
""Change collection fee to 20% on July 1, 2007."",""L153AD_102""
""Client terminated and deactivated 12/24/2018 per HMA."",""L099S1_102""
""Collections moved to County 10/01/2006.  (Formerly L200C1)"",""L200_102""
""Have adopted 33.11 penalty (3/31/06)"",""L061_102""
""Change collection fee to 20% on July 1, 2007."",""L153AD_103""
""33.11 fee turned off at client request, 2/2011."",""L011_103""
""Formerly L166C1.  Merged into County 10/2008."",""L166_103""
""1/2017 - being represented by Elsey & Elsey"",""L061_103""
""33.11 flags removed due to tax year rollback in 2008.  Reapply in 2009.\r\n33.11 fees removed at client request, 2/2011.\r\nReapplied 2/2012.\r\n33.07 percentages update 6/5/2014 per EVaughn.\r\nCollections moved to Upshur and Gregg Counties, Aug 2019."",""L092S1_104""
""Moved from L067C1 to L067AD on 11/1/2018."",""L067AD_105""
""No longer represent 6/2016\r\nJoint client with Sawko & Burroughs, 1/2017"",""L061_105""
""New contract isn't completely clear whether 33.11 to be collected  Brittany says yes,"",""L061_106""
""This is the portion of the City of Longview that is within Harrison County and now collected by the CAD.  Per Phalby 7/2008 calculation to be set the same as other subjurs under CAD."",""L102AD_106""
""Joint client with Sawko & Burroughs."",""L061_107""
""33.11 flags removed due to tax year rollback in 2008.  Reapply in 2009.\r\n33.11 fees removed at client request, 2/2011.\r\nReapplied 2/2012."",""L092S1_107""
""Joint client with Sawko & Burroughs"",""L061_111""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_112""
""New for 2008."",""L014_112""
""Joint client with Sawko & Burroughs"",""L061_113""
""Contract begins Mar 5, 2018.  Joint client with Sawko & Burroughs.\r\nMVBA work will not begin until April 1, 2018, to allow Linebarger exit period.  Turn on the last week of March for MVBA work to begin."",""L061_114""
""Inactive jurisdiction per list from Tax Office"",""L061_118""
""Received word 5/27/2008 that contract had been terminated around 10/2007.\r\nJoint client with Sawko & Burroughs, 1/2017."",""L061_119""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_124""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_127""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_128""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_131""
""Added 11/2008."",""L027AD_201""
""Collections moved to County (L047)."",""L047S2_201""
""33.11 fee removed per gsh. Reinstated 33.11 2/2018"",""L223AD_201""
""Change collection fee to 20% on July 1, 2007."",""L153AD_201""
""Contract goes into effect 12/1/2014."",""L067AD_203""
""33.11 fee removed per gsh. Reinstated 33.11 2/2018"",""L223AD_901""
""33.11 fee turned off at client request, 2/2011."",""L011_901""
""Contract reinstated 4/13/2015.  New contract includes 33.11 language; John to confirm before Feb 2016 - until then, leave turned off.  Also, 20% pattern of the other entities in the County to be followed per John."",""L215_901""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_901""
""CISD fax (361) 552-6684"",""L029AD_901""
""Contract terminated and turned off per HMA/LPA 5/2012."",""L244_901""
""Athens ISD Fax:  903-677-6908"",""L107_901""
""33.11 flags removed due to 2008 tax year rollback - reapply in 2009.\r\n33.11 fees removed at client request, 2/2011.\r\nReapplied 2/2012.\r\n33.07 percentages updated per EVaughn 6/5/2014, 1981-2002 at 15% rather than 20%."",""L092S1_901""
""Comanche ISD fax (915) 356-2312.\r\nComanche ISD/CED moved collections to County 5/1/1993."",""L047_901""
""33.11 fee removed per gsh. Reinstated 33.11 2/2018"",""L223AD_902""
""Per Matthew, BISD now comes under the MVBA contract 2/2016."",""L195AD_902""
""Do Not represent"",""L166_902""
""moved to L145, 12/2013"",""L145S1_902""
""Dublin ISD address:  P O Box 169, Dublin 76446"",""L072_902""
""1/2017, being represented by Robert Luna"",""L061_902""
""33.11 fee removed per gsh."",""L030_902""
""New entity for the County 2017, not a client.  Should this change, verify calculation settings - which were defaulted to County settings when added."",""L001_902""
""33.11 fee turned off at client request, 2/2011."",""L011_902""
""Represented by Perdue firm.  Included in May 2014 mailing."",""L001_903""
""Burnet CISD fax (512) 756-7498."",""L027AD_903""
""Per instructions from tax office, adjusted 33.07 fees to be 15% on 2008 & prior.  4/21/2010.\r\nCounty send 33.11 notices in 2/2012, so 33.11 flags turned on for 2011 taxes and forward."",""L043S3_903""
""33.11 fees turned off per Scott 5/2008"",""L067S5_903""
""Contract terminated.  6 month wrap up date reached 2/7/2015."",""L099S1_903""
""Formerly L147AD, combined into consolidated County file May 2019."",""L147_903""
""Change collection fee to 20% on July 1, 2007."",""L153AD_903""
""MVBA now represents Deweyville.  (10/2007)  3 Year contract 10-17-2007 thru 09-30-2010, with auto-renewal.  Specifies that 33.07, 33.08 and 33.11 have been adopted."",""L176_903""
""33.11 fee removed per gsh. Reinstated 33.11 2/2018."",""L223AD_903""
""MVBA does not represent.  Include in mass notices and production letters anyway, per SJV 8/2008."",""L100_904""
""Represented by Linebarger firm, included in May 2014 mailing."",""L001_904""
""33.11 fee removed per gsh. Reinstated 33.11 2/2018"",""L223AD_904""
""33.11 fee turned off at client request, 2/2011."",""L011_904""
""33.11 added in 2/2015 per updated contract and Craig."",""L166_904""
""Change collection fee to 20% on July 1, 2007."",""L153AD_904""
""Marble Falls ISD  fax (830) 693-5685."",""L027AD_904""
""33.11 fee turned off at client request, 2/2011."",""L011_905""
""Contract terminated and turned off per HMA/LPA 5/2012."",""L244_905""
""Change collection fee to 20% on July 1, 2007."",""L153AD_905""
""This is the portion of the district that falls into Floyd County."",""L077AD_905""
""Have adopted 33.11 penalty. (3/31/06)  Remain at 15%."",""L061_905""
""Turned on for processing per Scott and John 8/1/2012. (Had been marked as non-client.)"",""L200_906""
""Killeen ISD fax #(817) 526-2528"",""L014_906""
""Texarkana ISD fax# (903) 792-8889"",""L019C2_907""
""Change collection fee to 20% on July 1, 2007."",""L153AD_907""
""Not an MVBA client.  Do not process."",""L072_908""
""20% contract effective with 2007 forward."",""L092S3_908""
""MVBA does not represent.  Include in mass notices and production letters anyway, per SJV 8/2008."",""L100_908""
""Represented by Linebarger firm.  Included in May 2014 mailing."",""L001_909""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_910""
""Joint client with Sawko & Burroughs, 1/2017."",""L061_912""
""Merged with Williamson County 9/1/2008.  (Previously L246S6)"",""L246_913""
""Waco ISD fax:  817-754-1223 or 817-755-3998 (tax office)"",""L161C2_914""
""Collected by Collin County."",""L043S2_914""
""Contract changed to 20% effective with 2007, per RLM."",""L161C2_923""
""33.11 fee removed per gsh. Reinstated 33.11 2/2018."",""L223AD_934""
""Turned on for processing per Scott and John (7/31/2012).  (Had been marked as non-client.)"",""L200_9XX""
""turned off per Julie 5/2013"",""L160AD_ABS""
""turned off per Julie 5/2013"",""L160AD_ADF""
""turned off per Julie 5/2013"",""L160AD_ADL""
""Accrues no penalty, interest or fees.\r\n(Changed code from LPR to BP4.  LPR was not in use. CW-3/14/2011)"",""L102AD_BP4""
""8/2007 - the taxes coded BP4 were formerly in subjur BPP.  For consistency in format they have been moved to BP4."",""L014_BP4""
""Client terminated and deactivated per HMA, 12/24/2018."",""L099S1_BPC""
""No penalty, interest or attorney fees to be charged.  This is a penalty for not rendering personal property and accrues no additional charges.  This will only apply to the tax year 2004.  2005 and forward will be calculated at normal penalty and interest and amounts will be inserted under subjur PAD."",""L014_BPP""
""This is the penalty for years 2005 and forward."",""L029AD_BPP""
""County sent 33.11 notices in 2/2012, so 33.11 fees turned on for tax year 2011 and forward."",""L043S3_BPP""
""moved to L145 - 12/2013"",""L145S1_BPP""
""33.11 fees removed at client request, 2/2011.\r\nReapplied 2/2012."",""L092S1_BPP""
""33.11 fees removed at client request, 2/2011.\r\nReapplied 2/2012."",""L092S1_BPS""
""33.11 fees removed at client request, 2/2011."",""L092S1_BPW""
""33.11 fee turned off at client request, 2/2011."",""L011_BT1""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_C10""
""Name change from Town of Clark, 11/2005"",""L061_C42""
""Created for Suit Processing Only"",""L037AD_CAD""
""Records were received with erroneous taxes due for this subjur.  Per TAC, she showed nothing due.  Have turned this subjur off for processing until told to do otherwise.  7/2012"",""L122S2_CAD""
""turned off per Julie 5/2013"",""L160AD_CC ""
""1/2017 - being represented by Robert Luna"",""L061_CE5""
""Joint client with Sawko & Burroughs, 1/2017."",""L061_CE7""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_CE8""
""moved to L145 - 12/2013"",""L145S1_CED""
""Change collection fee to 20% on July 1, 2007."",""L153AD_CED""
""Contract with City of Frankston begins 02/12/2019.  Majority of the taxes for the City of Frankston are collected by Anderson County."",""L107_CFR""
""Begin collection in 2006.  Covers properties taxed 2005 & prior by Lake LBJ MUDs."",""L027AD_CHB""
""This is the Williamson County portion of the City of Pflugerville, added to rolls in 2008."",""L246_CPF""
""33.11 fee removed per gsh. Reinstated 33.11 2/2018."",""L223AD_CWL""
""First year 2009."",""L081_DIS""
""33.11 fee turned off at client request, 2/2011."",""L011_EM1""
""33.11 fee turned off at client request, 2/2011."",""L011_EM2""
""Contract info updated 5/4/2016 according to copy of contract received. LSW"",""L018_ESD""
""Turned to inactive per Tax Office (via Pat) 11/20/2013.  Old certificate fees were continuing to show up on some accounts."",""L018_FEE""
""This is the Interest & Sinking portion.  2006 is first year sent.  Combined for processing through Entity 902."",""L081_FIS""
""This is an MVBA client, but only to be processed when specified by GTB."",""L046_HLS""
""Change collection fee to 20% on July 1, 2007."",""L153AD_HPW""
""Added for old suit & bk processing."",""L109_ISD""
""Per JBG Juno ISD is still to be included in processing 7/2007."",""L233S1_JED""
""Juno ISD is still included in our processing per JBG 7/2007."",""L233S1_JUN""
""turned off per Julie 5/2013"",""L160AD_LER""
""33.11 fee removed per gsh."",""L030_LFL""
""GDS software does not properly calculate 2004 penalty, so MVBA calculation is set to normal to accommodate client."",""L072_LRN""
""This is an MVBA client, but only to be processed with specified by GTB."",""L046_LZD""
""33.11 turned off at client request."",""L011_M1A""
""33.11 turned off at client request"",""L011_M1D""
""33.11 fee turned off at client request, 2/2011."",""L011_M1E""
""33.11 fee turned off at client request, 2/2011."",""L011_M1F""
""Added 2017"",""L011_MD1""
""Joint client with Sawko & Burroughs"",""L061_MM1""
""Per Kelli, there is to be no additional penalty, interest or attorney fees for this entity.  Strictly base amount only.  7/29/15."",""L105_MYS""
""Was L061W2.  Merged with County October 1, 2008."",""L061_OP2""
""33.11 fees removed at client request, 2/2011.\r\nReapplied 2/2012."",""L092S1_OTH""
""All P&I, Atty Fees removed per Tax Office 2/25/2011.\r\nP&I, Atty fees now accrue per SMO (2/24/2012)."",""L246_P01""
""Joint client with Sawko & Burroughs."",""L061_P14""
""Sawko & Burroughs joint client."",""L061_P19""
""Joint client with Sawko & Burroughs."",""L061_P23""
""Contract in force 7/1/2019.  (Added as sub-entity of City of Aubrey contract)"",""L061_P24""
""Contract in force 7/1/2019. (New, entity under City of Aubrey)"",""L061_P33""
""This subjur is the unrendered business personal penalty, with the amounts due all sub entities for the CAD combined into one figure.  Normal P&I, attorney fees apply."",""L014_PAD""
""33.11 fee turned off at client request, 2/2011."",""L011_PCF""
""This is a special assessment district and does not at this time (8/2017) levy taxes.  Joint client with Sawko & Burroughs."",""L061_PI1""
""Joint Client with Sawko & Burroughs, 1/2017. Contract changed to Linebarger in 2015 - set to inactive 7/26/2018."",""L061_PI5""
""Need to verify calculation settings.  No contract in house 2/2/2015."",""L061_PI6""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_PI7""
""33.11 fee turned off at client request, 2/2011."",""L011_PID""
""All P&I and atty fees removed per Tax Office 2/25/2011.\r\nChange to normal calculation 5/28/2014 per Tax Office."",""L246_PID""
""33.11 fee turned off at client request, 2/2011."",""L011_PMF""
""Per KWhigham 1/15/16, this entity is to have no penalties, interest or attorney fees for 7 years after it was created in 2012.  I have turned off the calculation.  Need to review in 2019.  (Prior setting at Regular P&I and .15 beginning 1981.)"",""L105_PPR""
""33.11 fee turned off at client request, 2/2011."",""L011_PSF""
""turned off per Julie 5/2013"",""L160AD_PUB""
""33.07 formerly began in 1988."",""L029AD_PUD""
""33.11 fee turned off at client request, 2/2011."",""L011_RD1""
""33.11 fee turned off at client request, 2/2011."",""L011_RD3""
""Do not process."",""L094_RD7""
""Moved to L061R1, collections handled by Bob Leared Interests."",""L061_RUD""
""6 month end of contract expired, switched to inactive 4/2017."",""L022_S02""
""6 month end of contract expired, de-activated 4/2017."",""L022_S03""
""New fee category, Mar 2018."",""L102AD_S23""
""MVBA does not represent. Include in mass notices and production letters anyway, per SJV 8/2008."",""L100_SED""
""Primarily in Palo Pinto county.  Portion that crosses into Erath added to collections 9/2008."",""L072_SGO""
""turned off per Julie 5/2013"",""L160AD_SHF""
""33.11 reinstated 2/2018"",""L223AD_SOT""
""This is the Williamson County portion, added to roll in 2008."",""L246_SPF""
""Plainview ISD is out of Hale County.  Floyd CAD will collect the portion of their taxes that extend into Floyd County."",""L077AD_SPL""
""Primarily in Palo Pinto  County.  Portion that crosses into Erath added to collections 9/2008."",""L072_SSA""
""Collected by Collin County."",""L043C3_STP""
""This is an MVBA client, but only to be processed when specified by GTB."",""L046_TCS""
""This is Interest & Sinking portion for Teague.  2006 first year sent."",""L081_TIS""
""33.11 % removed to match calculations by CAD 5/5/08"",""L221AD_UPP""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_W02""
""This is the Williamson County portion of a WCID that bridges Travis/Wmson."",""L246_W12""
""1/2017 - represented by Elsey & Elsey"",""L061_W13""
""Formerly called FWD#9."",""L061_W16""
""1/2017 - being represented by Elsey & Elsey"",""L061_W21""
""Joint client with Sawko & Burroughs, 1/2017\r\nEmail Jan 12/2017 states % is now 20%"",""L061_W22""
""Joint client with Sawko & Burroughs, 1/2017"",""L061_W23""
""Changed to 20% per Brittany (9/2008)\r\n7/2019 - name changed from Denton County FWSD 8-C to Frisco West Water Control Improvement District of Denton County.  Nothing but name changed.  All coding and calculation remained the same.  They are the same district, just renamed."",""L061_W24""
""Added per Brittany 12/2014 - contract was signed back in 2013"",""L061_W32""
""Joint client with Sawko & Burroughs - added Oct 2017"",""L061_W41""
""Need to review calculation settings.  No contract in house yet.  2/2/2015"",""L061_W42""
""Joint client with Sawko & Burroughs"",""L061_W43""
""Joint client with Sawko & Burroughs."",""L061_W47""
""33.11 fee turned off at client request, 2/2011."",""L011_WC3""
""33.11 fee removed per gsh. Reinstated 33.11 2/2018"",""L223AD_WCD""
""Not an MVBA client.  Do not process.  Turned off per Stan 3/2003."",""L072_WD1""
""Not an MVBA client.  Do not process. Turned off per Stan 3/2003."",""L072_WD2""
""Verify P&I and attorney fees to be charged, if any.  The amounts due are assessments and not ad valorem taxes."",""L011WD_WD2""
""Per L. Hillard 1/28/2019 - official name is Wharton County Water & Improvement District 2 but is aka East Bernard Water District."",""L241_WD2""
""MVBA does not represent.  Include in letters anyway, per SJV 8/2008."",""L100_WED""
""This is Interest and Sinking portion for Wortham I. S. D.  2006 first year sent."",""L081_WIS""
""33.07 formerly began at 1990."",""L029AD_WSC""
""Change collection fee to 20% on July 1, 2007."",""L153AD_WSP""
";
	}
}