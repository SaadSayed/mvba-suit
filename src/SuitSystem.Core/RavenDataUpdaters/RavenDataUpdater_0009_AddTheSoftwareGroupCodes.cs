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
	public class RavenDataUpdater_0009_AddTheSoftwareGroupCodes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0009_AddTheSoftwareGroupCodes(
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
					"L001", "L011", "L093AD", "L094", "L105", "L121", "L147AD", "L147C2", "L147S1", "L163", "L246"
				})
				{
					var subjurisdictionCodes = GetSubjurisdictionCodes(jurisdictionKey).ToList();
					var commentCodes = GetCommentCodes(jurisdictionKey).ToList();
					var holdCodes = GetHoldCodes(jurisdictionKey).ToList();
					var propertyTypeCodes = GetPropertyTypeCodes(jurisdictionKey).ToList();
					var bankruptcyMappingCodes = GetBankruptcyCodes(jurisdictionKey).ToList();
					var causeCodes = GetCauseCodes(jurisdictionKey).ToList();
					var paidIndicatorCodes = GetPaidIndicatorCodes(jurisdictionKey).ToList();
					var map = new JurisdictionDataloadMappingCodes
					{
						JurisdictionKey = jurisdictionKey,
						SubjurisdictionMappingCodes = subjurisdictionCodes,
						CommentMappingCodes = commentCodes,
						HoldMappingCodes = holdCodes,
						PropertyTypeMappingCodes = propertyTypeCodes,
						BankruptcyMappingCodes = bankruptcyMappingCodes,
						CauseMappingCodes = causeCodes,
						PaidIndicatorCodes = paidIndicatorCodes
					};

					session.Store(map);

				}
				
				session.SaveChanges("initialize software group codes");
			}

			Console.WriteLine("ends...");
		}

		private static IEnumerable<DataloadMappingCode> GetCauseCodes(string jurisdictionCode)
		{
/* 
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L001', 'L011', 'L093AD', 'L094', 'L105', 'L121', 'L147AD', 'L147C2', 'L147S1', 'L163', 'L246') and
lookup_table = 'causeNo' and input_value <> 'default'
order by client, input_value
*/
			var list = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "JUD", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "JUD/C", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "JUD/H", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "JUDGM", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "JUD-M", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SF", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SF/CC", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SF/HC", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SF/MH", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SF-CC", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SF-HC", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SFMVB", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SFPOA", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SF", OurCode = "SUIT", Comment = "Grimes CAD/TSG"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SF20", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SFJ20", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SFJSM", OurCode = "SUIT/JSM"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SFSMA", OurCode = "SUIT/SMA"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "JUDGE", OurCode = "JUDGMENT"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "SF", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "AJ", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "APPLA", OurCode = "Tax Warrant"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "J", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "JDG", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SF", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SFJ", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "SF", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "SF20", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "SF-WA", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "SJ", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SCD-S", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF &", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF&JU", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF&SF", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF&UN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF,BA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF.06", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF.07", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF.1", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF.1-", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF.M", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF.UN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF-BA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF-BN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF-CO", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF-IA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF-IN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF-UN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF-WA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SCD-S", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF &", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF&JU", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF&SF", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF&UN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF,BA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF.06", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF.07", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF.1", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF.1-", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF.M", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF.UN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF-BA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF-BN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF-CO", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF-IA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF-IN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF-UN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF-WA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SCD-S", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF &", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF&JU", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF&SF", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF&UN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF,BA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF.06", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF.07", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF.1", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF.1-", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF.M", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF.UN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF-BA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF-BN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF-CO", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF-IA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF-IN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF-UN", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF-WA", OurCode = "SUIT FILED"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "JUDGM", OurCode = "JUDGMENT"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SF", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SFBEX", OurCode = "SUIT BEXAR"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "J", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SF", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SF/CL", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SF/DE", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SF/DF", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SF/FC", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SF/NS", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SF_BP", OurCode = "SUIT"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SFJ", OurCode = "SUIT"},
			}.ToList();

			
			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionCode))
			{
				yield return item;
			}
		}


		private static IEnumerable<DataloadMappingCode> GetBankruptcyCodes(string jurisdictionCode)
		{
/* 
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L001', 'L011', 'L093AD', 'L094', 'L105', 'L121', 'L147AD', 'L147C2', 'L147S1', 'L163', 'L246') and
lookup_table = 'bankruptcyNo' and input_value <> 'default'
order by client, input_value
*/
			var list = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "BNK", OurCode = "BANKRUPTCY", Comment = "Bastrop County/TSG"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "BNK/M", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "BNK", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "BANKR", OurCode = "BANKRUPTCY", Comment = "Hays County/TSG"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "BR", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "BR-MV", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "B", OurCode = "BANKRUPTCY", Comment = "Jasper County (JISD/EISD)/TSG"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "BANK", OurCode = "BANKRUPTCY", Comment = "Mexia ISD/TSG"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "BANK-", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "BANK.", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "REF-B", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF,BA", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "BANK", OurCode = "BANKRUPTCY", Comment = "City of Groesbeck/TSG"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "BANK-", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "BANK.", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "REF-B", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF,BA", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "BANK", OurCode = "BANKRUPTCY", Comment = "Groesbeck ISD/TSG"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "BANK-", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "BANK.", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "REF-B", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF,BA", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "BKRUP", OurCode = "BANKRUPTCY"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "BANKR", OurCode = "BANKRUPTCY", Comment = "Williamson County/TSG"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "BRPT", OurCode = "BANKRUPTCY"},
			}.ToList();

			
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
where client in ('L001', 'L011', 'L093AD', 'L094', 'L105', 'L121', 'L147AD', 'L147C2', 'L147S1', 'L163', 'L246') and
lookup_table = 'subJur' and input_value <> 'default'
order by client, input_value
*/

			var list = new[] 
			{
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "C01", OurCode = "101", Comment = "City of Elkhart (non-client) = 101"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "C02", OurCode = "102", Comment = "City of Frankston"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "C03", OurCode = "103", Comment = "City of Palestine"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "CED5", OurCode = "CE2", Comment = "Neches ISD CED"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "CED6", OurCode = "CED", Comment = "Palestine ISD CED"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "CED7", OurCode = "CE4", Comment = "Slocum ISD CED (non-client) = CE4"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "CED8", OurCode = "CE3", Comment = "Westwood ISD CED"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "G01", OurCode = "000", Comment = "County"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "JC4", OurCode = "201", Comment = "TVCC Frankston"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "JC6", OurCode = "201", Comment = "TVCC Palestine"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "JC9", OurCode = "201", Comment = "TVCC LaPoynor"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "PD1", OurCode = "PKB", Comment = "Park Bond"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "RD1", OurCode = "SPC", Comment = "Road"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "S02", OurCode = "902", Comment = "Cayuga ISD (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "S03", OurCode = "903", Comment = "Elkhart ISD (non-client) = 903"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "S04", OurCode = "904", Comment = "Frankston ISD (non-client) = 904"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "S05", OurCode = "906", Comment = "Neches ISD"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "S06", OurCode = "907", Comment = "Palestine ISD"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "S07", OurCode = "909", Comment = "Slocum ISD (non-client) = 909"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "S08", OurCode = "908", Comment = "Westwood ISD"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "ACC", OurCode = "ACC", Comment = "Austin Community College"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "ACCL", OurCode = "ACC", Comment = "Austin Community College - Lee County"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "BTCES", OurCode = "BT1"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "BVMUD", OurCode = "BVM", Comment = "West Bastrop Village MUD"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "C01", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "C01T", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "C03", OurCode = "103"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "C04", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "E01", OurCode = "ED2"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "E02", OurCode = "ED5"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "E03", OurCode = "ED4"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "E04", OurCode = "ED1"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "ESD1", OurCode = "EM1"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "ESD1D", OurCode = "E1D", Comment = "Emergency Services District 1 Defined"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "ESD2", OurCode = "EM2"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "G01", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "MUD1", OurCode = "MD1", Comment = "Bastrop Co MUD#1(Colovista - added 2017)"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "MUD1A", OurCode = "M1A", Comment = "The Colony MUD1A"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "MUD1D", OurCode = "M1D", Comment = "The Colony MUD1D"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "MUD1E", OurCode = "M1E"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "MUD1F", OurCode = "M1F"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "PHCC", OurCode = "PID"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "PHCCF", OurCode = "PCF"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "PHCMF", OurCode = "PMF"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "PHCSF", OurCode = "PSF", Comment = "Hunter's Xing, Single Family PID"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "PIDHC", OurCode = "PID"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "RD1", OurCode = "RD1"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "RD3", OurCode = "RD3"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "S01", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "S01L", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "S01T", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "S02", OurCode = "905"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "S03", OurCode = "904"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "S03F", OurCode = "904"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "S04", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "TCESD", OurCode = "BT1"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "TESDT", OurCode = "BT1"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "WC3", OurCode = "WC3"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "WC3D", OurCode = "WC3"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "CAN", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "CBE", OurCode = "103"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "CIO", OurCode = "104", Comment = "City of Iola"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "CNA", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "EAS", OurCode = "EDA"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "EIO", OurCode = "EDI"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "ENA", OurCode = "EDN"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "ERI", OurCode = "EDR"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "FDI", OurCode = "FDI"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "GGR", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SAS", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SIO", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SMA", OurCode = "SMA"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SNA", OurCode = "904"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SRI", OurCode = "905"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "CCI", OurCode = "104"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "CMA", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "CNB", OurCode = "1NB", Comment = "City of New Braunfels in Guad Co"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "CSA", OurCode = "106", Comment = "City of Santa Clara"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "CSC", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "CSCX", OurCode = "SCX"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "CSE", OurCode = "120"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "CSG", OurCode = "103"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "CSGX", OurCode = "SGX"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "EMA", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "ENA", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "ESC", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "ESG", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "GGU", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "MUD1", OurCode = "MU1"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "MUD2", OurCode = "MUD"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "NBS", OurCode = "9NB", Comment = "New Braunfels ISD in Guad Co"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD1", OurCode = "RD1"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD10", OurCode = "R10"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD11", OurCode = "R11"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD12", OurCode = "R12"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD13", OurCode = "R13"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD14", OurCode = "R14"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD15", OurCode = "R15", Comment = "RD15"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD16", OurCode = "R16", Comment = "RD16 Vista Verde"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD18", OurCode = "R18", Comment = "RD18 Meadow View Estates"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD19", OurCode = "R19", Comment = "RD19 Oasis at Lake Dunlap"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD2", OurCode = "RD2"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD3", OurCode = "RD3"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD4", OurCode = "RD4"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD5", OurCode = "RD5"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD6", OurCode = "RD6"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD7", OurCode = "RD7"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RD9", OurCode = "RD9"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RLT", OurCode = "RLT"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "SCO", OurCode = "9CO", Comment = "Comal ISD in Guad Co"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "SCS", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "SMA", OurCode = "904"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "SMS", OurCode = "9SM", Comment = "San Marcos ISD in Guad Co"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "SNA", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "SSCX", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "SSG", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "SSMX", OurCode = "9SM", Comment = "San Marcos ISD in Guad Co"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "TEX", OurCode = "SOT"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "WYC", OurCode = "WYC"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "ACCD", OurCode = "ACC", Comment = "Austin Community College"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "ACCD-", OurCode = "ACC", Comment = "Austin Community College outside Hays"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "BCPID", OurCode = "BCP", Comment = "Bear Creek PID"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CBASI", OurCode = "CBI"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CBC", OurCode = "107", Comment = "Village of Bear Creek"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CBU", OurCode = "101", Comment = "City of Budy"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CDS", OurCode = "110", Comment = "City of Dripping Springs"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CHA", OurCode = "105", Comment = "City of Hays"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CKY", OurCode = "102", Comment = "City of Kyle"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CMC", OurCode = "106", Comment = "City of Mountain City"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CNI", OurCode = "CNI", Comment = "City of Niederwald"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CSM", OurCode = "103", Comment = "City of San Marcos in Hays County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CSM-C", OurCode = "103", Comment = "City of San Marcos in Caldwell County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CSM-G", OurCode = "103", Comment = "City of San Marcos in Guadalupe County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CUH", OurCode = "UHL", Comment = "City of Uhland"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CWC", OurCode = "CWC", Comment = "City of Woodcreek"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "DDM", OurCode = "DDM", Comment = "Driftwood Economic Dev MMD"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "DHA1", OurCode = "DHA", Comment = "Hays Co Dev Dist No 1"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "ECH", OurCode = "ECH", Comment = "Caldwell Hays ESD#1"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "EH2", OurCode = "ED1", Comment = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "EH3", OurCode = "ED2", Comment = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "EH4", OurCode = "ED4", Comment = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "EH8", OurCode = "ED3", Comment = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "EHA", OurCode = "ED9", Comment = "Hays County ESD #9"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "ENE", OurCode = "202", Comment = "Northeast Hays County ESD#2"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "ENO", OurCode = "201"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "ENR", OurCode = "200"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "EWI", OurCode = "203", Comment = "Wimberley Hays County ESD#7"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "FHA", OurCode = "205", Comment = "Hays County ESD#5"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "FNE", OurCode = "NEF", Comment = "Hays County ESD#8"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "FNW", OurCode = "NWF", Comment = "Hays County ESD#6"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "FSO", OurCode = "204", Comment = "South Hays ESD#3"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "FWI", OurCode = "WRF", Comment = "Wimberley Fire Hays County ESD#4"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "GHA", OurCode = "000", Comment = "Hays County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "HU1", OurCode = "HU1", Comment = "Hays County WCID #1"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "MCRW", OurCode = "CRW", Comment = "Crosswinds MUD"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "MHC4", OurCode = "MD4", Comment = "Hays County MUD #4"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "MHC5", OurCode = "HC5", Comment = "Hays Co MUD#5"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "MHDW", OurCode = "MHD", Comment = "Headwaters MUD - new in 2016"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "MNH1", OurCode = "NH1", Comment = "North Hays Co MUD#1"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "MNH2", OurCode = "NH2", Comment = "North Hays County MUD# 2"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "MSF1", OurCode = "SF1", Comment = "Sunfield MUD#1"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "MSF2", OurCode = "SF2", Comment = "Sunfield MUD#2"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "MSF3", OurCode = "SF3", Comment = "Sunfield MUD#3"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "MSF4", OurCode = "SF4", Comment = "Sunfield MUD#4"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "MSH", OurCode = "MSH", Comment = "Springhollow MUD"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "PCC", OurCode = "PCW", Comment = "Plum Creek Conservation"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "RBR", OurCode = "BRD"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "RPT", OurCode = "PRD"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "RSL", OurCode = "SRD"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "RSP", OurCode = "RD", Comment = "Special Road (Over 65 & Homestead)"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SABB", OurCode = "BBR", Comment = "Special Assessment Boulder Bluff"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SAIND", OurCode = "ICR", Comment = "Indian Creek Special Road (new 2012)"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SAKUY", OurCode = "KUY", Comment = "Special Assessment Kuykendall"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SAMYS", OurCode = "MYS", Comment = "Mystic Creek Special Road"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SAOWL", OurCode = "OWL", Comment = "Special Road Assessment (do not represent)"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SAPP", OurCode = "PPR", Comment = "Piedras Pass Special Road (new 2012)"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SDS", OurCode = "904", Comment = "Dripping Springs ISD"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SDSSI", OurCode = "DSI", Comment = "Dripping Springs ISD Special Inventory"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SDS-T", OurCode = "904", Comment = "Dripping Springs ISD in Travis County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SHA", OurCode = "906", Comment = "Hays CISD in Hays County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SHA-C", OurCode = "906", Comment = "Hays ISD in Caldwell County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SHA-T", OurCode = "906", Comment = "Hays ISD in Travis County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SSM", OurCode = "902", Comment = "San Marcos CISD in Hays County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SSM-C", OurCode = "902", Comment = "San Marcos CISD in Caldwell County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SSM-G", OurCode = "902", Comment = "San Marcos CISD in Guadalupe County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SWI", OurCode = "905", Comment = "Wimberley ISD in Hays County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SWI-C", OurCode = "905", Comment = "Wimberley ISD in Comal County"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "TEX", OurCode = "SOT", Comment = "State of Texas"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WEU", OurCode = "EWD"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WGH2", OurCode = "GH2", Comment = "Greenhawe WCID2"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WHC2", OurCode = "WD2", Comment = "Hays County WCID#2"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WPC", OurCode = "WPC", Comment = "Plum Creek Groundwater"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WRR", OurCode = "WRR", Comment = "Reunion Ranch WCID"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WSB", OurCode = "WSB", Comment = "South Buda WCID#1"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WUS", OurCode = "SMW"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "YCI", OurCode = "YCW", Comment = "York Creek Improvement"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "121", OurCode = null, Ignore=true, Comment = "Jasper County - 000 (changing to null to omit from MVBA file)"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "B", OurCode = null, Ignore=true, Comment = "Buna ISD - 903"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "BR", OurCode = null, Ignore=true, Comment = "Brookeland ISD - 902"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "CJ", OurCode = null, Ignore=true, Comment = "City of Jasper - 101"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "CK", OurCode = null, Ignore=true, Comment = "City of Kirbyville - 102"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "E", OurCode = "906", Comment = "Evadale ISD"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "EWD", OurCode = null, Ignore=true, Comment = "Evadale WCID1 - EWD"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "J", OurCode = "904", Comment = "Jasper ISD"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "K", OurCode = null, Ignore=true, Comment = "Kirbyville ISD - 905"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "M", OurCode = null, Ignore=true, Comment = "Rayburn Country MUD - RCM"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "MUDSB", OurCode = null, Ignore=true, Comment = "Rayburn MUD Water (actual incoming MUDSB01) - RMW"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "MUDSB02", OurCode = null, Ignore=true, Comment = "Rayburn MUD Water/Sewer - RMS"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "RDB", OurCode = null, Ignore=true, Comment = "Road and Bridge - R&B"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "S1X", OurCode = null, Ignore=true, Comment = "Jasper Hospital District - JHD"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "S31", OurCode = null, Ignore=true, Comment = "Buna EMS#1 - EM1"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "S32", OurCode = null, Ignore=true, Comment = "Evadale EMS#2 - EM2"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "S33", OurCode = null, Ignore=true, Comment = "Kirbyville EMS#3 - EM3"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "S34", OurCode = null, Ignore=true, Comment = "Jasper EMS#4 - EM4"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "CGR", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "CGRSI", OurCode = "CSI"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "EGR", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "EME", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SGR", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SGRF", OurCode = "902", Comment = "Groesbeck ISD in Falls County"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SGRR", OurCode = "902", Comment = "Groesbeck ISD in Robertson County"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SME", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SMEF", OurCode = "903", Comment = "Mexia ISD in Freestone County"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "CGR", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "CGRSI", OurCode = "CSI"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "EGR", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "EME", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SGR", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SGRF", OurCode = "902", Comment = "Groesbeck ISD in Falls County"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SGRR", OurCode = "902", Comment = "Groesbeck ISD in Robertson County"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SME", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SMEF", OurCode = "903", Comment = "Mexia ISD in Freestone County"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "CGR", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "CGRSI", OurCode = "CSI"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "EGR", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "EME", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SGR", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SGRF", OurCode = "902", Comment = "Groesbeck ISD in Falls County"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SGRR", OurCode = "902", Comment = "Groesbeck ISD in Robertson County"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SME", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SMEF", OurCode = "903", Comment = "Mexia ISD in Freestone County"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "BJL", OurCode = "BJL", Comment = "old taxes not identified on tax roll"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "CCA", OurCode = "101", Comment = "City of Castroville"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "CDE", OurCode = "102", Comment = "City of Devine"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "CHO", OurCode = "103", Comment = "City of Hondo"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "CLA", OurCode = "104", Comment = "City of LaCoste"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "CNA", OurCode = "105", Comment = "City of Natalia"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "EDE", OurCode = "CED", Comment = "Devine ISD CED"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "EHO", OurCode = "CED", Comment = "Hondo ISD CED"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "EMV", OurCode = "CED", Comment = "Medina Valley ISD CED"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "ENA", OurCode = "CED", Comment = "Natalia ISD CED"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "FED1", OurCode = "ED1", Comment = "Medina County ESD#1"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "FED2", OurCode = "ED2", Comment = "Devine VFD (MCESD#2)"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "FED3", OurCode = "ED6", Comment = "Hondo-Yancey VFD (MCESD#6)"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "FED4", OurCode = "ED7", Comment = "Utopia/Vanderpool Area ESD#1"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "FED5", OurCode = "ED5", Comment = "Natalia-Lytle VFD (MCESD#5)"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "FED6", OurCode = "ED3", Comment = "Community EMS (MCESD#3)"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "FED7", OurCode = "ED4", Comment = "Devine EMS (MCESD#4)"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "GME", OurCode = "000", Comment = "Medina County"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "HSP", OurCode = "HSP", Comment = "Hospital"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "MWD", OurCode = "MWD", Comment = "Medina County Groundwater Cons. Dist."},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "OCH", OurCode = "OCH", Comment = "old taxes not identified on tax roll"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "PID", OurCode = "PID", Comment = "Potranco Ranch PID"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "RFM", OurCode = "RFM", Comment = "County FM Road"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "RSP", OurCode = "RSP", Comment = "Precinct #2 Special Road District"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SDE", OurCode = "901", Comment = "Devine ISD"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SDEFR", OurCode = "901", Comment = "Devine ISD in Frio County"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SHO", OurCode = "904", Comment = "Hondo ISD"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SHOFR", OurCode = "904", Comment = "Hondo ISD in Frio County"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SMV", OurCode = "908", Comment = "Medina Valley ISD"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SMVBE", OurCode = "908", Comment = "Medina Valley ISD in Bexar County"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SNA", OurCode = "903", Comment = "Natalia ISD"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CAU", OurCode = "1AU"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CAUSI", OurCode = "AUI"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CBA", OurCode = null, Ignore=true, Comment = "City of Bartlett do not pickup"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CCO", OurCode = "113", Comment = "City of Coupland"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CCP", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CFL", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CGR", OurCode = "104"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CGT", OurCode = "103"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CHU", OurCode = "105"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CJA", OurCode = "112"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CLE", OurCode = "109"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CLESI", OurCode = "CLI"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CLH", OurCode = "111"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CPF", OurCode = "CPF", Comment = "City of Pflugerville (Travis County)"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CRR", OurCode = "106", Comment = "City of Round Rock"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CRRSI", OurCode = "CRI"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CTA", OurCode = "108"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CTH", OurCode = "107"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CWE", OurCode = "110"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "DBC", OurCode = "DBC", Comment = "Brush Creek MUD Defined Areas"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "DSS", OurCode = "DSS"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "ECO", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "EFL", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "EGR", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "EGT", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "EHU", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "EJA", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "ELE", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "ELH", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "ETA", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "ETH", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F00", OurCode = "ES3"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F01", OurCode = "ES4"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F02", OurCode = "ES5"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F03", OurCode = "ES6"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F07", OurCode = "ES7"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F08", OurCode = "ES8"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F09", OurCode = "ES9"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F10", OurCode = "E10"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F11", OurCode = "E11", Comment = "Wmson Co ESD#11"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F12", OurCode = "E12", Comment = "Wmson Co ESD#12"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F90", OurCode = "F90"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "F91", OurCode = "F91"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "GWI", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "I00", OurCode = "I00"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "J01", OurCode = "ACC"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "J01SI", OurCode = "JOI"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "J02", OurCode = "J02", Comment = "EWC Higher Education Center"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "L01", OurCode = "L01", Comment = "Anderson Mill Ltd Dist"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M10", OurCode = "205"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M11", OurCode = "M11"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M12", OurCode = "M12"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M14", OurCode = "204"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M15", OurCode = "213", Comment = "North Austin MUD#1"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M16", OurCode = "208"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M17", OurCode = "201"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M18", OurCode = "209"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M21", OurCode = "215"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M23", OurCode = "M23"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M24", OurCode = "M24"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M25", OurCode = "218", Comment = "Ranch @ Cypress Creek MUD 1"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M27", OurCode = "M27", Comment = "Wells Branch MUD"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M28", OurCode = "M28", Comment = "Wilco #12 MUD"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M29", OurCode = "M29"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M33", OurCode = "M33"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M34", OurCode = "M34"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M35", OurCode = "M35"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M38", OurCode = "M38", Comment = "Paloma Lakes #1 MUD"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M39", OurCode = "231", Comment = "Paloma Lake MUD 2"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M40", OurCode = "M40", Comment = "Williamson Co MUD #19"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M41", OurCode = "233", Comment = "Parkside @ Mayfield Ranch MUD"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M42", OurCode = "M42", Comment = "WC MUD #15"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M45", OurCode = "M45", Comment = "Wmson Co MUD22"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M46", OurCode = "M46", Comment = "Highlands @ Mayfield Ranch MUD"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M47", OurCode = "M47", Comment = "Lakeside MUD#3"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M48", OurCode = "M48", Comment = "West Wilco MUD #1"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M51", OurCode = "M51"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M52", OurCode = "M52", Comment = "Wmson/Liberty Hill MUD"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M53", OurCode = "M53"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M54", OurCode = "M54"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M55", OurCode = "M55", Comment = "Williamson Co MUD #235"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M57", OurCode = "M57", Comment = "Wms Co MUD 26"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M58", OurCode = "M58", Comment = "Watch Hill MUD"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M60", OurCode = "M60", Comment = "Palmera Ridge MUD"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M64", OurCode = "M64", Comment = "Leander TODD MUD #1"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M66", OurCode = "M66", Comment = "Wm Co MUD28"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M67", OurCode = "M67", Comment = "Wm Co MUD 23"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M69", OurCode = "M69", Comment = "SE Wmson Co MUD#1 (new in 11/17)"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M71", OurCode = "M71", Comment = "Wmson Co MUD 30"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M73", OurCode = "M73", Comment = "Wmson Co MUD32"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M74", OurCode = "M74", Comment = "Wmson Co MUD34"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "P00", OurCode = "PID"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "P01", OurCode = "P01"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "P02", OurCode = "P02", Comment = "Behren's Ranch PID"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "P05", OurCode = "P05", Comment = "Oak Creek PID"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "P06", OurCode = "P06", Comment = "Liberty Park PID"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "P07", OurCode = "P07", Comment = "Deerbrooke PID"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "R02", OurCode = "RD1"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "R07", OurCode = "R07", Comment = "Pearson Place Rd Dist (new 2016)"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "R08", OurCode = "R08", Comment = "Northwoods Road District"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "R59", OurCode = "R59"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "R70", OurCode = "R70"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "R75", OurCode = "R75"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "RFM", OurCode = "RFM"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SBA", OurCode = null, Ignore=true, Comment = "Bartlett ISD do not pick up"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SBU", OurCode = "SBU", Comment = "Burnet ISD"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SCO", OurCode = "914"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SFL", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SFLSI", OurCode = "CFI"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SGR", OurCode = "905"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SGT", OurCode = "904"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SHU", OurCode = "906"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SJA", OurCode = "907"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SLE", OurCode = "913", Comment = "Leander ISD subj"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SLESI", OurCode = "SLI"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SLH", OurCode = "908"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SLHSI", OurCode = "LHI"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SPF", OurCode = "SPF", Comment = "Pflugerville ISD (Travis County)"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SRR", OurCode = "909", Comment = "Round Rock ISD"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SRRSI", OurCode = "SRI"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "STA", OurCode = "911"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "STH", OurCode = "912"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "W01", OurCode = "WD1"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "W09", OurCode = "BCW"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "W12", OurCode = "W12", Comment = "Lakeside WCID 2A (Travis)"},
			}.ToList();

			foreach (var item in list)
			{
				switch (item.JurisdictionKey)
				{
					case "L147AD":
					{
						var toIgnore = new[] { "CGR", "CGRSI", "EGR", "SGR", "SGRF", "SGRR" }.ToHashSet();
						if (toIgnore.Contains(item.TheirCode))
						{
							item.Ignore = true;
						}
						continue;
					}
					case "L147C2":
					{
						var toIgnore = new[] { "EGR", "EME", "SGR", "SGRF", "SGRR", "SME", "SMEF" }.ToHashSet();
						if (toIgnore.Contains(item.TheirCode))
						{
							item.Ignore = true;
						}
						continue;
					}
					case "L147S1":
					{
						var toIgnore = new[] { "CGR", "CGRSI", "EME", "SME", "SMEF" }.ToHashSet();
						if (toIgnore.Contains(item.TheirCode))
						{
							item.Ignore = true;
						}
						continue;
					}
				}
			}

			return list;
		}

		private static IEnumerable<DataloadMappingCode> GetCommentCodes(string jurisdictionCode)
		{
/*
 select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L001', 'L011', 'L093AD', 'L094', 'L105', 'L121', 'L147AD', 'L147C2', 'L147S1', 'L163', 'L246') and
lookup_table = 'commentMisc' and input_value <> 'default'
order by client, input_value
*/
			var list = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "8%.PE", OurCode = "8% PENALTY ONLY"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "HOLD-", OurCode = "TAX OFFICE HOLD"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "INA", OurCode = "INACTIVE"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "MIL", OurCode = "MILITARY"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "POA/H", OurCode = "PAYOUT/HOT CHECK"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SC/WA", OurCode = "SPEC/WAIVE ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "STAR", OurCode = "SUBJ. AG ROLLBACK"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "TS", OurCode = "TAX SALE ITEM"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "UNC", OurCode = "UNCOLLECTIBLE"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "UNCOL", OurCode = "UNCOLLECTIBLE"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "WA", OurCode = "SPEC/WAIVE ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "WPIA", OurCode = "WAIVE PEN/INT/ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "OMIT", OurCode = "OMITTED PROPERTY"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "RB", OurCode = "ROLLBACK"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "RO", OurCode = "ROLLBACK"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SUPOP", OurCode = "Supplement"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "WA", OurCode = "WAIVE ATTY FEE"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "WP", OurCode = "WAIVE P&I"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "ALERT", OurCode = "Status = Alert"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "AUGUS", OurCode = "Tax Sale Item"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "FEB", OurCode = "Tax Sale"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "FV", OurCode = "Flood Victim"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "NOV", OurCode = "Tax Sale Item"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "PR", OurCode = "Status = Protest"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "RB", OurCode = "Status = RB"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "WPI", OurCode = "WAIVE P&I"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "WPIA", OurCode = "WAIVE P&I&ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "APPLA", OurCode = "Tax Warrant issued"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "RB", OurCode = "ROLLBACK"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SUPOP", OurCode = "SUPOP", Comment = "Temp flag as \"E\" to hold from mailing;remove later"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WAF", OurCode = "FDIC-WAIVE ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WP", OurCode = "WAIVE PENALTY"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WPA", OurCode = "WAIVE PEN/ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WPI", OurCode = "WAIVE PEN/INT"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WPIA", OurCode = "WAIVE PEN/INT/ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WPIAF", OurCode = "WAIVE PEN/INT/ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "1597P", OurCode = "1597P Res HS Payout"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "6-PCT", OurCode = "6-PCT"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "ATTY", OurCode = "ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "SUPOP", OurCode = "SUPOP"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "WAATT", OurCode = "WAATT"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "WPIA", OurCode = "WAIVE PEN/INT/ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "8%.IN", OurCode = "8% OR INT ONLY"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "ARB", OurCode = "ARB APPEAL"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "INT.O", OurCode = "8% OR INT ONLY"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF-WA", OurCode = "WAIVE ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "WAF", OurCode = "WAIVE ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "WP", OurCode = "WAIVE P&I"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "WPA", OurCode = "WAIVE P&I&A"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "WPIA", OurCode = "WAIVE P&I&A"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "WPIA-", OurCode = "WAIVE P&I&A"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "8%.IN", OurCode = "8% OR INT ONLY"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "ARB", OurCode = "ARB APPEAL"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "INT.O", OurCode = "8% OR INT ONLY"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF-WA", OurCode = "WAIVE ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "WAF", OurCode = "WAIVE ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "WP", OurCode = "WAIVE P&I"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "WPA", OurCode = "WAIVE P&I&A"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "WPIA", OurCode = "WAIVE P&I&A"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "WPIA-", OurCode = "WAIVE P&I&A"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "8%.IN", OurCode = "8% OR INT ONLY"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "ARB", OurCode = "ARB APPEAL"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "INT.O", OurCode = "8% OR INT ONLY"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF-WA", OurCode = "WAIVE ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "WAF", OurCode = "WAIVE ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "WP", OurCode = "WAIVE P&I"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "WPA", OurCode = "WAIVE P&I&A"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "WPIA", OurCode = "WAIVE P&I&A"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "WPIA-", OurCode = "WAIVE P&I&A"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "NON.C", OurCode = "NON.C status"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "WAF", OurCode = "Waive Atty Fee"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "WPI", OurCode = "WAIVE P&I"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "WPIA", OurCode = "WAIVE P&I&ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "10%.I", OurCode = "10% INT"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "10%NO", OurCode = "10%NO"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "10PCA", OurCode = "10PCA"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "20_PC", OurCode = "20_PC", Comment = "on City of RR & RRISD, 20%"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "42.08", OurCode = "42.08 PROTEST PAY"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "AAF", OurCode = "Code=AAF"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "CASH", OurCode = "Code=CASH"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SF/FC", OurCode = "FORECLOSURE"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SUPOP", OurCode = "SUPOP"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "WAF", OurCode = "WAIVE ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "WP", OurCode = "WAIVE PENALTY"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "WPA", OurCode = "WAIVE PEN/ATTY"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "WPI", OurCode = "WAIVE PEN/INT"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "WPIA", OurCode = "WAIVE PEN/INT/ATTY"},
			}.ToList();

			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionCode))
			{
				yield return item;
			}
		}

		private static IEnumerable<DataloadMappingCode> GetHoldCodes(string jurisdictionCode)
		{
			return GetHoldCodes().Where(x => x.JurisdictionKey == jurisdictionCode);
		}

		private static IEnumerable<DataloadMappingCode> GetHoldCodes()
		{
/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L001', 'L011', 'L093AD', 'L094', 'L105', 'L121', 'L147AD', 'L147C2', 'L147S1', 'L163', 'L246') and
lookup_table = 'holdInd' and input_value <> 'default' and output_value <> 'null'
order by client, input_value
*/
			return new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "DEF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "SCD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "1597P", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "8%.PE", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "DEF5", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "DFRZ_", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "H", OurCode = "H"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "HB159", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "HOLD-", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "INA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "INTON", OurCode = "Y", Comment = "interest only on Gov't owned property"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "OMIT", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SC", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SC/WA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SCD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SC-WA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SFPOA", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "STAR", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "SUPOP", OurCode = "Y", Comment = "Supplementals - hold them"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "UNCOL", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "V", OurCode = "A"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "WA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "WPIA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "1597P", OurCode = "R", Comment = "Resident Homestead Payout"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "DE", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "DEF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "DEF5", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "DEF5J", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "DEFER", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "DEFJu", OurCode = "O", Comment = "Tax Deferral"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "HB159", OurCode = "R", Comment = "Residential Homestead Payout"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "SUPOP", OurCode = "Y", Comment = "supplemental"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "WA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "WAF", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "WP", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "WPA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "WPI", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "WPIA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "DEF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "DEF5", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "DEFWA", OurCode = "O", Comment = "?"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "DEL", OurCode = "Y", Comment = "Accounts to be deleted"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "DFRZ_", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "EX", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "FEB", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "FV", OurCode = "O", Comment = "Flood Victim - hold with \"O\" per SJV"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "HB159", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "SUPOP", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "WAF", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "WPI", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "WPIA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "1597P", OurCode = "R", Comment = "Residential Homestead Payout"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "AS", OurCode = "A"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "CP", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "DEF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "DEF5", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "DEFER", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "DFRZ_", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "EXP", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "HB159", OurCode = "R", Comment = "Resident Homestead Payout"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "HRDSH", OurCode = "H"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "OA", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "OV", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "RB", OurCode = "O", Comment = "Rollback coded \"O\" per SJV"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SSRA", OurCode = "H", Comment = "Soldier & Sailors Relief Act"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "SUPOP", OurCode = "E", Comment = "Remove spaces to flag as temp holds @ mailing"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "TP", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WAF", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WP", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WPA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WPI", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WPIA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "WPIAF", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "1597P", OurCode = "R", Comment = "Residential Homestead Payout"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "DEF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "DEF5", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "DFRZ_", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "HB159", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "SUPOP", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "8%.IN", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "APPEA", OurCode = "A"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "ARB", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "BANK-", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "CGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "CME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "DEF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "DEF5", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "DPI", OurCode = "Y", Comment = "Delayed P&I"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "DSD", OurCode = "H"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "GLI", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "HB159", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "INST", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "INST-", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "INT.O", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SCD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SCD-S", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SCO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF-IA", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SF-IN", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SO-CCO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SO-CGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SO-CKO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SO-CME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SO-CO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SO-GLI", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SO-SCO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SO-SGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "SO-SME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "UN", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "WAF", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "WP", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "WPA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "WPIA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "WPIA-", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "8%.IN", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "APPEA", OurCode = "A"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "ARB", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "BANK-", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "CGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "CME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "DEF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "DEF5", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "DPI", OurCode = "Y", Comment = "Delayed P&I"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "DSD", OurCode = "H"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "GLI", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "HB159", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "INST", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "INST-", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "INT.O", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SCD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SCD-S", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SCO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF-IA", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SF-IN", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SO-CCO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SO-CGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SO-CKO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SO-CME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SO-CO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SO-GLI", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SO-SCO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SO-SGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "SO-SME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "UN", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "WAF", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "WP", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "WPA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "WPIA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "WPIA-", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "8%.IN", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "APPEA", OurCode = "A"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "ARB", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "BANK-", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "CGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "CME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "DEF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "DEF5", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "DPI", OurCode = "Y", Comment = "Delayed P&I"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "DSD", OurCode = "H"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "GLI", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "HB159", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "INST", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "INST-", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "INT.O", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SCD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SCD-S", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SCO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF-IA", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SF-IN", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SO-CCO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SO-CGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SO-CKO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SO-CME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SO-CO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SO-GLI", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SO-SCO", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SO-SGR", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "SO-SME", OurCode = "E"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "UN", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "WAF", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "WP", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "WPA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "WPIA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "WPIA-", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "DP-D", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "HB159", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "OA-D", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SCD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SSD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "SUPOP", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "WAF", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "WPI", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "WPIA", OurCode = "Y"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "D07R0", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "DEF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "DEF5", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "DEF-5", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "DEF-8", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "DEFER", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "Def-N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "DefR0", OurCode = "O", Comment = "special deferral"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "DFRZ_", OurCode = "O", Comment = "deferral/freeze"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "HB159", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "RR_HS", OurCode = "R", Comment = "homestead payouts prior years for RR accounts"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SF/DE", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SF/DF", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SF-DE", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SRD", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "SUPOP", OurCode = "E", Comment = "temp E hold for mailings"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "WAF", OurCode = "E", Comment = "was \"Y\", removed per SMO; changed back per SMO 6/2011"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "WP", OurCode = "E", Comment = "same (temp E value inserted for 33.11 purposes, change"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "WPA", OurCode = "E", Comment = "same (manually back to Y after mailing)"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "WPI", OurCode = "E", Comment = "same"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "WPIA", OurCode = "E", Comment = "same"},
			};
		}

		private static IEnumerable<DataloadMappingCode> GetPropertyTypeCodes(string jurisdictionCode)
		{
/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore=true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L001', 'L011', 'L093AD', 'L094', 'L105', 'L121', 'L147AD', 'L147C2', 'L147S1', 'L163', 'L246') and
lookup_table = 'taxType' and input_value <> 'default'
order by client, input_value
*/
			var list = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "C", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L001", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "A", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "C", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "MH", OurCode = "P", Comment = "mobile home"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "R", OurCode = "R", Comment = "real"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "C", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "A", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "C", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "A", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L121", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "C", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "C", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "C", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L163", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "A", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "C", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "P", OurCode = "P"},
			}.ToList();

			list.AddRange(new []
			{
				new DataloadMappingCode{JurisdictionKey = "L011", TheirCode = "1", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "1", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "3", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L093AD", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "1", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L094", TheirCode = "2", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "1", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "C", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "M", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L105", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L147AD", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L147C2", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "1", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "S", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L147S1", TheirCode = "U", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L246", TheirCode = "R", OurCode = "R"},
			});

			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionCode))
			{
				yield return item;
			}
		}

		private static IEnumerable<DataloadMappingCode> GetPaidIndicatorCodes(string jurisdictionCode)
		{
			foreach(var code in new[] { "QP", "QTR", "QART", "1/4", "QT", "SPMT", "QAR", "RR_QP" })
			{
				yield return new DataloadMappingCode { JurisdictionKey = jurisdictionCode, TheirCode = code, OurCode = "Q" };
			}
		}
		public bool CanBeReRun => false;
	}
}