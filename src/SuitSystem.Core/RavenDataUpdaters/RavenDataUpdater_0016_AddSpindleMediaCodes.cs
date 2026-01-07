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
	public class RavenDataUpdater_0016_AddSpindleMediaCodes : IRavenDataUpdater
	{
		private readonly IRavenDbRepository _ravenDbRepository;

		[System.Diagnostics.DebuggerStepThrough]
		public RavenDataUpdater_0016_AddSpindleMediaCodes(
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
					"L018","L043C3","L043S3", "L061", "L241"
				})
				{
					var subjurisdictionCodes = GetSubjurisdictionCodes(jurisdictionKey).ToList();
					var propertyTypeCodes = GetPropertyTypeCodes(jurisdictionKey).ToList();
					var paidIndicatorCodes = GetPaidIndicatorCodes(jurisdictionKey).ToList();

					var map = new JurisdictionDataloadMappingCodes
					{
						JurisdictionKey = jurisdictionKey,
						SubjurisdictionMappingCodes = subjurisdictionCodes,
						PropertyTypeMappingCodes = propertyTypeCodes,
						PaidIndicatorCodes = paidIndicatorCodes,
					};

					session.Store(map);
				}
				
				session.SaveChanges("initialize spindle media codes");
			}

			Console.WriteLine("ends...");
		}

		private static IEnumerable<DataloadMappingCode> GetPaidIndicatorCodes(string jurisdictionKey)
		{
			yield return new DataloadMappingCode { JurisdictionKey = jurisdictionKey, TheirCode = "02", MatchType = StringMatchType.StartsWith, OurCode = "H" };
			yield return new DataloadMappingCode { JurisdictionKey = jurisdictionKey, TheirCode = "01", MatchType = StringMatchType.StartsWith, OurCode = "Q" };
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
where client in ('L018', 'L043C3', 'L043S3', 'L061', 'L241') and
lookup_table = 'subJur' and input_value <> 'default'
order by client, input_value
*/

			var list = new[] 
			{
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "001", OurCode = "000", OurOtherCode = "BP0", Comment = "County"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "002", OurCode = "101", OurOtherCode = "BPP", Comment = "City of Clifton"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "003", OurCode = "901", OurOtherCode = "BPP", Comment = "Clifton ISD"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "004", OurCode = "107", OurOtherCode = "BPX", Comment = "Cranfils Gap (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "005", OurCode = "908", OurOtherCode = "BPP", Comment = "Cranfils Gap ISD"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "006", OurCode = "106", OurOtherCode = "BPX", Comment = "Iredell (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "007", OurCode = "906", OurOtherCode = "BPX", Comment = "Iredell ISD (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "008", OurCode = "907", OurOtherCode = "BPX", Comment = "Kopperl ISD (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "009", OurCode = "102", OurOtherCode = "BPX", Comment = "Meridian (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "010", OurCode = "902", OurOtherCode = "BPX", Comment = "Merdian ISD (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "011", OurCode = "MTG", OurOtherCode = "BPP", Comment = "Middle Trinity Groundwater"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "012", OurCode = "103", OurOtherCode = "BPX", Comment = "Morgan (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "013", OurCode = "903", OurOtherCode = "BPX", Comment = "Morgan ISD (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "014", OurCode = "104", OurOtherCode = "BPP", Comment = "City of Valley Mills"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "015", OurCode = "904", OurOtherCode = "BPP", Comment = "Valley Mills ISD"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "016", OurCode = "105", OurOtherCode = "BPX", Comment = "Walnut Springs (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "017", OurCode = "905", OurOtherCode = "BPX", Comment = "Walnut Spgs ISD (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "018", OurCode = "ED3", OurOtherCode = "BPP", Comment = "Clifton CED"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "019", OurCode = "ED2", OurOtherCode = "BPP", Comment = "Cranfils Gap CED"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "020", OurCode = "ED4", OurOtherCode = "BPX", Comment = "Iredell CED (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "021", OurCode = "ED8", OurOtherCode = "BPX", Comment = "Kopperl CED (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "022", OurCode = "ED5", OurOtherCode = "BPX", Comment = "Meridian CED (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "023", OurCode = "ED1", OurOtherCode = "BPP", Comment = "Valley Mills CED"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "024", OurCode = "ED7", OurOtherCode = "BPX", Comment = "Walnut Spgs CED (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "025", OurCode = "CIN", OurOtherCode = "BPP", Comment = "City of Clifton special inventory"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "026", OurCode = "CSI", OurOtherCode = "BPP", Comment = "Clifton ISD Spec Inv"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "027", OurCode = "ED6", OurOtherCode = "BPX", Comment = "Morgan CED (non-client)"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "028", OurCode = "ESD", OurOtherCode = "BPP", Comment = "Emergency Services District"},
				new DataloadMappingCode{JurisdictionKey = "L043C3", TheirCode = "026", OurCode = "STP"},
				new DataloadMappingCode{JurisdictionKey = "L043S3", TheirCode = "050", OurCode = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L043S3", TheirCode = "051", OurCode = "903"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "001", OurCode = "101", OurOtherCode = "B15", Comment = "City of Aubrey (C01)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "003", OurCode = "102", OurOtherCode = "B20", Comment = "City of The Colony (C03)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "004", OurCode = "114", OurOtherCode = "B20", Comment = "City of Corinth (S&B-C04)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "005", OurCode = "111", OurOtherCode = "B20", Comment = "City of Denton (S&B - C05)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "006", OurCode = null, OurOtherCode = null, Ignore=true, Comment = "Town of Flower Mound  (Elsey & Elsey - C07) (was 103)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "008", OurCode = "105", OurOtherCode = "B20", Comment = "City of Justin (S&B - C09)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "009", OurCode = "106", OurOtherCode = "B20", Comment = "City of Krum (C10)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "010", OurCode = "113", OurOtherCode = "B20", Comment = "City of Lake Dallas (S&B - C11)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "011", OurCode = "112", OurOtherCode = "B20", Comment = "City of Lewisville (S&B - C12)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "012", OurCode = "107", OurOtherCode = "B20", Comment = "Town of Little Elm (S&B - C13)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "013", OurCode = "108", OurOtherCode = "B15", Comment = "City of Pilot Point (C14)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "014", OurCode = "116", OurOtherCode = "B20", Comment = "Town of Ponder (C15)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "015", OurCode = "110", OurOtherCode = "B15", Comment = "City of Sanger (C16)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "017", OurCode = "117", OurOtherCode = "B15", Comment = "City of Krugerville (C18)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "018", OurCode = "121", OurOtherCode = "B15", Comment = "City of Hickory Creek (C19)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "020", OurCode = "122", OurOtherCode = "B20", Comment = "Town of Hackberry (C22)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "021", OurCode = null, Ignore=true, Comment = "City of Marshall Creek (C23) - No longer a client 2/2013 - was 118"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "022", OurCode = "119", OurOtherCode = "B20", Comment = "City of Oak Point (S&B - C24)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "023", OurCode = "124", OurOtherCode = "B20", Comment = "Town of Lakewood Village (S&B - C25)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "024", OurCode = "123", OurOtherCode = "B15", Comment = "City of Argyle (C26)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "025", OurCode = "128", OurOtherCode = "B20", Comment = "Town of Copper Canyon (S&B - C27)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "026", OurCode = "120", OurOtherCode = "B20", Comment = "City of Trophy Club (C28)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "028", OurCode = "125", OurOtherCode = "B15", Comment = "City of Bartonville (C31)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "030", OurCode = "127", OurOtherCode = "B20", Comment = "Town of Northlake (S&B - C33)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "031", OurCode = "C34", OurOtherCode = "B15", Comment = "City of Shady Shores (C34)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "032", OurCode = "C35", OurOtherCode = "B20", Comment = "City of Crossroads (C35)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "034", OurCode = "C42", OurOtherCode = "B15", Comment = "Town of Dish (C42)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "035", OurCode = "131", OurOtherCode = "B20", Comment = "Town of Draper  (S&B - C47)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "036", OurCode = "EM1", OurOtherCode = "B20", Comment = "Emergency Service District #1 (ESD1)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "037", OurCode = "EM2", OurOtherCode = "B20", Comment = "Trophy Club PID #1 (ESD2)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "038", OurCode = "CED", OurOtherCode = "B20", Comment = "CED /Argyle ISD  (S&B - E01)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "039", OurCode = "CE2", OurOtherCode = "B15", Comment = "CED/Aubrey ISD (E02)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "040", OurCode = "CE7", OurOtherCode = "B20", Comment = "CED/Denton ISD (S&B - E05))"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "041", OurCode = "CE3", OurOtherCode = "B15", Comment = "CED/Krum ISD (E07)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "042", OurCode = "CE8", OurOtherCode = "B20", Comment = "CED/Lake Dallas ISD  (S&B- E08)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "043", OurCode = null, Ignore=true, Comment = "CED/Lewisville ISD (do not rep Luna - E09) was CE5"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "044", OurCode = "C10", OurOtherCode = "B20", Comment = "CED/Little Elm ISD  (S&B - E10)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "046", OurCode = "CE6", OurOtherCode = "B20", Comment = "CED/Pilot Pt ISD (E12)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "047", OurCode = "CE1", OurOtherCode = "B15", Comment = "CED/Ponder ISD (E13)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "048", OurCode = "CE4", OurOtherCode = "B15", Comment = "CED/Sanger ISD (E14)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "049", OurCode = "FD1", OurOtherCode = "B20", Comment = "Fire (F01)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "050", OurCode = "PI4", OurOtherCode = "B20", Comment = "Trophy Club PID4  (PID4)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "052", OurCode = "910", OurOtherCode = "B20", Comment = "Argyle ISD (S&B - S01)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "053", OurCode = "907", OurOtherCode = "B20", Comment = "Aubrey ISD (S02)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "055", OurCode = "901", OurOtherCode = "B20", Comment = "Denton ISD (S&B - S05)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "057", OurCode = "905", OurOtherCode = "B15", Comment = "Krum ISD (S07)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "058", OurCode = "912", OurOtherCode = "B20", Comment = "Lake Dallas ISD (S&B - S08))"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "059", OurCode = null, Ignore=true, Comment = "Lewisville ISD (do not rep-Luna - S09) was 902"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "060", OurCode = "914", OurOtherCode = "B20", Comment = "Little Elm ISD (S&B - S10)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "062", OurCode = "903", OurOtherCode = "B20", Comment = "Pilot Pt ISD (S12)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "063", OurCode = "906", OurOtherCode = "B15", Comment = "Ponder ISD (S13)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "064", OurCode = "908", OurOtherCode = "B15", Comment = "Sanger ISD (S14)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "068", OurCode = "CCW", OurOtherCode = "B15", Comment = "Clear Creek Water (W04)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "070", OurCode = "207", OurOtherCode = "B15", Comment = "Corinth MUD (W07)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "071", OurCode = "W10", OurOtherCode = "B20", Comment = "Denton Co. FWSD#1B (W10)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "072", OurCode = "W11", OurOtherCode = "B15", Comment = "Denton Co. FWSD 1C (W11)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "073", OurCode = "W12", OurOtherCode = "B15", Comment = "Denton Co. FWSD 1D (W12)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "074", OurCode = null, Ignore=true, Comment = "Denton Co. FWD 6 (W13) NO LONGER CLIENT 11/2013"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "075", OurCode = "W15", OurOtherCode = "B15", Comment = "Denton Co. FWSD 1E (W15)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "076", OurCode = "W16", OurOtherCode = "B20", Comment = "Providence Village WCID1 (was FWD9)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "077", OurCode = "W17", OurOtherCode = "B20", Comment = "Fresh Water District 10 (W17)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "078", OurCode = "W18", OurOtherCode = "B20", Comment = "Fresh Water District 8A (W18)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "079", OurCode = "W19", OurOtherCode = "B20", Comment = "Fresh Water District 8B (W19)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "080", OurCode = "W20", OurOtherCode = "B20", Comment = "Fresh Water District 11A (W20)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "081", OurCode = null, Ignore=true, Comment = "Fresh Water District 7 (W21) NO LONGER CLIENT 11/2013 wasW21"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "082", OurCode = "W22", OurOtherCode = "B20", Comment = "Denton Co. MUD #4 (S&B - W22)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "083", OurCode = "W23", OurOtherCode = "B20", Comment = "Denton Co MUD #5 (S&B - W23)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "084", OurCode = "W24", OurOtherCode = "B20", Comment = "Fresh Water District 8C (W24)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "085", OurCode = "W25", OurOtherCode = "B20", Comment = "FWD #11B (W25)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "086", OurCode = "W4A", OurOtherCode = "B20", Comment = "Fresh Water District 4A (W26)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "087", OurCode = "OPW", OurOtherCode = "B20", Comment = "Oak Pt WCID1 (W27)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "088", OurCode = "OP2", OurOtherCode = "B20", Comment = "Oak Point WCID2 (W28)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "089", OurCode = "W29", OurOtherCode = "B20", Comment = "Oak Point WCID#3 (W29)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "091", OurCode = "W31", OurOtherCode = "B15", Comment = "Fresh Water District 1F (W31)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "092", OurCode = "W32", OurOtherCode = "B20", Comment = "Denton FWD#11C (W32)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "093", OurCode = "W33", OurOtherCode = "B20", Comment = "N Ft Worth WCID#1 (W33)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "094", OurCode = "W34", OurOtherCode = "B15", Comment = "FWD#1-G (W34)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "095", OurCode = "W35", OurOtherCode = "B20", Comment = "Valencia on the Lake Water (W35)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "096", OurCode = "W36", OurOtherCode = "B15", Comment = "Denton Co FWSD 1H (W36)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "097", OurCode = "000", OurOtherCode = "B20", Comment = "Denton County (061)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "098", OurCode = null, Ignore=true, Comment = "Briarwyck PID#5 (S&B - PID5)  was PI5 turned off 7/26/2018"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "100", OurCode = null, Ignore=true, Comment = "Levy Improvement District (L01) was L01 turned off 5/2012"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "101", OurCode = null, Ignore=true, Comment = "Road Utility District (RUD) reclassified"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "107", OurCode = "W02", OurOtherCode = "B20", Comment = "Lake Cities MUA (S&B - W02)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "108", OurCode = "000", OurOtherCode = "B20", Comment = "Denton County (G01)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "109", OurCode = "CEV", OurOtherCode = "B15", Comment = "City of Eastvale (C06)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "111", OurCode = "W01", OurOtherCode = "B15", Comment = "Corinth MUD (W01)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "140", OurCode = "PI6", OurOtherCode = "B20", Comment = "Hackberry PID2 (PID6)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "141", OurCode = "W39", OurOtherCode = "B20", Comment = "Belmont FWSD1 (W39)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "142", OurCode = "PI2", OurOtherCode = "B20", Comment = "CrossRoads PID#1 (PID2)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "153", OurCode = "W41", OurOtherCode = "B20", Comment = "The Lakes FWSD (S&B - W41)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "154", OurCode = "W42", OurOtherCode = "B20", Comment = "Canyon Falls WCID2 (W42)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "155", OurCode = "PI7", OurOtherCode = "B20", Comment = "Town of Northlake PID (S&B - PID7)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "157", OurCode = "P19", OurOtherCode = "B20", Comment = "Hackberry Hidden Cove PID #2 (PID19 - S&B)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "158", OurCode = "P14", OurOtherCode = "B20", Comment = "Rivendale By the Lake PID #1 (PID14 - S&B)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "163", OurCode = "133", OurOtherCode = "B20", Comment = "Town of Providence Village (C51)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "164", OurCode = "MM1", OurOtherCode = "B20", Comment = "Highway 380 Municipal Mgmt Dist No. 1 (MMD1 - S&B)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "165", OurCode = "P10", OurOtherCode = "B20", Comment = "Valencia on the Lake PID (PID10 - S&B)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "166", OurCode = "P22", OurOtherCode = "B20", Comment = "The Colony PID (PID22)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "167", OurCode = "P23", OurOtherCode = "B20", Comment = "Rivendale By the Lake PID #2 (PID23 - S&B)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "168", OurCode = "W44", OurOtherCode = "B20", Comment = "Canyon Falls MUD1 (W44)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "172", OurCode = "P26", OurOtherCode = "B20", Comment = "Ponder PID (PID26)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "173", OurCode = "W45", OurOtherCode = "B20", Comment = "Belmont FWSD2 (W45)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "174", OurCode = "W43", OurOtherCode = "B20", Comment = "Oak Point WCID 4 (W43 - S&B)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "180", OurCode = "W47", OurOtherCode = "B20", Comment = "Denton County MUD6 (W47 - S&B)"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "XXX", OurCode = "PI1", OurOtherCode = "B20", Comment = "Hackberry Hidden Cove PID #1 (PID1 - S&B)"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "002", OurCode = "901", Comment = "Boling ISD"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "003", OurCode = "BWD", Comment = "Boling WD"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "004", OurCode = "BWD", Comment = "Boling WD"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "005", OurCode = "CWD", Comment = "Coastal Bend GWD"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "006", OurCode = "103", Comment = "City of East Bernard"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "007", OurCode = "102", Comment = "City of El Campo"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "008", OurCode = "101", Comment = "City of Wharton"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "009", OurCode = "902", Comment = "East Bernard ISD"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "010", OurCode = "WD2", Comment = "WCID#2"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "011", OurCode = "CE3", Comment = "CED (El Campo)"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "012", OurCode = "CED", Comment = "CED"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "013", OurCode = "903", Comment = "El Campo ISD"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "014", OurCode = "ES1", Comment = "ESD#1"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "015", OurCode = "ES2", Comment = "ESD#2"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "016", OurCode = "FD1", Comment = "Fire Dist #1"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "017", OurCode = "FMR", Comment = "Road"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "018", OurCode = "FMR", Comment = "Road"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "019", OurCode = "202", Comment = "Hungerford MUD"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "020", OurCode = "IMD", Comment = "Isaacson MUD"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "021", OurCode = "IMD", Comment = "Isaacson MUD"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "022", OurCode = "WJC", Comment = "College"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "023", OurCode = "906", Comment = "Louise ISD"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "024", OurCode = "CE6", Comment = "CED (Louise)"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "025", OurCode = "WD1", Comment = "WCID#1"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "026", OurCode = "SOT", Comment = "State"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "027", OurCode = "CER", Comment = "Tax Certificates"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "028", OurCode = "WHD", Comment = "West Wharton Co Hospital"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "029", OurCode = "CAD", Comment = "Appraisal District"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "030", OurCode = "000", Comment = "County"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "031", OurCode = "904", Comment = "Wharton ISD"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "032", OurCode = "CE4", Comment = "CED Wharton"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "033", OurCode = "WHD", Comment = "Hospital"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "034", OurCode = "ES3", Comment = "ESD#3"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "035", OurCode = "ES4", Comment = "ESD#4"},
			}.ToList();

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
where client in ('L018', 'L043C3', 'L043S3', 'L061', 'L241') and
lookup_table = 'taxType' and input_value <> 'default'
order by client, input_value
*/
			var list = new List<DataloadMappingCode>();

			list.AddRange(new []
			{
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "001", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "002", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "003", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "004", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "005", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "006", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "007", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "008", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "009", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L043C3", TheirCode = "001", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L043C3", TheirCode = "002", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L043C3", TheirCode = "003", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L043C3", TheirCode = "004", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L043C3", TheirCode = "005", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L043C3", TheirCode = "006", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L043C3", TheirCode = "007", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L043C3", TheirCode = "008", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L043C3", TheirCode = "009", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L043S3", TheirCode = "001", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L043S3", TheirCode = "002", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L043S3", TheirCode = "003", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L043S3", TheirCode = "004", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L043S3", TheirCode = "005", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L043S3", TheirCode = "006", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L043S3", TheirCode = "007", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L043S3", TheirCode = "008", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L043S3", TheirCode = "009", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "000", OurCode = "O", Comment = "visual check indicates these are mineral interest"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "001", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "002", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "003", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "004", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "005", OurCode = "U", Comment = "none on file yet"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "006", OurCode = "U", Comment = "none on file yet"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "007", OurCode = "O", Comment = "visual check indicates these are mineral interest"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "008", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L061", TheirCode = "009", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "001", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "002", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "003", OurCode = "O"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "004", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "005", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "006", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "007", OurCode = "U"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "008", OurCode = "P"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "009", OurCode = "P"},
			});

			list.AddRange(new []
			{
				new DataloadMappingCode{JurisdictionKey = "L018", TheirCode = "000", OurCode = "R"},
				new DataloadMappingCode{JurisdictionKey = "L241", TheirCode = "000", OurCode = "R"},
			});

			foreach (var item in list.Where(x => x.JurisdictionKey == jurisdictionCode))
			{
				yield return item;
			}
		}
		public bool CanBeReRun => false;
	}
}