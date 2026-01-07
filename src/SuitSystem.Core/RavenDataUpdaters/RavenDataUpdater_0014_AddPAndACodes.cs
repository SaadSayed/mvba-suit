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
	public class RavenDataUpdater_0014_AddPAndACodes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0014_AddPAndACodes(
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
					"L067AD", "L118", "L157AD"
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
				
				session.SaveChanges("initialize p&a codes");
			}

			Console.WriteLine("ends...");
		}

		private static IEnumerable<DataloadMappingCode> GetPaidIndicatorCodes(string jurisdictionKey)
		{
			if (jurisdictionKey == "L067AD")
			{
				yield return new DataloadMappingCode { JurisdictionKey = "L067AD", TheirCode = "H", MatchType = StringMatchType.StartsWith, OurCode = "H" };
				yield return new DataloadMappingCode { JurisdictionKey = "L067AD", TheirCode = "O", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
				yield return new DataloadMappingCode { JurisdictionKey = "L067AD", TheirCode = "D", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
				yield return new DataloadMappingCode { JurisdictionKey = "L067AD", TheirCode = "B", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
			}
			if (jurisdictionKey == "L118")
			{
				yield return new DataloadMappingCode { JurisdictionKey = "L118", TheirCode = "H", MatchType = StringMatchType.StartsWith, OurCode = "H" };
				yield return new DataloadMappingCode { JurisdictionKey = "L118", TheirCode = "O", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
				yield return new DataloadMappingCode { JurisdictionKey = "L118", TheirCode = "D", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
				yield return new DataloadMappingCode { JurisdictionKey = "L118", TheirCode = "B", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
			}
			if (jurisdictionKey == "L157AD")
			{
				yield return new DataloadMappingCode { JurisdictionKey = "L157AD", TheirCode = "H", MatchType = StringMatchType.StartsWith, OurCode = "H" };
				yield return new DataloadMappingCode { JurisdictionKey = "L157AD", TheirCode = "O", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
				yield return new DataloadMappingCode { JurisdictionKey = "L157AD", TheirCode = "D", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
				yield return new DataloadMappingCode { JurisdictionKey = "L157AD", TheirCode = "B", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
			}
		}

		private static IEnumerable<DataloadMappingCode> GetHoldIndicatorCodes(string jurisdictionKey)
		{
			if (jurisdictionKey == "L067AD")
			{
				yield return new DataloadMappingCode { JurisdictionKey = "L067AD", TheirCode = "SPH", MatchType = StringMatchType.StartsWith, OurCode = "R" };
				yield return new DataloadMappingCode { JurisdictionKey = "L067AD", TheirCode = "SPN", MatchType = StringMatchType.StartsWith, OurCode = "R" };
			}			
			if (jurisdictionKey == "L118")
			{
				yield return new DataloadMappingCode { JurisdictionKey = "L118", TheirCode = "SPH", MatchType = StringMatchType.StartsWith, OurCode = "R" };
				yield return new DataloadMappingCode { JurisdictionKey = "L118", TheirCode = "SPN", MatchType = StringMatchType.StartsWith, OurCode = "R" };
			}
			if (jurisdictionKey == "L157AD")
			{
				yield return new DataloadMappingCode { JurisdictionKey = "L157AD", TheirCode = "SPH", MatchType = StringMatchType.StartsWith, OurCode = "R" };
				yield return new DataloadMappingCode { JurisdictionKey = "L157AD", TheirCode = "SPN", MatchType = StringMatchType.StartsWith, OurCode = "R" };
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
where client in ('L067AD', 'L118', 'L157AD') and
lookup_table = 'subJur' and input_value <> 'default'
order by client, input_value
*/

			var list = new[] 
			{
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "00x", OurCode = null, Ignore=true, Comment = "Unknown - drop per John"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "01", OurCode = "000", Comment = "Eastland County"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "01P", OurCode = "BPP", Comment = "County BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "01R", OurCode = "RD", Comment = "Road District"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "10", OurCode = "101", Comment = "CARBON CITY"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "10P", OurCode = "BPP", Comment = "CARBONBPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "11", OurCode = "103", Comment = "City of Cisco"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "11P", OurCode = "BPP", Comment = "City of Cisco BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "12", OurCode = "104", Comment = "City of Eastland"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "12P", OurCode = "BPP", Comment = "City of Eastland BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "13", OurCode = "105", Comment = "City of Gorman"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "13P", OurCode = "BPP", Comment = "City of Gorman BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "14", OurCode = "106", Comment = "City of Ranger"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "14P", OurCode = "BPP", Comment = "City of Ranger BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "15", OurCode = "102", Comment = "RIS STAR CTY"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "15P", OurCode = "BPP", Comment = "RSTAR CTY BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "31", OurCode = "902", Comment = "CISD"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "31P", OurCode = "BPP", Comment = "Cisco ISD BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "32", OurCode = "903", Comment = "Eastland ISD"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "32IS", OurCode = "903", Comment = "Eastland ISD I&S"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "32ISP", OurCode = "BPP", Comment = "Eastland ISD I&S BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "32P", OurCode = "BPP", Comment = "Eastland ISD BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "34", OurCode = "907", Comment = "Ranger ISD"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "34CED", OurCode = "CED", Comment = "Ranger CED"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "34P", OurCode = "BPP", Comment = "Ranger ISD BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "35", OurCode = "908", Comment = "Rising Star ISD"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "35P", OurCode = "BPP", Comment = "Rising Star ISD BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "61", OurCode = "202", Comment = "Ranger College"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "61P", OurCode = "BPP", Comment = "Ranger College BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "62", OurCode = "201", Comment = "Ranger Hospital"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "63", OurCode = "203", Comment = "Cisco College"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "63P", OurCode = "BPP", Comment = "Cisco College BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "64", OurCode = "CHD", Comment = "CISCO H.D."},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "64P", OurCode = "BPP", Comment = "CISCO HD BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "67", OurCode = "EMH", Comment = "EAST MEM HD"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "67P", OurCode = "BPP", Comment = "E MEM HD BPP"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "80xx", OurCode = null, Ignore=true, Comment = "Unknown - drop per John"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "BEER", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "COCOL", OurCode = "FEE", Comment = "added Apr 2018"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "COTHR", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "MHES", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "MISC", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "RBCCT", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "RBCIS", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "RBCOL", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "RBECT", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "RBEIS", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "RBRAI", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "RBRC", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "REF", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "RPECT", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "RPRCT", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "RPRIS", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "TCERT", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "00", OurCode = null, Ignore=true, Comment = "drop per Mtepper"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "01", OurCode = "000", Comment = "County"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "01P", OurCode = "BPP", Comment = "County Late Rendition"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "01R", OurCode = "FML", Comment = "FMLR Road District"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "10", OurCode = "101", Comment = "City of Mertzon"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "10P", OurCode = "BPP", Comment = "City Late Rendition"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "30", OurCode = "902", Comment = "Irion County ISD"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "30IS", OurCode = "902", Comment = "Irion County ISD, I&S portion"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "60", OurCode = "201", Comment = "Irion County Water Conservation District"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "60P", OurCode = "BPP", Comment = "WCID Late Rendition"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "ADFEE", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "COURT", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "PPP", OurCode = "BPP", Comment = "Late Rendition Penalty"},
				new DataloadMappingCode{JurisdictionKey = "L157AD", TheirCode = "CM", OurCode = "101", Comment = "City of Mason"},
				new DataloadMappingCode{JurisdictionKey = "L157AD", TheirCode = "CO", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L157AD", TheirCode = "ME", OurCode = "CED", Comment = "Mason ISD CED"},
				new DataloadMappingCode{JurisdictionKey = "L157AD", TheirCode = "MI", OurCode = "901", Comment = "Mason ISD M&O"},
				new DataloadMappingCode{JurisdictionKey = "L157AD", TheirCode = "MIIS", OurCode = "MIS", Comment = "Mason ISD I&S"},
				new DataloadMappingCode{JurisdictionKey = "L157AD", TheirCode = "PPP", OurCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L157AD", TheirCode = "WD", OurCode = "201", Comment = "Hickory UWCD#1"},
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
where client in ('L067AD', 'L118', 'L157AD') and
lookup_table = 'taxType' and input_value <> 'default'
order by client, input_value
*/
			var list = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "M", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L067AD", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "M", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L118", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L157AD", TheirCode = "M", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L157AD", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L157AD", TheirCode = "R", OurCode = "R"},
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