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
	public class RavenDataUpdater_0020_Create_JurisdictionDataloadComments : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0020_Create_JurisdictionDataloadComments(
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
					var comment = new JurisdictionDataloadComment
					{
						JurisdictionKey = record.GetField("JURISDICTION_CODE"),
						Comment = record.GetField("JURISDICTION_COMMENT").Replace(@"\r","\r").Replace(@"\n","\n")
					};
					if (comment.Comment.IsNullOrEmpty(true))
					{
						continue;
					}
					session.Store(comment);
				}
				session.SaveChanges("initialize jurisdiction dataload comments");
			}

			Console.WriteLine("ends...");
		}

		public bool CanBeReRun => false;

		/// <summary>
		///		select REPLACE(REPLACE(subjurisdiction_comment, CHR(13), '\r'), CHR(10), '\n') as subjurisdiction_comment, subjurisdiction_code
		///			from subjurisdiction
		///			where subjurisdiction_comment is not null
		///		order by subjurisdiction_code
		///
		/// then replace " with ""
		/// </summary>
		private const string Data = @"""JURISDICTION_COMMENT"",""JURISDICTION_CODE""
""33.48 fees changed to 20% per RLM on 2/5/2015"",""L001""
""Collections have moved to Anderson County (see L001), effective 7/1/2007."",""L001S4""
""Contract cancelled (4/1/2011)"",""L007C3""
""33.48 fees were removed per Ellen @ Bastrop, 5/13/2008."",""L011""
""Moved as sub-jur under L011."",""L011S2""
""Moved as subjur under L011."",""L011S3""
""Moved as subjur under L011."",""L011S4""
""Validate P&I, if any, and attorney fees, if any, before sending any notices.  Amounts due the WCID are assessments and not ad valorem taxes.\r\n\r\n4/2011 - advised that suits should add 15% attorney fees, but otherwise nothing else added."",""L011WD""
""No Abstractor Fees."",""L018""
""No Abstractor's fees.\r\nCollections moved to Bosque County 7/2008."",""L018C1""
""Chief Appraiser is Mike Brower 06/2010 - email mbrower@bowieappraisal.org\r\n\r\nFor the purpose of 33.11 notices, VIT accounts (mtg code 8888 and mtg key 114) are flagged with """"Other"""" on type and not personal.\r\n(2/2017, the accounts coded 8888 were not consistently including the 114 key, so check done only on the code)\r\n\r\nSubjur calc adjust necessary in May&July - see notes at subjur level on County."",""L019C2""
""Turn off 33.48 fees for the May 33.07 notice.  They do not add atty fees until after Judgment if current years are included in suit prior to July."",""L021""
""33.48 percentage set to 20% per RLM. 5/6/2015"",""L025AD""
""Darby phone extension is #37.  The tax office is #2***."",""L027AD""
""Calhoun CAD is a 33.11 client, but can not as yet calculate the alternate P&I required.  The flags are being set on the tax records but for now are turned off in the client file.\r\n33.11 calculation re-instated 2015 per Noe.\r\n\r\nNew Chief Appraiser as of 03/01/2015, contact info:\r\njhubbell@calhouncad.org\r\n361-552-4560 ext 208\r\n\r\n33.48 fees turned off for 33.07 mailing - per Noe/Devri 5/2016"",""L029AD""
""No Abstractor Fees.  As of 1/2012, we will collect Abstract fees."",""L037""
""No Abstractor Fees."",""L043C3""
""Collected by Collin County."",""L043C4""
""Collected by Collin County.\r\nContract ends July 1, 2012."",""L043S2""
""No Abstractor Fees."",""L047""
""Fax machine is at Hospital.\r\nNo Abstractor Fees.\r\n9/2011 - merged into Comanche County Tax Office, taxes in the process of being added to the County file."",""L047S2""
""Contract terminated per Noe, with instructions to deactivate in September."",""L053""
""The taxes for L054WD were split up and moved to Cities of Ralls & Crosbyton."",""L054WD""
""Collections moved to Eastland CAD, May 2018."",""L067""
""New contract 4/1/2009 changing to 20% for 2008 forward.\r\nMoved collections to CAD 11/2018."",""L067C1""
""City office address is P O Box 749, Eastland 76448; shipping 113 E Commerce, Eastland 76448; phone 254-629-3349; fax 254-629-3171\r\nMoved to L067AD"",""L067C3""
""Moved to L067AD 2/2/2015."",""L067C4""
""New contract 4/1/2009 changed to 20% for 2008 forward.\r\nMoved to L067AD 2/2/2015."",""L067S1""
""New contract 4/1/2009, changing to 20% for 2008 forward.\r\nMoved to L067AD 2/2/2015"",""L067S2""
""New contract 4/1/2009, changing to 20% for 2008 forward."",""L067S3""
""2/1/2009, Angie Clower is now the contact person at Eastland ISD if needed:\r\n254-629-8597\r\n254-631-0628 (fax)\r\nMoved to L067AD 2/2/2015."",""L067S5""
""No Abstractor Fees."",""L078AD""
""No Abstractor Fees.\r\nContract cancelled Nov. 2008 per letter (GTB/CSW)"",""L091C3""
""Taxes for properties in Upshur County are collected by the Upshur County Tax Office.  See L230C2."",""L092C2""
""City of Gladewater moved to split collections in Gregg County and Upshur County, Aug 2019.  See L092C2 and L230C2."",""L092S1""
""Quanah ISD contract terminated; 6 month wrap-up date reached 2/7/2015.\r\nCity of Quanah contract terminated 12/24/2018 and deactivated per HMA."",""L099S1""
""No Abstractor Fee."",""L102""
""5/8/2008 - 33.48 fees set back to 15% per HMA to match CAD calculation."",""L102AD""
""No Abstractor Fees.  As of 1/2012, we will collect Abstract fees."",""L107""
""No Abstractor Fee."",""L107C1""
""McKibben is the Chief Appraiser but is to be referred to as Tax Assessor-Collector on all forms."",""L109AD""
""Collections moved to Hill County Appraisal District 5/2018."",""L109C1""
""Client deactivated per R.Meyers 10/16/2009."",""L109C4""
""No Abstractor Fee."",""L124WD""
""No Abstractor Fee.\r\nCollections moved to Appraisal District 10/2006.\r\nContract terminated Jan 30 2008."",""L130WD""
""No Abstractor Fee."",""L132AD""
""Contract cancelled - collections moved to County (4/1/2011)"",""L133S2""
""Contract terminated per HMA 2/0/2009"",""L134AD""
""(Contract officially expires July 10, 1992)"",""L144""
""No Abstractor Fee."",""L145C3""
""Fax is at the school office."",""L145S1""
""Contract changed to 20% for 2007 forward 5/2008 per RLM"",""L145S2""
""Collections to be split between Leon County (see L145) and Freestone County (see L018) effective Sept/Oct 2011."",""L145S3""
""No Abstractor Fee.\r\nMoved to L145 July 2019."",""L145S4""
""Special contract per fees\r\nMerged into L147, 4/2019."",""L147AD""
""No Abstractor Fees.\r\nMerged into L147 4/2019."",""L147C2""
""Merged into L147, 4/2019."",""L147S1""
""Beginning July 1, 2007, collection fees % goes to 20%."",""L153AD""
""Current year's personal property comes under contract March 1st."",""L161C2""
""2015 - per Maria, Greenwood ISD, City of Odessa and Midland County Utility District are represented by Linebarger.  Not MVBA clients."",""L165AD""
""No Abstractor Fee.  As of 1/2012, we will collect Abstract fees."",""L166""
""No Abstractor Fee.\r\n\r\nCollections moved to County 10/2008 - see L166."",""L166C1""
""File received 4/2015 for analysis of Kirbyville ISD taxes in Newton County."",""L176AD""
""Collections moved to Marfa ISD 8/2005."",""L189C1""
""Contract updated 07/01/2006 to change to 20% contract and to add 33.11 clause """"for all taxing units""""."",""L189S1""
""No Abstractor Fee."",""L195S1""
""No Abstractor Fee."",""L196WD""
""Contract updated 7/1/2006 to 20% and add 33.08."",""L200""
""Collections moved to Runnels County 8/2005."",""L200S1""
""New contract signed 3/23/2009 changing to 20% for 2008 forward."",""L215""
""Verify all calculation prior to sending out first group of letters.\r\n\r\nBetsy Price direct line:  817-212-7212\r\nJan Myrow: 817-884-1051\r\nSusan Riley: 817-884-1121"",""L220C1""
""33.11 & 33.08 resolution signed 9/12/2006.  33.11 not yet being collected per gsh."",""L223AD""
""All subjurisdictions merged into L244."",""L244AD""
""No Abstractor Fees."",""L246S6""
";
	}
}