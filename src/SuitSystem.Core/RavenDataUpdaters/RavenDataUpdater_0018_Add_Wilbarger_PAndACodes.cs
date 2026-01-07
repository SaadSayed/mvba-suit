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
	public class RavenDataUpdater_0018_Add_Wilbarger_PAndACodes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0018_Add_Wilbarger_PAndACodes(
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
					"L244"
				})
				{
					var subjurisdictionCodes = GetSubjurisdictionCodes(jurisdictionKey).ToList();
					var propertyTypeCodes = GetPropertyTypeCodes(jurisdictionKey).ToList();
					var paidIndicatorCodes = GetPaidIndicatorCodes(jurisdictionKey).ToList();
					var holdIndicatorCodes = GetHoldIndicatorCodes(jurisdictionKey).ToList();

					var map = new JurisdictionDataloadMappingCodes
					{
						JurisdictionKey = jurisdictionKey,
						SubjurisdictionMappingCodes = subjurisdictionCodes,
						PropertyTypeMappingCodes = propertyTypeCodes,
						PaidIndicatorCodes = paidIndicatorCodes.ToList(),
						HoldMappingCodes = holdIndicatorCodes.ToList(),
					};

					session.Store(map);
				}
				
				session.SaveChanges("initialize Wilbarger P&A codes");
			}

			Console.WriteLine("ends...");
		}

		private static IEnumerable<DataloadMappingCode> GetPaidIndicatorCodes(string jurisdictionKey)
		{
			if (jurisdictionKey == "L244")
			{
				yield return new DataloadMappingCode { JurisdictionKey = "L244", TheirCode = "H", MatchType = StringMatchType.StartsWith, OurCode = "H" };
				yield return new DataloadMappingCode { JurisdictionKey = "L244", TheirCode = "O", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
				yield return new DataloadMappingCode { JurisdictionKey = "L244", TheirCode = "D", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
				yield return new DataloadMappingCode { JurisdictionKey = "L244", TheirCode = "B", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
			}
		}

		private static IEnumerable<DataloadMappingCode> GetHoldIndicatorCodes(string jurisdictionKey)
		{
			if (jurisdictionKey == "L244")
			{
				yield return new DataloadMappingCode { JurisdictionKey = "L244", TheirCode = "SPH", MatchType = StringMatchType.StartsWith, OurCode = "R" };
				yield return new DataloadMappingCode { JurisdictionKey = "L244", TheirCode = "SPN", MatchType = StringMatchType.StartsWith, OurCode = "R" };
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
where client in ('L244') and
lookup_table = 'subJur' and input_value <> 'default'
order by client, input_value
*/

			var list = new[] 
			{
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "COURT", OurCode = "CRT"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "CV", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "CVIS", OurCode = "101", Comment = "City of Vernon I&S - split out if they become a client?"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "GH", OurCode = "201"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "HI", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "NI", OurCode = "905"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "NIIS", OurCode = "NIS"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "PPP", OurCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "RB", OurCode = "R&B"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "VC", OurCode = "202"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "VC LA", OurCode = "202", Comment = "(I believe this to be Late Ag)"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "VI", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "VI LA", OurCode = "903", Comment = "(I believe this to be Late Ag)"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "VIIS", OurCode = "VIS"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "VIISL", OurCode = "VIS", Comment = "(I believe this to be Late Ag)"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "WC", OurCode = "000"},
			}.ToList();

//			list.AddRange(new []
//			{
//			});

			return list;
		}

		private static IEnumerable<DataloadMappingCode> GetPropertyTypeCodes(string jurisdictionCode)
		{
/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L244') and
lookup_table = 'taxType' and input_value <> 'default'
order by client, input_value
*/
			var list = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "M", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L244", TheirCode = "R", OurCode = "R"},
			}.ToList();

//			list.AddRange(new []
//			{
//			});

			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionCode))
			{
				yield return item;
			}
		}
		public bool CanBeReRun => false;
	}
}