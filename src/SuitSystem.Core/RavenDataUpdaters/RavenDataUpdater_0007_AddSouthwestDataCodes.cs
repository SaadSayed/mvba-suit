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
	public class RavenDataUpdater_0007_AddSouthwestDataCodes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0007_AddSouthwestDataCodes(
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
					"L030", "L077AD", "L102", "L102AD", "L165AD", "L195AD", "L200", "L215"
				})
				{
					var subjurisdictionCodes = GetSubjurisdictionCodes(jurisdictionKey).ToList();
					var propertyTypeCodes = GetPropertyTypeCodes(jurisdictionKey).ToList();
					var map = new JurisdictionDataloadMappingCodes
					{
						JurisdictionKey = jurisdictionKey,
						SubjurisdictionMappingCodes = subjurisdictionCodes,
						PropertyTypeMappingCodes = propertyTypeCodes,
					};

					session.Store(map);

				}
				session.SaveChanges("initialize southwest data codes");
			}

			Console.WriteLine("ends...");

		}
		private static IEnumerable<DataloadMappingCode> GetSubjurisdictionCodes(string jurisdictionKey)
		{
			/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore = true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L030', 'L077AD', 'L102', 'L102AD', 'L165AD', 'L195AD', 'L200', 'L215') and
lookup_table = 'subJur' and input_value <> 'default'
order by client, input_value
			*/
			var codes = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "030", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "030-RBK", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "B", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "BS", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "C", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "CED", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "CS", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "CSIS", OurCode = "902", Comment = "Clyde I&S"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "CSMO", OurCode = "902", Comment = "Clyde M&O"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "CS-RBK", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "FM", OurCode = "RD"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "FM-RBK", OurCode = "RD"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "LF", OurCode = "LFL"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "LFL", OurCode = "LFL"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "P", OurCode = "104"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "TEX", OurCode = "SOT"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "X", OurCode = "103", Comment = "City of Cross Plains"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "XS", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "XS-RBK", OurCode = "901", Comment = "Cross Plains School rollback"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "CFL", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "CHD", OurCode = "202"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "CLO", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "FLO", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "HPW", OurCode = "HPW"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "LHD", OurCode = "201"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "MWF", OurCode = "MWF"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "MWL", OurCode = "MWL"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "SFL", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "SFLIS", OurCode = "FIS", Comment = "I&S for Floydada ISD (new in 2016)"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "SFLMO", OurCode = "901", Comment = "Floydada ISD M&O"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "SLO", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "SLOIS", OurCode = "LIS", Comment = "Lockney ISD I&S"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "SLOMO", OurCode = "902", Comment = "Lockney M&O"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "SMO", OurCode = "MSD", Comment = "Motley ISD in Floyd County"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "SPE", OurCode = "SPE", Comment = "Petersburg ISD (Hale County)"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "SPL", OurCode = "SPL", Comment = "Plainview ISD (Hale County)"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "SVA", OurCode = "905"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "05", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "05-RBK", OurCode = "000", Comment = "County Rollback Tax - treat same as \"05\""},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "35", OurCode = "901", Comment = "Karnack ISD"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "70", OurCode = "FD"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "71", OurCode = "F71"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "72", OurCode = "F72", Comment = "EMS#9"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "72X", OurCode = "72X", Comment = "Grange Hall RFD"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "73", OurCode = "F73"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "75", OurCode = "F75"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "75-RBK", OurCode = "F75", Comment = "Fire District Rollback Tax - treat same as \"75\""},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "76", OurCode = "F76"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "77", OurCode = "F77", Comment = "EMS#6"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "77-RBK", OurCode = "F77"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "78", OurCode = "F78", Comment = "EMS#7"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "79", OurCode = "F79", Comment = "EMS#8"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "ESC", OurCode = "ESC"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "LTF", OurCode = "LTF"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "12", OurCode = "103", Comment = "City of Marshall"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "13", OurCode = "101", Comment = "City of Hallsville"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "13-RBK", OurCode = "101", Comment = "City of Hallsville - Rollback"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "14", OurCode = "102", Comment = "City of Waskom"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "16", OurCode = "106", Comment = "City of Longview within Harrison County"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "34", OurCode = "905", Comment = "Harleton ISD"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "34-RBK", OurCode = "905", Comment = "Harleton ISD - Rollback"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "35", OurCode = "901", Comment = "Karnack ISD"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "36", OurCode = "902", Comment = "Marshall ISD"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "36-RBK", OurCode = "902", Comment = "Marshall ISD"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "37", OurCode = "903", Comment = "Waskom ISD"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "42", OurCode = "904", Comment = "Hallsville ISD"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "42-RB", OurCode = "904", Comment = "Hallsville ISD - Rollback"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "42-RBK", OurCode = "904", Comment = "Hallsville ISD - Rollback"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "80", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "81", OurCode = "PUB"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "82", OurCode = "SHF"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "85", OurCode = "LPR"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "ABST FEE", OurCode = "ABS"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "AUTO DEC", OurCode = "DEC", Comment = "Fees, currently not processed"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "AUTO VIT", OurCode = "VIT", Comment = "Fees, currently not processed"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "C34", OurCode = "C34", Comment = "CED - Harleton"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "C35", OurCode = "C35", Comment = "CED - Karnack"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "C36", OurCode = "C36", Comment = "CED - Marshall"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "C37", OurCode = "C37", Comment = "CED - Waskom"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "C3H", OurCode = "C33", Comment = "Elysian Fields CED - do not represent"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "C42", OurCode = "C42", Comment = "CED - Hallsville"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "LPR", OurCode = "LPR"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "LSI", OurCode = "LSI"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "LTF", OurCode = "LTF"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "NSF FEE", OurCode = "INS"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "OTHER", OurCode = "OTH", Comment = "Fees, currently not processed"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "SEC 23.121", OurCode = "S23", Comment = "Section 23.121"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "ABSTFEE", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "AD LITE", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "CED", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "CERT", OurCode = "FEE", Comment = "(removed CER and changed to null - changed to FEE 10/2015)"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "COURT", OurCode = "FEE", Comment = "(removed FEE and changed to null - reversed 8/2015)"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "CTM", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "CTM-R", OurCode = "10R"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "CTM-RBK", OurCode = "10R"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "DMM", OurCode = "DMM"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "HOS", OurCode = "201"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "HOS-R", OurCode = "20R"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "HOS-RBK", OurCode = "20R"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "LFL", OurCode = "LT"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "LPR", OurCode = "LPR"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "MISC", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "MISC COLL/", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "NSF", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "PUBL COST", OurCode = "FEE"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "RDC", OurCode = "MJC"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "RDC-R", OurCode = "MJR"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "RDC-RBK", OurCode = "MJR"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "SCM", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "SCM-R", OurCode = "90R"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "SCM-RBK", OurCode = "90R"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "01", OurCode = "000", Comment = "Reeves County"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "10", OurCode = "102", Comment = "City of Pecos"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "11", OurCode = "103", Comment = "City of Toyah"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "12", OurCode = "101", Comment = "City of Balmorhea"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "12P", OurCode = "12P", Comment = "City of Balmorhea BPP"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "15", OurCode = "GWD", Comment = "Reeves County GWCD (new for 2016)"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "15-RBK", OurCode = "GWD", Comment = "Rollback"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "30", OurCode = "901", Comment = "Pecos-Barstow-Toyah ISD"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "30IS", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "30MO", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "30-RBK", OurCode = "901", Comment = "Rollback"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "31", OurCode = "902", Comment = "Balmorhea ISD"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "31P", OurCode = "31P", Comment = "Balmorhea ISD BPP"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "60", OurCode = "WD2", Comment = "Reeves County WCID #2"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "65", OurCode = "RHD", Comment = "Reeves County Hospital"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "65-RBK", OurCode = "RHD", Comment = "Rollback"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "90", OurCode = "901", Comment = "PBT ISD in Ward County (separate out?)"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "90IS", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "90MO", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "PPP", OurCode = "BPP"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "10", OurCode = "103"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "11", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "12", OurCode = "102"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "200", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "30", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "32", OurCode = "904"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "34", OurCode = "902"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "35", OurCode = "906", Comment = "Olfen ISD"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "36", OurCode = "BRN", Comment = "Bronte ISD (Coke County)"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "37", OurCode = "PCR", Comment = "Panther Creek CISD"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "38", OurCode = "NOV", Comment = "Novice ISD"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "ABST", OurCode = "ABS", Comment = "Abstract Fees (MVBA)"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "AJ", OurCode = "AJ"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "ATTORNEY A", OurCode = "ATT"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "B", OurCode = "BHD"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "CLEAN", OurCode = "MUN", Comment = "Municipal Lot Clearing liens"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "COLLECTION", OurCode = "COL", Comment = "Fee"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "COURT", OurCode = "CRT", Comment = "Court Costs"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "E1", OurCode = "ES1", Comment = "Emergency Svcs Dist #1"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "ELM", OurCode = "ELM"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "H", OurCode = "NHD"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "LAGR", OurCode = "LT"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "OTH", OurCode = "DR", Comment = "Deed Recording Fees"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "PAVING", OurCode = "PAV", Comment = "Paving Lien"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "PUBL", OurCode = "PUB", Comment = "Sale Publication Fees"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "SHERIFF", OurCode = "SHF"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "SHERIFF-OU", OurCode = "SHO"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "ST", OurCode = "SOT"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "VCW", OurCode = "VCW", Comment = "Valley Creek Water District - new for 2010"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "VLY", OurCode = "VLY"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "W", OurCode = "LKW"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "WLW", OurCode = "WLW"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "CBR", OurCode = "101"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "EBR", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "HD", OurCode = "HD", Comment = "Hospital District (added for 2013)"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "HD-RBK", OurCode = "HD", Comment = "Hospital rollback"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "SBR", OurCode = "901"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "SBR-RBK", OurCode = "901", Comment = "ISD rollback"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "STC", OurCode = "000"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "STC-RBK", OurCode = "000", Comment = "County rollback"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "WCT", OurCode = "201"},
			}.ToList();

			foreach (var code in codes.Where(x => x.JurisdictionKey == jurisdictionKey))
			{
				yield return code;
			}
		}

		private static IEnumerable<DataloadMappingCode> GetPropertyTypeCodes(string jurisdictionKey)
		{
			/*
select '				new DataloadMappingCode{JurisdictionKey = "'+client+'", TheirCode = "'+input_value+'", OurCode = '
+(case when output_value = 'null' then 'null, Ignore = true' else +'"'+output_value+'"' end)
+(case when comment is null then '' else +', Comment = "'+REPLACE(comment,'"', '\"')+'"' end)
+'},'
from lookup_tables
where client in ('L030', 'L077AD', 'L102', 'L102AD', 'L165AD', 'L195AD', 'L200', 'L215') and
lookup_table = 'taxType' and input_value <> 'default'
order by client, input_value
			 */
			var codes = new[]
			{
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "I", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "M", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "O", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "X", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L030", TheirCode = "Z", OurCode = "O", Comment = "Visual scan - seems to be mineral accounts"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "D", OurCode = "O", Comment = "appears to be unrendered minerals"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "I", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "M", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "O", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "U", OurCode = "R", Comment = "appears to be unrendered real property"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "W", OurCode = "R", Comment = "appears to be unrendered real property"},
				new DataloadMappingCode{JurisdictionKey = "L077AD", TheirCode = "X", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "2", OurCode = "X", Comment = "blank property descriptions marked unknown"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "D", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "I", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L102", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "I", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L102AD", TheirCode = "X", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "I", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "M", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L165AD", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "D", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "I", OurCode = "P", Comment = "seems to be inventory"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L195AD", TheirCode = "Z", OurCode = "O", Comment = "may have to be modified later"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "D", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L200", TheirCode = "R", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "D", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "I", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "N", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "P", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L215", TheirCode = "R", OurCode = "R"},
			}.ToList();

			// manually added from diffs
			codes.AddRange(new[]
			{
				new DataloadMappingCode { JurisdictionKey = "L030", TheirCode = "E", OurCode = "R" },
				new DataloadMappingCode { JurisdictionKey = "L102", TheirCode = "2", OurCode = "R" }
			});

			foreach (var code in codes.Where(x => x.JurisdictionKey == jurisdictionKey))
			{
				yield return code;
			}
		}
		public bool CanBeReRun => false;
	}
}