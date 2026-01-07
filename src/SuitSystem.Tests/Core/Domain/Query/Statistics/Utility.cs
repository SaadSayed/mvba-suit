using System;
using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Tests.Core.Domain.Query.Statistics
{
	[TestFixture]
	public class Utility
	{
		/// <summary>
		///     select distinct CaseEventType, DocumentType, LetterType, s.SuitType, c.JudgmentType
		///     from Statistic s
		///     join [Case] c on c.Id = s.Case_id
		/// </summary>
		private const string Data = @"casedismissed,dismissal,,intervention,NULL
casedismissed,dismissal,,intervention,judgment
casedismissed,dismissal,,suit,NULL
casedismissed,dismissal,,suit,courtcostsjudgment
casedismissed,dismissal,,suit,judgment
casedismissed,dismissal,,suit,takenothingjudgment
casedismissed,dismissal,,taxwarrant,NULL
casedismissed,dismissal,,taxwarrant,judgment
casedismissed,dismissalanddissolution,,taxwarrant,NULL
casedismissed,dismissalanddissolution,,taxwarrant,judgment
casedismissed,dismissalforwantofprosecution,,intervention,NULL
casedismissed,dismissalforwantofprosecution,,intervention,judgment
casedismissed,dismissalforwantofprosecution,,suit,NULL
casedismissed,dismissalforwantofprosecution,,suit,courtcostsjudgment
casedismissed,dismissalforwantofprosecution,,suit,judgment
casedismissed,dismissalforwantofprosecution,,taxwarrant,NULL
casedismissed,dismissalwithcosts,,intervention,NULL
casedismissed,dismissalwithcosts,,intervention,judgment
casedismissed,dismissalwithcosts,,suit,NULL
casedismissed,dismissalwithcosts,,suit,courtcostsjudgment
casedismissed,dismissalwithcosts,,suit,judgment
casedismissed,dismissalwithcosts,,suit,takenothingjudgment
casedismissed,dismissalwithcosts,,taxwarrant,NULL
casedismissed,nonsuit,,intervention,NULL
casedismissed,nonsuit,,intervention,judgment
casedismissed,nonsuit,,suit,NULL
casedismissed,nonsuit,,suit,courtcostsjudgment
casedismissed,nonsuit,,suit,judgment
casedismissed,nonsuit,,suit,takenothingjudgment
casedismissed,nonsuit,,taxwarrant,NULL
casereactivated,none,,intervention,NULL
casereactivated,none,,intervention,judgment
casereactivated,none,,suit,NULL
casereactivated,none,,suit,courtcostsjudgment
casereactivated,none,,suit,judgment
casereactivated,none,,suit,takenothingjudgment
casereactivated,none,,taxwarrant,NULL
courtcostsjudgmenttaken,none,,suit,courtcostsjudgment
courtcostsjudgmenttaken,none,,suit,judgment
courtcostsjudgmenttaken,none,,intervention,courtcostsjudgment
courtcostsjudgmenttaken,none,,suit,NULL
courtcostsjudgmenttaken,none,,suit,courtcostsjudgment
courtcostsjudgmenttaken,none,,suit,judgment
documentcreated,abstractofjudgment,,intervention,judgment
documentcreated,abstractofjudgment,,suit,NULL
documentcreated,abstractofjudgment,,suit,courtcostsjudgment
documentcreated,abstractofjudgment,,suit,judgment
documentcreated,abstractofjudgment,,suit,takenothingjudgment
documentcreated,adlitemanswer,,intervention,judgment
documentcreated,adlitemanswer,,suit,NULL
documentcreated,adlitemanswer,,suit,courtcostsjudgment
documentcreated,adlitemanswer,,suit,judgment
documentcreated,certifiedtaxaffidavit,,intervention,NULL
documentcreated,certifiedtaxaffidavit,,intervention,courtcostsjudgment
documentcreated,certifiedtaxaffidavit,,intervention,judgment
documentcreated,certifiedtaxaffidavit,,intervention,takenothingjudgment
documentcreated,certifiedtaxaffidavit,,suit,NULL
documentcreated,certifiedtaxaffidavit,,suit,courtcostsjudgment
documentcreated,certifiedtaxaffidavit,,suit,judgment
documentcreated,certifiedtaxaffidavit,,suit,takenothingjudgment
documentcreated,certifiedtaxaffidavit,,taxwarrant,NULL
documentcreated,certifiedtaxaffidavit,,taxwarrant,judgment
documentcreated,citation,,intervention,NULL
documentcreated,citation,,intervention,judgment
documentcreated,citation,,intervention,takenothingjudgment
documentcreated,citation,,suit,NULL
documentcreated,citation,,suit,courtcostsjudgment
documentcreated,citation,,suit,judgment
documentcreated,citation,,suit,takenothingjudgment
documentcreated,citation,,taxwarrant,NULL
documentcreated,citation,,taxwarrant,judgment
documentcreated,citationbyposting,,intervention,NULL
documentcreated,citationbyposting,,intervention,judgment
documentcreated,citationbyposting,,suit,NULL
documentcreated,citationbyposting,,suit,courtcostsjudgment
documentcreated,citationbyposting,,suit,judgment
documentcreated,citationbyposting,,suit,takenothingjudgment
documentcreated,citationbypublication,,suit,NULL
documentcreated,citationbypublication,,suit,courtcostsjudgment
documentcreated,citationbypublication,,suit,judgment
documentcreated,courtcostsjudgment,,suit,NULL
documentcreated,courtcostsjudgment,,suit,courtcostsjudgment
documentcreated,courtcostsjudgment,,suit,judgment
documentcreated,courtcostsjudgment,,suit,takenothingjudgment
documentcreated,defaultpayout-presuit,,suit,NULL
documentcreated,defaultpayout-presuit,,suit,courtcostsjudgment
documentcreated,defaultpayout-presuit,,suit,judgment
documentcreated,defaultpayout-presuit,,taxwarrant,NULL
documentcreated,defaultpayout-suit,,suit,NULL
documentcreated,defaultpayout-suit,,suit,courtcostsjudgment
documentcreated,defaultpayout-suit,,suit,judgment
documentcreated,demand,,suit,NULL
documentcreated,demand,,suit,courtcostsjudgment
documentcreated,demand,,suit,judgment
documentcreated,demand,,taxwarrant,NULL
documentcreated,demand,Government Lienholder,suit,NULL
documentcreated,demand,Government Lienholder,suit,courtcostsjudgment
documentcreated,demand,Government Lienholder,suit,judgment
documentcreated,demand,Government Lienholder,taxwarrant,NULL
documentcreated,demand,Lienholder,suit,NULL
documentcreated,demand,Lienholder,suit,courtcostsjudgment
documentcreated,demand,Lienholder,suit,judgment
documentcreated,demand,Lienholder,suit,takenothingjudgment
documentcreated,demand,Lienholder,taxwarrant,NULL
documentcreated,demand,No Personal Liability,intervention,NULL
documentcreated,demand,No Personal Liability,suit,NULL
documentcreated,demand,No Personal Liability,suit,courtcostsjudgment
documentcreated,demand,No Personal Liability,suit,judgment
documentcreated,demand,No Personal Liability,suit,takenothingjudgment
documentcreated,demand,Personal Liability,suit,NULL
documentcreated,demand,Personal Liability,suit,courtcostsjudgment
documentcreated,demand,Personal Liability,suit,judgment
documentcreated,demand,Personal Liability,suit,takenothingjudgment
documentcreated,demand,Personal Liability,taxwarrant,NULL
documentcreated,demand,Personal Liability,taxwarrant,judgment
documentcreated,dismissal,,intervention,NULL
documentcreated,dismissal,,intervention,judgment
documentcreated,dismissal,,suit,NULL
documentcreated,dismissal,,suit,courtcostsjudgment
documentcreated,dismissal,,suit,judgment
documentcreated,dismissal,,suit,takenothingjudgment
documentcreated,dismissal,,taxwarrant,NULL
documentcreated,dismissal,,taxwarrant,judgment
documentcreated,dismissalanddissolution,,taxwarrant,NULL
documentcreated,dismissalanddissolution,,taxwarrant,judgment
documentcreated,dismissalforwantofprosecution,,intervention,NULL
documentcreated,dismissalforwantofprosecution,,intervention,judgment
documentcreated,dismissalforwantofprosecution,,suit,NULL
documentcreated,dismissalforwantofprosecution,,suit,courtcostsjudgment
documentcreated,dismissalforwantofprosecution,,suit,judgment
documentcreated,dismissalforwantofprosecution,,taxwarrant,NULL
documentcreated,dismissalwithcosts,,intervention,NULL
documentcreated,dismissalwithcosts,,intervention,judgment
documentcreated,dismissalwithcosts,,suit,NULL
documentcreated,dismissalwithcosts,,suit,courtcostsjudgment
documentcreated,dismissalwithcosts,,suit,judgment
documentcreated,dismissalwithcosts,,suit,takenothingjudgment
documentcreated,dismissalwithcosts,,taxwarrant,NULL
documentcreated,inquiry-presuit,,suit,NULL
documentcreated,inquiry-presuit,,suit,courtcostsjudgment
documentcreated,inquiry-presuit,,suit,judgment
documentcreated,inquiry-suit,,suit,NULL
documentcreated,inquiry-suit,,suit,courtcostsjudgment
documentcreated,inquiry-suit,,suit,judgment
documentcreated,inquiry-suit,,suit,takenothingjudgment
documentcreated,intervention,,intervention,NULL
documentcreated,intervention,,intervention,courtcostsjudgment
documentcreated,intervention,,intervention,judgment
documentcreated,intervention,,intervention,takenothingjudgment
documentcreated,intervention,,suit,NULL
documentcreated,intervention,,suit,courtcostsjudgment
documentcreated,intervention,,suit,judgment
documentcreated,intervention,,suit,takenothingjudgment
documentcreated,lispendens,,intervention,judgment
documentcreated,lispendens,,suit,NULL
documentcreated,lispendens,,suit,courtcostsjudgment
documentcreated,lispendens,,suit,judgment
documentcreated,mild,,intervention,NULL
documentcreated,mild,,suit,NULL
documentcreated,mild,,suit,courtcostsjudgment
documentcreated,mild,,suit,judgment
documentcreated,mild,,suit,takenothingjudgment
documentcreated,mild,,taxwarrant,NULL
documentcreated,mineralapp,,taxwarrant,NULL
documentcreated,mineralapp,,taxwarrant,judgment
documentcreated,mineralappaffidavit,,taxwarrant,NULL
documentcreated,mineralappaffidavit,,taxwarrant,judgment
documentcreated,mineralnoticeorder,,taxwarrant,NULL
documentcreated,mineralnoticeorder,,taxwarrant,judgment
documentcreated,mineralorder,,taxwarrant,NULL
documentcreated,mineralorder,,taxwarrant,judgment
documentcreated,mineral-presuit,,suit,NULL
documentcreated,mineral-presuit,,suit,courtcostsjudgment
documentcreated,mineral-presuit,,suit,judgment
documentcreated,mineral-presuit,,suit,takenothingjudgment
documentcreated,mineral-presuit,,taxwarrant,NULL
documentcreated,mineral-presuit,,taxwarrant,courtcostsjudgment
documentcreated,mineral-presuit,,taxwarrant,judgment
documentcreated,motionappointingattorneyadlitem,,suit,NULL
documentcreated,motionappointingattorneyadlitem,,suit,courtcostsjudgment
documentcreated,motionappointingattorneyadlitem,,suit,judgment
documentcreated,newlienholder,,suit,NULL
documentcreated,newlienholder,,suit,courtcostsjudgment
documentcreated,newlienholder,,suit,judgment
documentcreated,newowner-presuit,,suit,NULL
documentcreated,newowner-presuit,,suit,courtcostsjudgment
documentcreated,newowner-presuit,,suit,judgment
documentcreated,newowner-presuit,,suit,takenothingjudgment
documentcreated,newowner-presuit,,taxwarrant,NULL
documentcreated,newowner-suit,,suit,NULL
documentcreated,newowner-suit,,suit,courtcostsjudgment
documentcreated,newowner-suit,,suit,judgment
documentcreated,newowner-suit,,suit,takenothingjudgment
documentcreated,nonsuit,,intervention,NULL
documentcreated,nonsuit,,intervention,judgment
documentcreated,nonsuit,,suit,NULL
documentcreated,nonsuit,,suit,courtcostsjudgment
documentcreated,nonsuit,,suit,judgment
documentcreated,nonsuit,,suit,takenothingjudgment
documentcreated,nonsuit,,taxwarrant,NULL
documentcreated,noticeoftrial-courtcosts-noamounts,,intervention,judgment
documentcreated,noticeoftrial-courtcosts-noamounts,,suit,NULL
documentcreated,noticeoftrial-courtcosts-noamounts,,suit,courtcostsjudgment
documentcreated,noticeoftrial-courtcosts-noamounts,,suit,judgment
documentcreated,noticeoftrial-courtcosts-withamounts,,intervention,NULL
documentcreated,noticeoftrial-courtcosts-withamounts,,intervention,judgment
documentcreated,noticeoftrial-courtcosts-withamounts,,suit,NULL
documentcreated,noticeoftrial-courtcosts-withamounts,,suit,courtcostsjudgment
documentcreated,noticeoftrial-courtcosts-withamounts,,suit,judgment
documentcreated,noticeoftrial-courtcosts-withamounts,,suit,takenothingjudgment
documentcreated,noticeoftrial-notaxamounts,,intervention,NULL
documentcreated,noticeoftrial-notaxamounts,,intervention,judgment
documentcreated,noticeoftrial-notaxamounts,,suit,NULL
documentcreated,noticeoftrial-notaxamounts,,suit,courtcostsjudgment
documentcreated,noticeoftrial-notaxamounts,,suit,judgment
documentcreated,noticeoftrial-notaxamounts,,suit,takenothingjudgment
documentcreated,noticeoftrial-withtaxamounts,,intervention,NULL
documentcreated,noticeoftrial-withtaxamounts,,intervention,judgment
documentcreated,noticeoftrial-withtaxamounts,,intervention,takenothingjudgment
documentcreated,noticeoftrial-withtaxamounts,,suit,NULL
documentcreated,noticeoftrial-withtaxamounts,,suit,courtcostsjudgment
documentcreated,noticeoftrial-withtaxamounts,,suit,judgment
documentcreated,noticeoftrial-withtaxamounts,,suit,takenothingjudgment
documentcreated,orderappointingattorneyadlitem,,intervention,judgment
documentcreated,orderappointingattorneyadlitem,,suit,NULL
documentcreated,orderappointingattorneyadlitem,,suit,courtcostsjudgment
documentcreated,orderappointingattorneyadlitem,,suit,judgment
documentcreated,orderappointingattorneyadlitem,,suit,takenothingjudgment
documentcreated,orderapprovingadlitemfees,,intervention,judgment
documentcreated,orderapprovingadlitemfees,,suit,NULL
documentcreated,orderapprovingadlitemfees,,suit,courtcostsjudgment
documentcreated,orderapprovingadlitemfees,,suit,judgment
documentcreated,orderapprovingadlitemfees,,suit,takenothingjudgment
documentcreated,orderofsale,,intervention,judgment
documentcreated,orderofsale,,suit,NULL
documentcreated,orderofsale,,suit,courtcostsjudgment
documentcreated,orderofsale,,suit,judgment
documentcreated,partialdismissal,,intervention,NULL
documentcreated,partialdismissal,,intervention,judgment
documentcreated,partialdismissal,,suit,NULL
documentcreated,partialdismissal,,suit,courtcostsjudgment
documentcreated,partialdismissal,,suit,judgment
documentcreated,partialdismissal,,suit,takenothingjudgment
documentcreated,partialdismissal,,taxwarrant,NULL
documentcreated,partialnonsuit,,intervention,NULL
documentcreated,partialnonsuit,,intervention,judgment
documentcreated,partialnonsuit,,suit,NULL
documentcreated,partialnonsuit,,suit,courtcostsjudgment
documentcreated,partialnonsuit,,suit,judgment
documentcreated,partialrelease,,intervention,judgment
documentcreated,partialrelease,,suit,NULL
documentcreated,partialrelease,,suit,courtcostsjudgment
documentcreated,partialrelease,,suit,judgment
documentcreated,payorsell,,intervention,NULL
documentcreated,payorsell,,intervention,judgment
documentcreated,payorsell,,suit,NULL
documentcreated,payorsell,,suit,courtcostsjudgment
documentcreated,payorsell,,suit,judgment
documentcreated,payorset,,intervention,NULL
documentcreated,payorset,,intervention,judgment
documentcreated,payorset,,suit,NULL
documentcreated,payorset,,suit,courtcostsjudgment
documentcreated,payorset,,suit,judgment
documentcreated,perspropapp,,intervention,NULL
documentcreated,perspropapp,,suit,NULL
documentcreated,perspropapp,,taxwarrant,NULL
documentcreated,perspropapp,,taxwarrant,judgment
documentcreated,perspropappaffidavit,,intervention,NULL
documentcreated,perspropappaffidavit,,suit,NULL
documentcreated,perspropappaffidavit,,taxwarrant,NULL
documentcreated,perspropappaffidavit,,taxwarrant,judgment
documentcreated,persproporder,,intervention,NULL
documentcreated,persproporder,,suit,NULL
documentcreated,persproporder,,taxwarrant,NULL
documentcreated,persproporder,,taxwarrant,judgment
documentcreated,persprop-presuit,,suit,NULL
documentcreated,persprop-presuit,,suit,judgment
documentcreated,persprop-presuit,,taxwarrant,NULL
documentcreated,persprop-presuit,,taxwarrant,judgment
documentcreated,persproptaxwarrantnoticeoflevy,,suit,NULL
documentcreated,persproptaxwarrantnoticeoflevy,,taxwarrant,NULL
documentcreated,persproptaxwarrantnoticeofsheriffssale,,suit,NULL
documentcreated,persproptaxwarrantnoticeofsheriffssale,,taxwarrant,NULL
documentcreated,perspropwarrant,,intervention,NULL
documentcreated,perspropwarrant,,suit,NULL
documentcreated,perspropwarrant,,taxwarrant,NULL
documentcreated,perspropwarrant,,taxwarrant,courtcostsjudgment
documentcreated,perspropwarrant,,taxwarrant,judgment
documentcreated,petition,,intervention,NULL
documentcreated,petition,,intervention,judgment
documentcreated,petition,,intervention,takenothingjudgment
documentcreated,petition,,suit,NULL
documentcreated,petition,,suit,courtcostsjudgment
documentcreated,petition,,suit,judgment
documentcreated,petition,,suit,takenothingjudgment
documentcreated,petition,,taxwarrant,NULL
documentcreated,petition,,taxwarrant,judgment
documentcreated,releaseofjudgment,,intervention,judgment
documentcreated,releaseofjudgment,,suit,NULL
documentcreated,releaseofjudgment,,suit,courtcostsjudgment
documentcreated,releaseofjudgment,,suit,judgment
documentcreated,releaseofjudgment,,taxwarrant,NULL
documentcreated,releaseoflispendens,,intervention,judgment
documentcreated,releaseoflispendens,,suit,NULL
documentcreated,releaseoflispendens,,suit,courtcostsjudgment
documentcreated,releaseoflispendens,,suit,judgment
documentcreated,releaseoflispendens,,suit,takenothingjudgment
documentcreated,rule106motionorder,,intervention,judgment
documentcreated,rule106motionorder,,suit,NULL
documentcreated,rule106motionorder,,suit,courtcostsjudgment
documentcreated,rule106motionorder,,suit,judgment
documentcreated,rule106motionorder,,suit,takenothingjudgment
documentcreated,statementofevidence,,intervention,judgment
documentcreated,statementofevidence,,suit,NULL
documentcreated,statementofevidence,,suit,courtcostsjudgment
documentcreated,statementofevidence,,suit,judgment
documentcreated,statementofevidence,,suit,takenothingjudgment
documentcreated,suitjudgment,,intervention,judgment
documentcreated,suitjudgment,,suit,NULL
documentcreated,suitjudgment,,suit,courtcostsjudgment
documentcreated,suitjudgment,,suit,judgment
documentcreated,suitjudgment,,suit,takenothingjudgment
documentcreated,takenothingjudgment,,intervention,takenothingjudgment
documentcreated,takenothingjudgment,,suit,courtcostsjudgment
documentcreated,takenothingjudgment,,suit,judgment
documentcreated,takenothingjudgment,,suit,takenothingjudgment
judgmentreleased,releaseofjudgment,,intervention,judgment
judgmentreleased,releaseofjudgment,,suit,NULL
judgmentreleased,releaseofjudgment,,suit,courtcostsjudgment
judgmentreleased,releaseofjudgment,,suit,judgment
judgmentreleased,releaseofjudgment,,taxwarrant,NULL
judgmentremoved,none,,intervention,NULL
judgmentremoved,none,,intervention,courtcostsjudgment
judgmentremoved,none,,intervention,judgment
judgmentremoved,none,,intervention,takenothingjudgment
judgmentremoved,none,,suit,NULL
judgmentremoved,none,,suit,courtcostsjudgment
judgmentremoved,none,,suit,judgment
judgmentremoved,none,,suit,takenothingjudgment
judgmenttaken,none,,intervention,NULL
judgmenttaken,none,,intervention,courtcostsjudgment
judgmenttaken,none,,intervention,judgment
judgmenttaken,none,,intervention,takenothingjudgment
judgmenttaken,none,,suit,NULL
judgmenttaken,none,,suit,courtcostsjudgment
judgmenttaken,none,,suit,judgment
judgmenttaken,none,,suit,takenothingjudgment
suitfiled,none,,intervention,NULL
suitfiled,none,,intervention,courtcostsjudgment
suitfiled,none,,intervention,judgment
suitfiled,none,,intervention,takenothingjudgment
suitfiled,none,,suit,NULL
suitfiled,none,,suit,courtcostsjudgment
suitfiled,none,,suit,judgment
suitfiled,none,,suit,takenothingjudgment
suitfiled,none,,taxwarrant,NULL
suitfiled,none,,taxwarrant,judgment
suitremoved,none,,intervention,NULL
suitremoved,none,,intervention,judgment
suitremoved,none,,suit,NULL
suitremoved,none,,suit,courtcostsjudgment
suitremoved,none,,suit,judgment
suitremoved,none,,taxwarrant,NULL
suitremoved,none,,taxwarrant,judgment
takenothingjudgmenttaken,none,,intervention,takenothingjudgment
takenothingjudgmenttaken,none,,suit,takenothingjudgment";

		/// <summary>
		/// Aeridy asked for a list of all descriptions we use in Statistics reports.
		/// </summary>
		[Test][Retry(2)]
		[Ignore("Dev only")]
		public void get_all_possible_statistic_descriptions()
		{
			var descriptions = new HashSet<string>();
			foreach (var line in Data.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
			{
				var parts = line.Split(',');
				var caseEventType = SuitCaseEventType.GetFor(parts[0]);
				var documentType = DocumentType.GetFor(parts[1]);
				var letterType = parts[2];
				var suitType = SuitType.GetFor(parts[3]);
				var judgmentType = JudgmentType.GetFor(parts[4]);

				if (caseEventType is null)
				{
					Console.WriteLine("problem with line:  " + line);
				}
// ReSharper disable once PossibleNullReferenceException
// ReSharper disable once AssignNullToNotNullAttribute
				var description = caseEventType.GetCaseEventDescription(documentType, letterType, suitType, judgmentType, true);
				descriptions.Add(description);

// ReSharper disable AssignNullToNotNullAttribute
// ReSharper disable once RedundantArgumentDefaultValue
				description = caseEventType.GetCaseEventDescription(documentType, letterType, suitType, judgmentType, false);
// ReSharper restore AssignNullToNotNullAttribute
				descriptions.Add(description);
			}

			foreach (var description in descriptions.OrderBy(x => x))
			{
				Console.WriteLine(description);
			}
		}
	}
}