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
	public class RavenDataUpdater_0012_AddAct1Codes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0012_AddAct1Codes(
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
					"L092S3", "L161C2"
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
				
				session.SaveChanges("initialize act1 codes");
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
where client in ('L092S3', 'L161C2') and
lookup_table = 'subJur' and input_value <> 'default'
order by client, input_value
*/

			var list = new[] 
			{
				new DataloadMappingCode{JurisdictionKey = "L092S3", TheirCode = "0360", OurCode = "908"},
				new DataloadMappingCode{JurisdictionKey = "L092S3", TheirCode = "0361", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0011", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0014", OurCode = "923", Comment = "Bosqueville ISD"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0020", OurCode = "921", Comment = "Connally ISD"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0026", OurCode = "924", Comment = "Hallsburg ISD"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0028", OurCode = "906", Comment = "LaVega ISD"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0034", OurCode = "909", Comment = "McGregor ISD"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0036", OurCode = "903", Comment = "Midway ISD"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0048", OurCode = "914", Comment = "Waco ISD"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0056", OurCode = "117", Comment = "City of Bruceville-Eddy (new 4/2019)"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0063", OurCode = "120", Comment = "City of Hallsburg - added 7/2013"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0064", OurCode = "102", Comment = "City of Lacy-Lakeview"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0065", OurCode = "115", Comment = "City of Lorena"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0068", OurCode = "104", Comment = "City of McGregor"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0076", OurCode = "105", Comment = "City of Moody (new 4/2019)"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0080", OurCode = "109", Comment = "City of Waco"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "5001", OurCode = "PI1", Comment = "PID #1"},
			}.ToList();

			list.AddRange(new []
			{
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "0100", OurCode = null, Ignore = true},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "7028", OurCode = null, Ignore = true},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "7036", OurCode = null, Ignore = true},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "7048", OurCode = null, Ignore = true},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "7080", OurCode = null, Ignore = true},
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
where client in ('L092S3', 'L161C2') and
lookup_table = 'taxType' and input_value <> 'default'
order by client, input_value
*/
			var list = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L092S3", TheirCode = "A", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S3", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S3", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L092S3", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L092S3", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "R", OurCode = "R"},
			}.ToList();

			list.AddRange(new []
			{
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "Q", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L161C2", TheirCode = "N", OurCode = "R"},
			});

			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionCode))
			{
				yield return item;
			}
		}
		public bool CanBeReRun => false;
	}
}