using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.RavenDataUpdaters
{
	[UsedImplicitly]
	public class RavenDataUpdater_0015_AddNetDataCodes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0015_AddNetDataCodes(
			IRavenDbRepository ravenDbRepository)
		{
			_ravenDbRepository = ravenDbRepository;
		}

		public void Update()
		{
			Console.WriteLine(GetType().Name+" starts...");

			using (var session = _ravenDbRepository.OpenSessionForUpdate)
			{
				foreach (var jurisdictionKey in new[]
				{
					"L037","L107"
				})
				{
					var subjurisdictionCodes = GetSubjurisdictionCodes(jurisdictionKey).ToList();
					var propertyTypeCodes = GetPropertyTypeCodes(jurisdictionKey).ToList();
					var paidIndicatorCodes = GetPaidIndicatorCodes().ToList();
					var holdIndicatorCodes = GetHoldIndicatorCodes(jurisdictionKey).ToList();
					var commentCodes = GetCommentCodes(jurisdictionKey).ToList();

					var map = new JurisdictionDataloadMappingCodes
					{
						JurisdictionKey = jurisdictionKey,
						SubjurisdictionMappingCodes = subjurisdictionCodes,
						PropertyTypeMappingCodes = propertyTypeCodes,
						PaidIndicatorCodes = paidIndicatorCodes,
						HoldMappingCodes = holdIndicatorCodes,
						CommentMappingCodes = commentCodes
					};

					session.Store(map);

				}
				
				session.SaveChanges("initialize net data codes");
			}

			Console.WriteLine("ends...");
		}

		private static IEnumerable<DataloadMappingCode> GetPaidIndicatorCodes()
		{
//			if (jurisdictionKey == "L067AD")
//			{
//				yield return new DataloadMappingCode { JurisdictionKey = "L067AD", TheirCode = "H", MatchType = StringMatchType.StartsWith, OurCode = "H" };
//				yield return new DataloadMappingCode { JurisdictionKey = "L067AD", TheirCode = "O", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
//				yield return new DataloadMappingCode { JurisdictionKey = "L067AD", TheirCode = "D", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
//				yield return new DataloadMappingCode { JurisdictionKey = "L067AD", TheirCode = "B", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
//			}
yield break;
		}

		private static IEnumerable<DataloadMappingCode> GetHoldIndicatorCodes(string jurisdictionCode)
		{
			/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L037', 'L107') and
lookup_table = 'subJur' and input_value <> 'default'
order by client, input_value
*/
			var list = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "COUN", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "IS", OurCode = "I&S", Comment = "Interest & Sinking"},
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "LTRD", OurCode = "LAT", Comment = "Lateral Roads"},
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "OTHR", OurCode = "OTH", Comment = "Other"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "03", OurCode = "CE5"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "10", OurCode = "105"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "14", OurCode = "107"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "16", OurCode = "106"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "18", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "28", OurCode = "CTL"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "29", OurCode = "104"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "38", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "46", OurCode = "908"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "52", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "65", OurCode = "HFD"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "70", OurCode = "AMW"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "71", OurCode = "LVD"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "86", OurCode = "110"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "AC", OurCode = "105"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "AMW", OurCode = "AMW"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "AT", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "AW", OurCode = "AMW"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "BC", OurCode = "101", Comment = "City of Brownsboro"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "BCED", OurCode = "BRD", Comment = "Brownsboro ISD CED"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "BR", OurCode = "902", Comment = "Brownsboro ISD (not MVBA client)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "BRIS", OurCode = "902", Comment = "Brownsboro ISD I&S"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "BRMO", OurCode = "902", Comment = "Brownsboro ISD M&O"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CA", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CC", OurCode = "CCC", Comment = "Caney City"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CH", OurCode = "107"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CL", OurCode = "CE3"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CM", OurCode = "MLD"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CNT", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CR", OurCode = "904"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CU", OurCode = "CE2"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "EC", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "EO", OurCode = "106"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES10", OurCode = "E10", Comment = "Emergency Svcs Dist 10 (new 2017)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES11", OurCode = "E11", Comment = "Emergency Svcs Dist 11 (new 2017)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES4", OurCode = "ES4"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES5", OurCode = "ES5"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES6", OurCode = "ES6", Comment = "Emergency Services Dist 6"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES7", OurCode = "ES7", Comment = "Emergency Services District #7"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "EU", OurCode = "EUS", Comment = "Eustace ISD (do not represent)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "FC", OurCode = "CFR", Comment = "City of Frankston (new in 2018)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "FMF", OurCode = "FM"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "FR", OurCode = "FR", Comment = "Frankson ISD (do not represent)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "GB", OurCode = "110"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "GBC", OurCode = "110"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LAP", OurCode = "910"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LC", OurCode = "112"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LCC", OurCode = "112"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LE", OurCode = "LVD"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LF", OurCode = "LF"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LP", OurCode = "910"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LV", OurCode = "LVM", Comment = "Lake View Management District"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "M2", OurCode = "CE2"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "MF", OurCode = "103"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ML", OurCode = "906"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "MU", OurCode = "908"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "PF", OurCode = "PFD"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "PS", OurCode = "CPS"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "RD", OurCode = "RBG"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "RD&", OurCode = "RBG"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ROA", OurCode = "RD"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ROW", OurCode = "ROW"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "SCH", OurCode = "SCH"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "SH", OurCode = "108", Comment = "Star Harbor (do not represent)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "STA", OurCode = "SOT"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "TD", OurCode = "104"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "TF", OurCode = "HFD"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "TO", OurCode = "CTL"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "TR", OurCode = "907"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "TVC", OurCode = "201"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "XED", OurCode = "CE4"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "XRD", OurCode = "904"},
			}.ToList();

			
			list.AddRange(new []
			{
				new DataloadMappingCode { JurisdictionKey = jurisdictionCode, TheirCode = "0", OurCode = null, Ignore = true },
				new DataloadMappingCode { JurisdictionKey = jurisdictionCode, TheirCode = "D", OurCode = "O" },
			});

			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionCode))
			{
				yield return item;
			}

		}

		private static IEnumerable<DataloadMappingCode> GetSubjurisdictionCodes(string jurisdictionCode)
		{
			return GetSubjurisdictionCodes().Where(x => x.JurisdictionKey == jurisdictionCode);
		}

		private static IEnumerable<DataloadMappingCode> GetSubjurisdictionCodes()
		{
/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L037', 'L107') and
lookup_table = 'subJur' and input_value <> 'default'
order by client, input_value
*/

			var list = new[] 
			{
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "COUN", OurCode = "000", OurOtherCode = "BPC"},
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "IS", OurCode = "I&S", OurOtherCode = "BPI", Comment = "Interest & Sinking"},
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "LTRD", OurCode = "LAT", OurOtherCode = "BPR", Comment = "Lateral Roads"},
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "OTHR", OurCode = "OTH", OurOtherCode = "BPO", Comment = "Other"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "03", OurCode = "CE5", OurOtherCode = "BPX"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "10", OurCode = "105", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "14", OurCode = "107", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "16", OurCode = "106", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "18", OurCode = "102", OurOtherCode = "BPX"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "28", OurCode = "CTL", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "29", OurCode = "104", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "38", OurCode = "901", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "46", OurCode = "908", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "52", OurCode = "CED", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "65", OurCode = "HFD", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "70", OurCode = "AMW", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "71", OurCode = "LVD", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "86", OurCode = "110", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "AC", OurCode = "105", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "AMW", OurCode = "AMW", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "AT", OurCode = "901", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "AW", OurCode = "AMW", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "BC", OurCode = "101", OurOtherCode = "BPP", Comment = "City of Brownsboro"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "BCED", OurCode = "BRD", OurOtherCode = "BPX", Comment = "Brownsboro ISD CED"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "BR", OurCode = "902", OurOtherCode = "BPX", Comment = "Brownsboro ISD (not MVBA client)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "BRIS", OurCode = "902", OurOtherCode = "BPX", Comment = "Brownsboro ISD I&S"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "BRMO", OurCode = "902", OurOtherCode = "BPX", Comment = "Brownsboro ISD M&O"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CA", OurCode = "CED", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CC", OurCode = "CCC", OurOtherCode = "BPP", Comment = "Caney City"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CH", OurCode = "107", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CL", OurCode = "CE3", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CM", OurCode = "MLD", OurOtherCode = "BPX"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CNT", OurCode = "000", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CR", OurCode = "904", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "CU", OurCode = "CE2", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "EC", OurCode = "102", OurOtherCode = "BPX"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "EO", OurCode = "106", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES10", OurCode = "E10", OurOtherCode = "BPP", Comment = "Emergency Svcs Dist 10 (new 2017)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES11", OurCode = "E11", OurOtherCode = "BPP", Comment = "Emergency Svcs Dist 11 (new 2017)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES4", OurCode = "ES4", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES5", OurCode = "ES5", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES6", OurCode = "ES6", OurOtherCode = "BPP", Comment = "Emergency Services Dist 6"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ES7", OurCode = "ES7", OurOtherCode = "BPP", Comment = "Emergency Services District #7"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "EU", OurCode = "EUS", OurOtherCode = "BPX", Comment = "Eustace ISD (do not represent)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "FC", OurCode = "CFR", OurOtherCode = "BPP", Comment = "City of Frankston (new in 2018)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "FMF", OurCode = "FM", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "FR", OurCode = "FR", OurOtherCode = "BPX", Comment = "Frankson ISD (do not represent)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "GB", OurCode = "110", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "GBC", OurCode = "110", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LAP", OurCode = "910", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LC", OurCode = "112", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LCC", OurCode = "112", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LE", OurCode = "LVD", OurOtherCode = "RD"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LF", OurCode = "LF", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LP", OurCode = "910", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "LV", OurCode = "LVM", OurOtherCode = "BPP", Comment = "Lake View Management District"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "M2", OurCode = "CE2", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "MF", OurCode = "103", OurOtherCode = "BPX"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ML", OurCode = "906", OurOtherCode = "BPX"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "MU", OurCode = "908", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "PF", OurCode = "PFD", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "PS", OurCode = "CPS", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "RD", OurCode = "RBG", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "RD&", OurCode = "RBG", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ROA", OurCode = "RD", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "ROW", OurCode = "ROW", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "SCH", OurCode = "SCH", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "SH", OurCode = "108", OurOtherCode = "BPX", Comment = "Star Harbor (do not represent)"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "STA", OurCode = "SOT", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "TD", OurCode = "104", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "TF", OurCode = "HFD", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "TO", OurCode = "CTL", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "TR", OurCode = "907", OurOtherCode = "BPX"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "TVC", OurCode = "201", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "XED", OurCode = "CE4", OurOtherCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "XRD", OurCode = "904", OurOtherCode = "BPP"},
			}.ToList();

//			list.AddRange(new []
//			{
//			});

			return list;
		}

		private static IEnumerable<DataloadMappingCode> GetPropertyTypeCodes(string jurisdictionCode)
		{
			var list = new List<DataloadMappingCode>();

			list.AddRange(new []
			{
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "M", OurCode = "O", Comment = "Oil"},
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "P", OurCode = "P", Comment = "Personal"},
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "R", OurCode = "R", Comment = "Real"},

				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "G", OurCode = "O", Comment = "Oil"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "M", OurCode = "O", Comment = "Oil"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "N", OurCode = "O", Comment = "Oil"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "O", OurCode = "O", Comment = "Oil"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "B", OurCode = "P", Comment = "Personal"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "E", OurCode = "P", Comment = "Personal"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "I", OurCode = "P", Comment = "Personal"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "P", OurCode = "P", Comment = "Personal"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "C", OurCode = "R", Comment = "Real"},
				new DataloadMappingCode{JurisdictionKey = "L107", TheirCode = "R", OurCode = "R", Comment = "Real"},
			});

			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionCode))
			{
				yield return item;
			}
		}

		private static IEnumerable<DataloadMappingCode> GetCommentCodes(string jurisdictionCode)
		{
/*
 select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L037', 'L107') and
lookup_table = 'commentMisc' and input_value <> 'default'
order by client, input_value
*/
			var list = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L037", TheirCode = "L", OurCode = "MOBILE HOME LIEN", Comment = "Cherokee County/NetData"},
			}.ToList();

			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionCode))
			{
				yield return item;
			}
		}
		public bool CanBeReRun => false;
	}
}