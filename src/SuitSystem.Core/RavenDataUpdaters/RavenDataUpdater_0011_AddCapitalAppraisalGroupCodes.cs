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
	public class RavenDataUpdater_0011_AddCapitalAppraisalGroupCodes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0011_AddCapitalAppraisalGroupCodes(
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
					"L019C2", "L100", "L223AD"
				})
				{
					var subjurisdictionCodes = GetSubjurisdictionCodes(jurisdictionKey).ToList();
					var propertyTypeCodes = GetPropertyTypeCodes(jurisdictionKey).ToList();
					var map = new JurisdictionDataloadMappingCodes
					{
						JurisdictionKey = jurisdictionKey,
						SubjurisdictionMappingCodes = subjurisdictionCodes,
						PropertyTypeMappingCodes = propertyTypeCodes
					};

					session.Store(map);

				}
				
				session.SaveChanges("initialize appraisal group codes");
			}

			Console.WriteLine("ends...");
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
where client in ('L019C2', 'L100', 'L223AD') and
lookup_table = 'subJur' and input_value <> 'default'
order by client, input_value
*/

			var list = new[] 
			{
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "01B", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "01B1", OurCode = "000", Comment = "TIRZ County"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "01B2", OurCode = "000", Comment = "TIRZ County"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "01B3", OurCode = "000", Comment = "TIRZ County"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "01C1", OurCode = "000", Comment = "CETRZ1"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02B", OurCode = "105"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02D", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02H", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02I", OurCode = "110"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02L", OurCode = "108"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02M", OurCode = "103"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02N", OurCode = "104"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02N1", OurCode = "104", Comment = "TIRZ Nash"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02R", OurCode = "RED"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02T", OurCode = "107"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02T1", OurCode = "107", Comment = "TIRZ Texarkana"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02T2", OurCode = "107", Comment = "TIRZ Texarkana"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "02W", OurCode = "106"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03A", OurCode = "910"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03B", OurCode = "905"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03D", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03E", OurCode = "914"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03H", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03I", OurCode = "911"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03L", OurCode = "908"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03M", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03P", OurCode = "912"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03R", OurCode = "906"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03S", OurCode = "909"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03T", OurCode = "907"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "03U", OurCode = "913"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "04C", OurCode = "201", Comment = "Texarkana College (was Texarkana Community College)"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "04C5", OurCode = "EC5", Comment = "C5 Emergency Dist - new in 2016"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "04L", OurCode = "WCL"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "04P", OurCode = "EPG", Comment = "PG Emer Dist#3"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "04R", OurCode = "RFD", Comment = "Bowie Emergency Dist#1 (was Bowie Co RFD16)"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "11B", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "21B", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "1T", OurCode = "SOT"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "CH", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "EB", OurCode = "WED"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "EK", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "EL", OurCode = "LED"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "ES", OurCode = "SED"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "F1", OurCode = "EM2"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "F1F", OurCode = "201"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "F2", OurCode = "202"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "F3", OurCode = "EM3"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "F3F", OurCode = "203"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "F4", OurCode = "204"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "F5", OurCode = "EM5"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "F5F", OurCode = "205"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "F6", OurCode = "EM1"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "ML", OurCode = "20L"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "R1", OurCode = "RD1"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "R2", OurCode = "RD2"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "R3", OurCode = "RD3"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "R5", OurCode = "RD5"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "RA", OurCode = "R3A"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "SB", OurCode = "908"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "SBWW", OurCode = "WWW", Comment = "West Hardin CCISD Waste Water"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "SH", OurCode = "905"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "SK", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "SL", OurCode = "907"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "SS", OurCode = "904"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "TI", OurCode = "103"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "TK", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "TR", OurCode = "104"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "TS", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "WH", OurCode = "20H"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "01T", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "01TT", OurCode = "000TIF"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "02B", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "02BT", OurCode = "102TIF"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "02M", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "02W", OurCode = "CWL"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "03B", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "03BT", OurCode = "901TIF"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "03M", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "03U", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "03W", OurCode = "934"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "03X", OurCode = "904"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "04W", OurCode = "WCD"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "04WT", OurCode = "WCDTIF"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "05H", OurCode = "201"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "05HT", OurCode = "201TIF"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "06B", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "06M", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "06U", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "06W", OurCode = "CED"},
			}.ToList();

			foreach (var item in list.ToList().Where(x => x.OurCode?.EndsWith("TIF") ?? false))
			{
				list.Remove(item);
			}

			list.AddRange(new []
			{
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "01TT", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "02BT", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "05HT", OurCode = "201"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "03BT", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "04WT", OurCode = "WCD"},
			});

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
where client in ('L019C2', 'L100', 'L223AD') and
lookup_table = 'taxType' and input_value <> 'default'
order by client, input_value
*/
			var list = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "A", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "E", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "M", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "MINR", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "PERS", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "REAL", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "INDS", OurCode = "X", Comment = "Industrial Property"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "MINR", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "PERS", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L100", TheirCode = "REAL", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "INDS", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "MINR", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "PERS", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L223AD", TheirCode = "REAL", OurCode = "R"},
			}.ToList();

			// added from diffs
			list.AddRange(new []
			{
				new DataloadMappingCode{JurisdictionKey = "L019C2", TheirCode = "INDS", OurCode = "R"}
			});

			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionCode))
			{
				yield return item;
			}
		}
		public bool CanBeReRun => false;
	}
}