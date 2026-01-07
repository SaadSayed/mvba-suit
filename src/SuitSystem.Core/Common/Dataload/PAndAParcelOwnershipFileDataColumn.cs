using System.Collections.Generic;
using System.Linq;

using MvbaCore;

// ReSharper disable UnusedMember.Global
// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming
// ReSharper disable StringLiteralTypo
// ReSharper disable MemberCanBePrivate.Global
namespace SuitSystem.Core.Common.Dataload
{
	public static class PAndAParcelOwnershipFileDataColumn
	{
		public static class FieldNames
		{
			public static readonly string Id = "Id";
			public static readonly string PropertyType = "PropertyType";
			public static readonly string ParcelId = "ParcelId";
			public static readonly string Account = "Account";
			public static readonly string OwnershipId = "OwnershipId";
			public static readonly string OwnershipSequence = "OwnershipSequence";
			public static readonly string OwnerId = "OwnerId";
			public static readonly string Interest = "Interest";
			public static readonly string CeilingYear = "CeilingYear";
			public static readonly string CeilingTax = "CeilingTax";
			public static readonly string HomesteadCode = "HomesteadCode";
			public static readonly string HomesteadDate = "HomesteadDate";
			public static readonly string DisabledVeteranAmount = "DisabledVeteranAmount";
			public static readonly string DisabledVeteranYear = "DisabledVeteranYear";
			public static readonly string AgentCode = "AgentCode";
			public static readonly string CollectionAgentMailing = "CollectionAgentMailing";
			public static readonly string LocationCode = "LocationCode";
			public static readonly string JurP1 = "JurP1";
			public static readonly string JurP2 = "JurP2";
			public static readonly string JurP3 = "JurP3";
			public static readonly string JurP4 = "JurP4";
			public static readonly string JurP5 = "JurP5";
			public static readonly string JurP6 = "JurP6";
			public static readonly string JurP7 = "JurP7";
			public static readonly string JurP8 = "JurP8";
			public static readonly string JurP9 = "JurP9";
			public static readonly string JurP10 = "JurP10";
			public static readonly string JurP11 = "JurP11";
			public static readonly string JurP12 = "JurP12";
			public static readonly string LeaseName = "LeaseName";
			public static readonly string LeaseType = "LeaseType";
			public static readonly string Description1 = "Description1";
			public static readonly string Description2 = "Description2";
			public static readonly string Description3 = "Description3";
			public static readonly string Description4 = "Description4";
			public static readonly string OperatorName = "OperatorName";
			public static readonly string RRCNumber = "RRCNumber";
			public static readonly string LeaseNumber = "LeaseNumber";
			public static readonly string InterestType = "InterestType";
			public static readonly string DecimalInterest = "DecimalInterest";
			public static readonly string IsExempt = "IsExempt";
			public static readonly string PropStreetNumber = "PropStreetNumber";
			public static readonly string PropStreet = "PropStreet";
			public static readonly string PropStreetDir = "PropStreetDir";
			public static readonly string PropCity = "PropCity";
			public static readonly string PropState = "PropState";
			public static readonly string PropZip5 = "PropZip5";
			public static readonly string PropZip4 = "PropZip4";
			public static readonly string AbstractCode = "AbstractCode";
			public static readonly string AbstractSubdiv = "AbstractSubdiv";
			public static readonly string AbstractNumber = "AbstractNumber";
			public static readonly string Block = "Block";
			public static readonly string TractLot = "TractLot";
			public static readonly string Legal1 = "Legal1";
			public static readonly string Legal2 = "Legal2";
			public static readonly string Legal3 = "Legal3";
			public static readonly string Legal4 = "Legal4";
			public static readonly string Acres = "Acres";
			public static readonly string PrimaryCategoryCode = "PrimaryCategoryCode";
			public static readonly string SecondaryCategoryCode = "SecondaryCategoryCode";
			public static readonly string IsRendered = "IsRendered";
			public static readonly string IsProtested = "IsProtested";
			public static readonly string Map1 = "Map1";
			public static readonly string Map2 = "Map2";
			public static readonly string MortgageCode = "MortgageCode";
			public static readonly string LoanNumber = "LoanNumber";
			public static readonly string RoadType = "RoadType";
			public static readonly string UtilityType = "UtilityType";
			public static readonly string HasLateAg = "HasLateAg";
			public static readonly string MhLabel = "MhLabel";
			public static readonly string MhSerialNumber = "MhSerialNumber";
			public static readonly string MhModelName = "MhModelName";
			public static readonly string NoticeDate = "NoticeDate";
			public static readonly string UserCode1 = "UserCode1";
			public static readonly string UserCode2 = "UserCode2";
			public static readonly string UserCode3 = "UserCode3";
			public static readonly string UserCode4 = "UserCode4";
			public static readonly string UserCode5 = "UserCode5";
			public static readonly string UserCode6 = "UserCode6";
			public static readonly string PollutionControl = "PollutionControl";
			public static readonly string PrintNoticeYear = "PrintNoticeYear";
			public static readonly string HasAbatement = "HasAbatement";
			public static readonly string UserNotes = "UserNotes";
			public static readonly string DBA = "DBA";
			public static readonly string IsCrossOver = "IsCrossOver";
			public static readonly string CapYear = "CapYear";
			public static readonly string CapValue = "CapValue";
			public static readonly string IsCapFrozen = "IsCapFrozen";
			public static readonly string IsCapOverride = "IsCapOverride";
			public static readonly string LastAppraisalYear = "LastAppraisalYear";
			public static readonly string IsValueOverridden = "IsValueOverridden";
			public static readonly string LandHs = "LandHs";
			public static readonly string LandNhs = "LandNhs";
			public static readonly string IncomeImprovement = "IncomeImprovement";
			public static readonly string LandProductivityMarket = "LandProductivityMarket";
			public static readonly string Land1d1 = "Land1d1";
			public static readonly string Land1d = "Land1d";
			public static readonly string LandTimber = "LandTimber";
			public static readonly string ImprovementHs = "ImprovementHs";
			public static readonly string ImprovementNhs = "ImprovementNhs";
			public static readonly string NewImprovementHs = "NewImprovementHs";
			public static readonly string NewImprovementNhs = "NewImprovementNhs";
			public static readonly string PersonalHs = "PersonalHs";
			public static readonly string PersonalNhs = "PersonalNhs";
			public static readonly string NewPersonalHs = "NewPersonalHs";
			public static readonly string NewPersonalNhs = "NewPersonalNhs";
			public static readonly string IncomeLand = "IncomeLand";
			public static readonly string LastAppraiserName = "LastAppraiserName";
			public static readonly string LastAppraisalDate = "LastAppraisalDate";
			public static readonly string NeighborhoodCode = "NeighborhoodCode";
			public static readonly string LargerTract = "LargerTract";
			public static readonly string IsTaxDeferred = "IsTaxDeferred";
			public static readonly string Name = "Name";
			public static readonly string Careof = "Careof";
			public static readonly string Street = "Street";
			public static readonly string StreetOverflow = "StreetOverflow";
			public static readonly string City = "City";
			public static readonly string State = "State";
			public static readonly string Zip5 = "Zip5";
			public static readonly string Zip4 = "Zip4";
			public static readonly string IsOwnerConfidential = "IsOwnerConfidential";
			public static readonly string TaxDeferralStartDate = "TaxDeferralStartDate";
			public static readonly string TaxDeferralEndDate = "TaxDeferralEndDate";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}

		static PAndAParcelOwnershipFileDataColumn()
		{
			_fields = new Dictionary<SubType, Dictionary<string, FileColumnDefinition>>
			{
				{ SubType.Default, GetDefaultSubTypeFields() },
				{ SubType.AddTaxDeferralDates, GetAddTaxDeferralDatesSubTypeFields() },
				{ SubType.IncreaseMortgageCodeLengthTo10, GetIncreaseMortgageCodeLengthTo10SubTypeFields() },
				{ SubType.IncreaseUserCode6LengthTo10, GetIncreaseUserCode6LengthTo10SubTypeFields() }
			};
		}

		private static Dictionary<string,FileColumnDefinition> GetDefaultSubTypeFields()
		{
			var columnDefinitions = GetDefaultColumnDefinitions();
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		private static FileColumnDefinition[] GetDefaultColumnDefinitions()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.Id, "id", 19, DataColumnContentType.Int, 1, 0),
				new FileColumnDefinition(FieldNames.PropertyType, "property_type", 1, DataColumnContentType.String, 20, 1),
				new FileColumnDefinition(FieldNames.ParcelId, "parcel_id", 19, DataColumnContentType.Int, 21, 2),
				new FileColumnDefinition(FieldNames.Account, "account", 24, DataColumnContentType.String, 40, 3),
				new FileColumnDefinition(FieldNames.OwnershipId, "ownership_id", 19, DataColumnContentType.Int, 64, 4),
				new FileColumnDefinition(FieldNames.OwnershipSequence, "ownership_sequence", 11, DataColumnContentType.Int, 83, 5),
				new FileColumnDefinition(FieldNames.OwnerId, "owner_id", 25, DataColumnContentType.String, 94, 6),
				new FileColumnDefinition(FieldNames.Interest, "interest", 18, DataColumnContentType.Decimal, 119, 7),
				new FileColumnDefinition(FieldNames.CeilingYear, "ceiling_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 137, 8),
				new FileColumnDefinition(FieldNames.CeilingTax, "ceiling_tax", 18, DataColumnContentType.Decimal, 148, 9),
				new FileColumnDefinition(FieldNames.HomesteadCode, "homestead_code", 5, DataColumnContentType.String, 166, 10),
				new FileColumnDefinition(FieldNames.HomesteadDate, "homestead_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 171, 11),
				new FileColumnDefinition(FieldNames.DisabledVeteranAmount, "disabled_veteran_amount", 11, DataColumnContentType.Decimal, 181, 12),
				new FileColumnDefinition(FieldNames.DisabledVeteranYear, "disabled_veteran_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 192, 13),
				new FileColumnDefinition(FieldNames.AgentCode, "agent_code", 10, DataColumnContentType.String, 203, 14),
				new FileColumnDefinition(FieldNames.CollectionAgentMailing, "collection_agent_mailing", 11, DataColumnContentType.String, 213, 15),
				new FileColumnDefinition(FieldNames.LocationCode, "location_code", 10, DataColumnContentType.String, 224, 16),
				new FileColumnDefinition(FieldNames.JurP1, "jurp1", 5, DataColumnContentType.String, 234, 17),
				new FileColumnDefinition(FieldNames.JurP2, "jurp2", 5, DataColumnContentType.String, 239, 18),
				new FileColumnDefinition(FieldNames.JurP3, "jurp3", 5, DataColumnContentType.String, 244, 19),
				new FileColumnDefinition(FieldNames.JurP4, "jurp4", 5, DataColumnContentType.String, 249, 20),
				new FileColumnDefinition(FieldNames.JurP5, "jurp5", 5, DataColumnContentType.String, 254, 21),
				new FileColumnDefinition(FieldNames.JurP6, "jurp6", 5, DataColumnContentType.String, 259, 22),
				new FileColumnDefinition(FieldNames.JurP7, "jurp7", 5, DataColumnContentType.String, 264, 23),
				new FileColumnDefinition(FieldNames.JurP8, "jurp8", 5, DataColumnContentType.String, 269, 24),
				new FileColumnDefinition(FieldNames.JurP9, "jurp9", 5, DataColumnContentType.String, 274, 25),
				new FileColumnDefinition(FieldNames.JurP10, "jurp10", 5, DataColumnContentType.String, 279, 26),
				new FileColumnDefinition(FieldNames.JurP11, "jurp11", 5, DataColumnContentType.String, 284, 27),
				new FileColumnDefinition(FieldNames.JurP12, "jurp12", 5, DataColumnContentType.String, 289, 28),
				new FileColumnDefinition(FieldNames.LeaseName, "lease_name", 30, DataColumnContentType.String, 294, 29),
				new FileColumnDefinition(FieldNames.LeaseType, "lease_type", 30, DataColumnContentType.String, 324, 30),
				new FileColumnDefinition(FieldNames.Description1, "description1", 50, DataColumnContentType.String, 354, 31),
				new FileColumnDefinition(FieldNames.Description2, "description2", 50, DataColumnContentType.String, 404, 32),
				new FileColumnDefinition(FieldNames.Description3, "description3", 50, DataColumnContentType.String, 454, 33),
				new FileColumnDefinition(FieldNames.Description4, "description4", 50, DataColumnContentType.String, 504, 34),
				new FileColumnDefinition(FieldNames.OperatorName, "operator_name", 35, DataColumnContentType.String, 554, 35),
				new FileColumnDefinition(FieldNames.RRCNumber, "rrc_number", 20, DataColumnContentType.String, 589, 36),
				new FileColumnDefinition(FieldNames.LeaseNumber, "lease_number", 15, DataColumnContentType.String, 609, 37),
				new FileColumnDefinition(FieldNames.InterestType, "interest_type", 20, DataColumnContentType.String, 624, 38),
				new FileColumnDefinition(FieldNames.DecimalInterest, "decimal_interest", 18, DataColumnContentType.Decimal, 644, 39),
				new FileColumnDefinition(FieldNames.IsExempt, "is_exempt", 1, DataColumnContentType.YN, 662, 40),
				new FileColumnDefinition(FieldNames.PropStreetNumber, "prop_street_number", 7, DataColumnContentType.String, 663, 41),
				new FileColumnDefinition(FieldNames.PropStreet, "prop_street", 24, DataColumnContentType.String, 670, 42),
				new FileColumnDefinition(FieldNames.PropStreetDir, "prop_street_dir", 3, DataColumnContentType.String, 694, 43),
				new FileColumnDefinition(FieldNames.PropCity, "prop_city", 21, DataColumnContentType.String, 697, 44),
				new FileColumnDefinition(FieldNames.PropState, "prop_state", 2, DataColumnContentType.String, 718, 45),
				new FileColumnDefinition(FieldNames.PropZip5, "prop_zip5", 5, DataColumnContentType.String, 720, 46),
				new FileColumnDefinition(FieldNames.PropZip4, "prop_zip4", 4, DataColumnContentType.String, 725, 47),
				new FileColumnDefinition(FieldNames.AbstractCode, "abstract_code", 2, DataColumnContentType.String, 729, 48),
				new FileColumnDefinition(FieldNames.AbstractSubdiv, "abstract_subdiv", 20, DataColumnContentType.String, 731, 49),
				new FileColumnDefinition(FieldNames.AbstractNumber, "abstract_number", 20, DataColumnContentType.String, 751, 50),
				new FileColumnDefinition(FieldNames.Block, "block", 8, DataColumnContentType.String, 771, 51),
				new FileColumnDefinition(FieldNames.TractLot, "tract_lot", 20, DataColumnContentType.String, 779, 52),
				new FileColumnDefinition(FieldNames.Legal1, "legal1", 50, DataColumnContentType.String, 799, 53),
				new FileColumnDefinition(FieldNames.Legal2, "legal2", 50, DataColumnContentType.String, 849, 54),
				new FileColumnDefinition(FieldNames.Legal3, "legal3", 50, DataColumnContentType.String, 899, 55),
				new FileColumnDefinition(FieldNames.Legal4, "legal4", 50, DataColumnContentType.String, 949, 56),
				new FileColumnDefinition(FieldNames.Acres, "acres", 18, DataColumnContentType.String, 999, 57),
				new FileColumnDefinition(FieldNames.PrimaryCategoryCode, "primary_category_code", 3, DataColumnContentType.String, 1017, 58),
				new FileColumnDefinition(FieldNames.SecondaryCategoryCode, "secondary_category_code", 3, DataColumnContentType.String, 1020, 59),
				new FileColumnDefinition(FieldNames.IsRendered, "is_rendered", 1, DataColumnContentType.YN, 1023, 60),
				new FileColumnDefinition(FieldNames.IsProtested, "is_protested", 1, DataColumnContentType.YN, 1024, 61),
				new FileColumnDefinition(FieldNames.Map1, "map1", 5, DataColumnContentType.String, 1025, 62),
				new FileColumnDefinition(FieldNames.Map2, "map2", 5, DataColumnContentType.String, 1030, 63),
				new FileColumnDefinition(FieldNames.MortgageCode, "mortgage_code", 5, DataColumnContentType.String, 1035, 64),
				new FileColumnDefinition(FieldNames.LoanNumber, "loan_number", 15, DataColumnContentType.String, 1040, 65),
				new FileColumnDefinition(FieldNames.RoadType, "road_type", 6, DataColumnContentType.String, 1055, 66),
				new FileColumnDefinition(FieldNames.UtilityType, "utility_type", 5, DataColumnContentType.String, 1061, 67),
				new FileColumnDefinition(FieldNames.HasLateAg, "has_late_ag", 1, DataColumnContentType.YN, 1066, 68),
				new FileColumnDefinition(FieldNames.MhLabel, "mh_label", 15, DataColumnContentType.String, 1067, 69),
				new FileColumnDefinition(FieldNames.MhSerialNumber, "mh_serial_number", 26, DataColumnContentType.String, 1082, 70),
				new FileColumnDefinition(FieldNames.MhModelName, "mh_model_name", 20, DataColumnContentType.String, 1108, 71),
				new FileColumnDefinition(FieldNames.NoticeDate, "notice_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1128, 72),
				new FileColumnDefinition(FieldNames.UserCode1, "user_code1", 5, DataColumnContentType.String, 1138, 73),
				new FileColumnDefinition(FieldNames.UserCode2, "user_code2", 5, DataColumnContentType.String, 1143, 74),
				new FileColumnDefinition(FieldNames.UserCode3, "user_code3", 5, DataColumnContentType.String, 1148, 75),
				new FileColumnDefinition(FieldNames.UserCode4, "user_code4", 5, DataColumnContentType.String, 1153, 76),
				new FileColumnDefinition(FieldNames.UserCode5, "user_code5", 5, DataColumnContentType.String, 1158, 77),
				new FileColumnDefinition(FieldNames.UserCode6, "user_code6", 5, DataColumnContentType.String, 1163, 78),
				new FileColumnDefinition(FieldNames.PollutionControl, "pollution_control", 19, DataColumnContentType.String, 1168, 79),
				new FileColumnDefinition(FieldNames.PrintNoticeYear, "print_notice_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 1187, 80),
				new FileColumnDefinition(FieldNames.HasAbatement, "has_abatement", 1, DataColumnContentType.OptionalYN, 1198, 81),
				new FileColumnDefinition(FieldNames.UserNotes, "user_notes", 30, DataColumnContentType.String, 1199, 82),
				new FileColumnDefinition(FieldNames.DBA, "dba", 50, DataColumnContentType.String, 1229, 83),
				new FileColumnDefinition(FieldNames.IsCrossOver, "is_crossover", 1, DataColumnContentType.OptionalYN, 1279, 84),
				new FileColumnDefinition(FieldNames.CapYear, "cap_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 1280, 85),
				new FileColumnDefinition(FieldNames.CapValue, "cap_value", 11, DataColumnContentType.Decimal, 1291, 86),
				new FileColumnDefinition(FieldNames.IsCapFrozen, "is_cap_frozen", 1, DataColumnContentType.OptionalYN, 1302, 87),
				new FileColumnDefinition(FieldNames.IsCapOverride, "is_cap_override", 1, DataColumnContentType.OptionalYN, 1303, 88),
				new FileColumnDefinition(FieldNames.LastAppraisalYear, "last_appraisal_year", 19, DataColumnContentType.YearOrZeroesWith15LeadingZeroes, 1304, 89),
				new FileColumnDefinition(FieldNames.IsValueOverridden, "is_value_overridden", 1, DataColumnContentType.YN, 1323, 90),
				new FileColumnDefinition(FieldNames.LandHs, "land_hs", 11, DataColumnContentType.String, 1324, 91),
				new FileColumnDefinition(FieldNames.LandNhs, "land_nhs", 11, DataColumnContentType.String, 1335, 92),
				new FileColumnDefinition(FieldNames.IncomeImprovement, "income_improvement", 11, DataColumnContentType.String, 1346, 93),
				new FileColumnDefinition(FieldNames.LandProductivityMarket, "land_productivity_market", 11, DataColumnContentType.String, 1357, 94),
				new FileColumnDefinition(FieldNames.Land1d1, "land_1d1", 11, DataColumnContentType.String, 1368, 95),
				new FileColumnDefinition(FieldNames.Land1d, "land_1d", 11, DataColumnContentType.String, 1379, 96),
				new FileColumnDefinition(FieldNames.LandTimber, "land_timber", 11, DataColumnContentType.String, 1390, 97),
				new FileColumnDefinition(FieldNames.ImprovementHs, "improvement_hs", 11, DataColumnContentType.String, 1401, 98),
				new FileColumnDefinition(FieldNames.ImprovementNhs, "improvement_nhs", 11, DataColumnContentType.String, 1412, 99),
				new FileColumnDefinition(FieldNames.NewImprovementHs, "new_improvement_hs", 11, DataColumnContentType.String, 1423, 100),
				new FileColumnDefinition(FieldNames.NewImprovementNhs, "new_improvement_nhs", 11, DataColumnContentType.String, 1434, 101),
				new FileColumnDefinition(FieldNames.PersonalHs, "personal_hs", 11, DataColumnContentType.String, 1445, 102),
				new FileColumnDefinition(FieldNames.PersonalNhs, "personal_nhs", 11, DataColumnContentType.String, 1456, 103),
				new FileColumnDefinition(FieldNames.NewPersonalHs, "new_personal_hs", 11, DataColumnContentType.String, 1467, 104),
				new FileColumnDefinition(FieldNames.NewPersonalNhs, "new_personal_nhs", 11, DataColumnContentType.String, 1478, 105),
				new FileColumnDefinition(FieldNames.IncomeLand, "income_land", 11, DataColumnContentType.String, 1489, 106),
				new FileColumnDefinition(FieldNames.LastAppraiserName, "last_appraiser_name", 10, DataColumnContentType.String, 1500, 107),
				new FileColumnDefinition(FieldNames.LastAppraisalDate, "last_appraisal_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1510, 108),
				new FileColumnDefinition(FieldNames.NeighborhoodCode, "neighborhood_code", 10, DataColumnContentType.String, 1520, 109),
				new FileColumnDefinition(FieldNames.LargerTract, "larger_tract", 18, DataColumnContentType.String, 1530, 110),
				new FileColumnDefinition(FieldNames.IsTaxDeferred, "is_tax_deferred", 1, DataColumnContentType.YN, 1548, 111),
				new FileColumnDefinition(FieldNames.Name, "name", 50, DataColumnContentType.String, 1549, 112),
				new FileColumnDefinition(FieldNames.Careof, "careof", 50, DataColumnContentType.String, 1599, 113),
				new FileColumnDefinition(FieldNames.Street, "street", 35, DataColumnContentType.String, 1649, 114),
				new FileColumnDefinition(FieldNames.StreetOverflow, "street_overflow", 35, DataColumnContentType.String, 1684, 115),
				new FileColumnDefinition(FieldNames.City, "city", 21, DataColumnContentType.String, 1719, 116),
				new FileColumnDefinition(FieldNames.State, "state", 2, DataColumnContentType.String, 1740, 117),
				new FileColumnDefinition(FieldNames.Zip5, "zip5", 5, DataColumnContentType.String, 1742, 118),
				new FileColumnDefinition(FieldNames.Zip4, "zip4", 4, DataColumnContentType.String, 1747, 119),
				new FileColumnDefinition(FieldNames.IsOwnerConfidential, "is_owner_confidential", 1, DataColumnContentType.YN, 1751, 120),
			};
			return columnDefinitions;
		}

		private static Dictionary<string,FileColumnDefinition> GetAddTaxDeferralDatesSubTypeFields()
		{
			var columnDefinitions = GetDefaultColumnDefinitions().Concat(new[]
			{
				new FileColumnDefinition(FieldNames.TaxDeferralStartDate, "tax_deferral_start_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1752, 122),
				new FileColumnDefinition(FieldNames.TaxDeferralEndDate, "tax_deferral_end_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1762, 123),
			}).ToArray();

			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		private static Dictionary<string,FileColumnDefinition> GetIncreaseMortgageCodeLengthTo10SubTypeFields()
		{
            var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.Id, "id", 19, DataColumnContentType.Int, 1, 0),
				new FileColumnDefinition(FieldNames.PropertyType, "property_type", 1, DataColumnContentType.String, 20, 1),
				new FileColumnDefinition(FieldNames.ParcelId, "parcel_id", 19, DataColumnContentType.Int, 21, 2),
				new FileColumnDefinition(FieldNames.Account, "account", 24, DataColumnContentType.String, 40, 3),
				new FileColumnDefinition(FieldNames.OwnershipId, "ownership_id", 19, DataColumnContentType.Int, 64, 4),
				new FileColumnDefinition(FieldNames.OwnershipSequence, "ownership_sequence", 11, DataColumnContentType.Int, 83, 5),
				new FileColumnDefinition(FieldNames.OwnerId, "owner_id", 25, DataColumnContentType.String, 94, 6),
				new FileColumnDefinition(FieldNames.Interest, "interest", 18, DataColumnContentType.Decimal, 119, 7),
				new FileColumnDefinition(FieldNames.CeilingYear, "ceiling_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 137, 8),
				new FileColumnDefinition(FieldNames.CeilingTax, "ceiling_tax", 18, DataColumnContentType.Decimal, 148, 9),
				new FileColumnDefinition(FieldNames.HomesteadCode, "homestead_code", 5, DataColumnContentType.String, 166, 10),
				new FileColumnDefinition(FieldNames.HomesteadDate, "homestead_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 171, 11),
				new FileColumnDefinition(FieldNames.DisabledVeteranAmount, "disabled_veteran_amount", 11, DataColumnContentType.Decimal, 181, 12),
				new FileColumnDefinition(FieldNames.DisabledVeteranYear, "disabled_veteran_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 192, 13),
				new FileColumnDefinition(FieldNames.AgentCode, "agent_code", 10, DataColumnContentType.String, 203, 14),
				new FileColumnDefinition(FieldNames.CollectionAgentMailing, "collection_agent_mailing", 11, DataColumnContentType.String, 213, 15),
				new FileColumnDefinition(FieldNames.LocationCode, "location_code", 10, DataColumnContentType.String, 224, 16),
				new FileColumnDefinition(FieldNames.JurP1, "jurp1", 5, DataColumnContentType.String, 234, 17),
				new FileColumnDefinition(FieldNames.JurP2, "jurp2", 5, DataColumnContentType.String, 239, 18),
				new FileColumnDefinition(FieldNames.JurP3, "jurp3", 5, DataColumnContentType.String, 244, 19),
				new FileColumnDefinition(FieldNames.JurP4, "jurp4", 5, DataColumnContentType.String, 249, 20),
				new FileColumnDefinition(FieldNames.JurP5, "jurp5", 5, DataColumnContentType.String, 254, 21),
				new FileColumnDefinition(FieldNames.JurP6, "jurp6", 5, DataColumnContentType.String, 259, 22),
				new FileColumnDefinition(FieldNames.JurP7, "jurp7", 5, DataColumnContentType.String, 264, 23),
				new FileColumnDefinition(FieldNames.JurP8, "jurp8", 5, DataColumnContentType.String, 269, 24),
				new FileColumnDefinition(FieldNames.JurP9, "jurp9", 5, DataColumnContentType.String, 274, 25),
				new FileColumnDefinition(FieldNames.JurP10, "jurp10", 5, DataColumnContentType.String, 279, 26),
				new FileColumnDefinition(FieldNames.JurP11, "jurp11", 5, DataColumnContentType.String, 284, 27),
				new FileColumnDefinition(FieldNames.JurP12, "jurp12", 5, DataColumnContentType.String, 289, 28),
				new FileColumnDefinition(FieldNames.LeaseName, "lease_name", 30, DataColumnContentType.String, 294, 29),
				new FileColumnDefinition(FieldNames.LeaseType, "lease_type", 30, DataColumnContentType.String, 324, 30),
				new FileColumnDefinition(FieldNames.Description1, "description1", 50, DataColumnContentType.String, 354, 31),
				new FileColumnDefinition(FieldNames.Description2, "description2", 50, DataColumnContentType.String, 404, 32),
				new FileColumnDefinition(FieldNames.Description3, "description3", 50, DataColumnContentType.String, 454, 33),
				new FileColumnDefinition(FieldNames.Description4, "description4", 50, DataColumnContentType.String, 504, 34),
				new FileColumnDefinition(FieldNames.OperatorName, "operator_name", 35, DataColumnContentType.String, 554, 35),
				new FileColumnDefinition(FieldNames.RRCNumber, "rrc_number", 20, DataColumnContentType.String, 589, 36),
				new FileColumnDefinition(FieldNames.LeaseNumber, "lease_number", 15, DataColumnContentType.String, 609, 37),
				new FileColumnDefinition(FieldNames.InterestType, "interest_type", 20, DataColumnContentType.String, 624, 38),
				new FileColumnDefinition(FieldNames.DecimalInterest, "decimal_interest", 18, DataColumnContentType.Decimal, 644, 39),
				new FileColumnDefinition(FieldNames.IsExempt, "is_exempt", 1, DataColumnContentType.YN, 662, 40),
				new FileColumnDefinition(FieldNames.PropStreetNumber, "prop_street_number", 7, DataColumnContentType.String, 663, 41),
				new FileColumnDefinition(FieldNames.PropStreet, "prop_street", 24, DataColumnContentType.String, 670, 42),
				new FileColumnDefinition(FieldNames.PropStreetDir, "prop_street_dir", 3, DataColumnContentType.String, 694, 43),
				new FileColumnDefinition(FieldNames.PropCity, "prop_city", 21, DataColumnContentType.String, 697, 44),
				new FileColumnDefinition(FieldNames.PropState, "prop_state", 2, DataColumnContentType.String, 718, 45),
				new FileColumnDefinition(FieldNames.PropZip5, "prop_zip5", 5, DataColumnContentType.String, 720, 46),
				new FileColumnDefinition(FieldNames.PropZip4, "prop_zip4", 4, DataColumnContentType.String, 725, 47),
				new FileColumnDefinition(FieldNames.AbstractCode, "abstract_code", 2, DataColumnContentType.String, 729, 48),
				new FileColumnDefinition(FieldNames.AbstractSubdiv, "abstract_subdiv", 20, DataColumnContentType.String, 731, 49),
				new FileColumnDefinition(FieldNames.AbstractNumber, "abstract_number", 20, DataColumnContentType.String, 751, 50),
				new FileColumnDefinition(FieldNames.Block, "block", 8, DataColumnContentType.String, 771, 51),
				new FileColumnDefinition(FieldNames.TractLot, "tract_lot", 20, DataColumnContentType.String, 779, 52),
				new FileColumnDefinition(FieldNames.Legal1, "legal1", 50, DataColumnContentType.String, 799, 53),
				new FileColumnDefinition(FieldNames.Legal2, "legal2", 50, DataColumnContentType.String, 849, 54),
				new FileColumnDefinition(FieldNames.Legal3, "legal3", 50, DataColumnContentType.String, 899, 55),
				new FileColumnDefinition(FieldNames.Legal4, "legal4", 50, DataColumnContentType.String, 949, 56),
				new FileColumnDefinition(FieldNames.Acres, "acres", 18, DataColumnContentType.String, 999, 57),
				new FileColumnDefinition(FieldNames.PrimaryCategoryCode, "primary_category_code", 3, DataColumnContentType.String, 1017, 58),
				new FileColumnDefinition(FieldNames.SecondaryCategoryCode, "secondary_category_code", 3, DataColumnContentType.String, 1020, 59),
				new FileColumnDefinition(FieldNames.IsRendered, "is_rendered", 1, DataColumnContentType.YN, 1023, 60),
				new FileColumnDefinition(FieldNames.IsProtested, "is_protested", 1, DataColumnContentType.YN, 1024, 61),
				new FileColumnDefinition(FieldNames.Map1, "map1", 5, DataColumnContentType.String, 1025, 62),
				new FileColumnDefinition(FieldNames.Map2, "map2", 5, DataColumnContentType.String, 1030, 63),
				new FileColumnDefinition(FieldNames.MortgageCode, "mortgage_code", 10, DataColumnContentType.String, 1035, 64),
				new FileColumnDefinition(FieldNames.LoanNumber, "loan_number", 15, DataColumnContentType.String, 1045, 65),
				new FileColumnDefinition(FieldNames.RoadType, "road_type", 6, DataColumnContentType.String, 1060, 66),
				new FileColumnDefinition(FieldNames.UtilityType, "utility_type", 5, DataColumnContentType.String, 1066, 67),
				new FileColumnDefinition(FieldNames.HasLateAg, "has_late_ag", 1, DataColumnContentType.YN, 1071, 68),
				new FileColumnDefinition(FieldNames.MhLabel, "mh_label", 15, DataColumnContentType.String, 1072, 69),
				new FileColumnDefinition(FieldNames.MhSerialNumber, "mh_serial_number", 26, DataColumnContentType.String, 1087, 70),
				new FileColumnDefinition(FieldNames.MhModelName, "mh_model_name", 20, DataColumnContentType.String, 1113, 71),
				new FileColumnDefinition(FieldNames.NoticeDate, "notice_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1133, 72),
				new FileColumnDefinition(FieldNames.UserCode1, "user_code1", 5, DataColumnContentType.String, 1143, 73),
				new FileColumnDefinition(FieldNames.UserCode2, "user_code2", 5, DataColumnContentType.String, 1148, 74),
				new FileColumnDefinition(FieldNames.UserCode3, "user_code3", 5, DataColumnContentType.String, 1153, 75),
				new FileColumnDefinition(FieldNames.UserCode4, "user_code4", 5, DataColumnContentType.String, 1158, 76),
				new FileColumnDefinition(FieldNames.UserCode5, "user_code5", 5, DataColumnContentType.String, 1163, 77),
				new FileColumnDefinition(FieldNames.UserCode6, "user_code6", 5, DataColumnContentType.String, 1168, 78),
				new FileColumnDefinition(FieldNames.PollutionControl, "pollution_control", 19, DataColumnContentType.String, 1173, 79),
				new FileColumnDefinition(FieldNames.PrintNoticeYear, "print_notice_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 1192, 80),
				new FileColumnDefinition(FieldNames.HasAbatement, "has_abatement", 1, DataColumnContentType.OptionalYN, 1203, 81),
				new FileColumnDefinition(FieldNames.UserNotes, "user_notes", 30, DataColumnContentType.String, 1204, 82),
				new FileColumnDefinition(FieldNames.DBA, "dba", 50, DataColumnContentType.String, 1234, 83),
				new FileColumnDefinition(FieldNames.IsCrossOver, "is_crossover", 1, DataColumnContentType.OptionalYN, 1284, 84),
				new FileColumnDefinition(FieldNames.CapYear, "cap_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 1285, 85),
				new FileColumnDefinition(FieldNames.CapValue, "cap_value", 11, DataColumnContentType.Decimal, 1296, 86),
				new FileColumnDefinition(FieldNames.IsCapFrozen, "is_cap_frozen", 1, DataColumnContentType.OptionalYN, 1307, 87),
				new FileColumnDefinition(FieldNames.IsCapOverride, "is_cap_override", 1, DataColumnContentType.OptionalYN, 1308, 88),
				new FileColumnDefinition(FieldNames.LastAppraisalYear, "last_appraisal_year", 19, DataColumnContentType.YearOrZeroesWith15LeadingZeroes, 1309, 89),
				new FileColumnDefinition(FieldNames.IsValueOverridden, "is_value_overridden", 1, DataColumnContentType.YN, 1328, 90),
				new FileColumnDefinition(FieldNames.LandHs, "land_hs", 11, DataColumnContentType.String, 1329, 91),
				new FileColumnDefinition(FieldNames.LandNhs, "land_nhs", 11, DataColumnContentType.String, 1340, 92),
				new FileColumnDefinition(FieldNames.IncomeImprovement, "income_improvement", 11, DataColumnContentType.String, 1351, 93),
				new FileColumnDefinition(FieldNames.LandProductivityMarket, "land_productivity_market", 11, DataColumnContentType.String, 1362, 94),
				new FileColumnDefinition(FieldNames.Land1d1, "land_1d1", 11, DataColumnContentType.String, 1373, 95),
				new FileColumnDefinition(FieldNames.Land1d, "land_1d", 11, DataColumnContentType.String, 1384, 96),
				new FileColumnDefinition(FieldNames.LandTimber, "land_timber", 11, DataColumnContentType.String, 1395, 97),
				new FileColumnDefinition(FieldNames.ImprovementHs, "improvement_hs", 11, DataColumnContentType.String, 1406, 98),
				new FileColumnDefinition(FieldNames.ImprovementNhs, "improvement_nhs", 11, DataColumnContentType.String, 1417, 99),
				new FileColumnDefinition(FieldNames.NewImprovementHs, "new_improvement_hs", 11, DataColumnContentType.String, 1428, 100),
				new FileColumnDefinition(FieldNames.NewImprovementNhs, "new_improvement_nhs", 11, DataColumnContentType.String, 1439, 101),
				new FileColumnDefinition(FieldNames.PersonalHs, "personal_hs", 11, DataColumnContentType.String, 1450, 102),
				new FileColumnDefinition(FieldNames.PersonalNhs, "personal_nhs", 11, DataColumnContentType.String, 1461, 103),
				new FileColumnDefinition(FieldNames.NewPersonalHs, "new_personal_hs", 11, DataColumnContentType.String, 1472, 104),
				new FileColumnDefinition(FieldNames.NewPersonalNhs, "new_personal_nhs", 11, DataColumnContentType.String, 1483, 105),
				new FileColumnDefinition(FieldNames.IncomeLand, "income_land", 11, DataColumnContentType.String, 1494, 106),
				new FileColumnDefinition(FieldNames.LastAppraiserName, "last_appraiser_name", 10, DataColumnContentType.String, 1505, 107),
				new FileColumnDefinition(FieldNames.LastAppraisalDate, "last_appraisal_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1515, 108),
				new FileColumnDefinition(FieldNames.NeighborhoodCode, "neighborhood_code", 10, DataColumnContentType.String, 1525, 109),
				new FileColumnDefinition(FieldNames.LargerTract, "larger_tract", 18, DataColumnContentType.String, 1535, 110),
				new FileColumnDefinition(FieldNames.IsTaxDeferred, "is_tax_deferred", 1, DataColumnContentType.YN, 1553, 111),
				new FileColumnDefinition(FieldNames.Name, "name", 50, DataColumnContentType.String, 1554, 112),
				new FileColumnDefinition(FieldNames.Careof, "careof", 50, DataColumnContentType.String, 1604, 113),
				new FileColumnDefinition(FieldNames.Street, "street", 35, DataColumnContentType.String, 1654, 114),
				new FileColumnDefinition(FieldNames.StreetOverflow, "street_overflow", 35, DataColumnContentType.String, 1689, 115),
				new FileColumnDefinition(FieldNames.City, "city", 21, DataColumnContentType.String, 1724, 116),
				new FileColumnDefinition(FieldNames.State, "state", 2, DataColumnContentType.String, 1745, 117),
				new FileColumnDefinition(FieldNames.Zip5, "zip5", 5, DataColumnContentType.String, 1747, 118),
				new FileColumnDefinition(FieldNames.Zip4, "zip4", 4, DataColumnContentType.String, 1752, 119),
				new FileColumnDefinition(FieldNames.IsOwnerConfidential, "is_owner_confidential", 1, DataColumnContentType.YN, 1756, 120),
				new FileColumnDefinition(FieldNames.TaxDeferralStartDate, "tax_deferral_start_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1757, 122),
				new FileColumnDefinition(FieldNames.TaxDeferralEndDate, "tax_deferral_end_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1767, 123),
			};

			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}
		private static Dictionary<string,FileColumnDefinition> GetIncreaseUserCode6LengthTo10SubTypeFields()
		{
            var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.Id, "id", 19, DataColumnContentType.Int, 1, 0),
				new FileColumnDefinition(FieldNames.PropertyType, "property_type", 1, DataColumnContentType.String, 20, 1),
				new FileColumnDefinition(FieldNames.ParcelId, "parcel_id", 19, DataColumnContentType.Int, 21, 2),
				new FileColumnDefinition(FieldNames.Account, "account", 24, DataColumnContentType.String, 40, 3),
				new FileColumnDefinition(FieldNames.OwnershipId, "ownership_id", 19, DataColumnContentType.Int, 64, 4),
				new FileColumnDefinition(FieldNames.OwnershipSequence, "ownership_sequence", 11, DataColumnContentType.Int, 83, 5),
				new FileColumnDefinition(FieldNames.OwnerId, "owner_id", 25, DataColumnContentType.String, 94, 6),
				new FileColumnDefinition(FieldNames.Interest, "interest", 18, DataColumnContentType.Decimal, 119, 7),
				new FileColumnDefinition(FieldNames.CeilingYear, "ceiling_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 137, 8),
				new FileColumnDefinition(FieldNames.CeilingTax, "ceiling_tax", 18, DataColumnContentType.Decimal, 148, 9),
				new FileColumnDefinition(FieldNames.HomesteadCode, "homestead_code", 5, DataColumnContentType.String, 166, 10),
				new FileColumnDefinition(FieldNames.HomesteadDate, "homestead_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 171, 11),
				new FileColumnDefinition(FieldNames.DisabledVeteranAmount, "disabled_veteran_amount", 11, DataColumnContentType.Decimal, 181, 12),
				new FileColumnDefinition(FieldNames.DisabledVeteranYear, "disabled_veteran_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 192, 13),
				new FileColumnDefinition(FieldNames.AgentCode, "agent_code", 10, DataColumnContentType.String, 203, 14),
				new FileColumnDefinition(FieldNames.CollectionAgentMailing, "collection_agent_mailing", 11, DataColumnContentType.String, 213, 15),
				new FileColumnDefinition(FieldNames.LocationCode, "location_code", 10, DataColumnContentType.String, 224, 16),
				new FileColumnDefinition(FieldNames.JurP1, "jurp1", 5, DataColumnContentType.String, 234, 17),
				new FileColumnDefinition(FieldNames.JurP2, "jurp2", 5, DataColumnContentType.String, 239, 18),
				new FileColumnDefinition(FieldNames.JurP3, "jurp3", 5, DataColumnContentType.String, 244, 19),
				new FileColumnDefinition(FieldNames.JurP4, "jurp4", 5, DataColumnContentType.String, 249, 20),
				new FileColumnDefinition(FieldNames.JurP5, "jurp5", 5, DataColumnContentType.String, 254, 21),
				new FileColumnDefinition(FieldNames.JurP6, "jurp6", 5, DataColumnContentType.String, 259, 22),
				new FileColumnDefinition(FieldNames.JurP7, "jurp7", 5, DataColumnContentType.String, 264, 23),
				new FileColumnDefinition(FieldNames.JurP8, "jurp8", 5, DataColumnContentType.String, 269, 24),
				new FileColumnDefinition(FieldNames.JurP9, "jurp9", 5, DataColumnContentType.String, 274, 25),
				new FileColumnDefinition(FieldNames.JurP10, "jurp10", 5, DataColumnContentType.String, 279, 26),
				new FileColumnDefinition(FieldNames.JurP11, "jurp11", 5, DataColumnContentType.String, 284, 27),
				new FileColumnDefinition(FieldNames.JurP12, "jurp12", 5, DataColumnContentType.String, 289, 28),
				new FileColumnDefinition(FieldNames.LeaseName, "lease_name", 30, DataColumnContentType.String, 294, 29),
				new FileColumnDefinition(FieldNames.LeaseType, "lease_type", 30, DataColumnContentType.String, 324, 30),
				new FileColumnDefinition(FieldNames.Description1, "description1", 50, DataColumnContentType.String, 354, 31),
				new FileColumnDefinition(FieldNames.Description2, "description2", 50, DataColumnContentType.String, 404, 32),
				new FileColumnDefinition(FieldNames.Description3, "description3", 50, DataColumnContentType.String, 454, 33),
				new FileColumnDefinition(FieldNames.Description4, "description4", 50, DataColumnContentType.String, 504, 34),
				new FileColumnDefinition(FieldNames.OperatorName, "operator_name", 35, DataColumnContentType.String, 554, 35),
				new FileColumnDefinition(FieldNames.RRCNumber, "rrc_number", 20, DataColumnContentType.String, 589, 36),
				new FileColumnDefinition(FieldNames.LeaseNumber, "lease_number", 15, DataColumnContentType.String, 609, 37),
				new FileColumnDefinition(FieldNames.InterestType, "interest_type", 20, DataColumnContentType.String, 624, 38),
				new FileColumnDefinition(FieldNames.DecimalInterest, "decimal_interest", 18, DataColumnContentType.Decimal, 644, 39),
				new FileColumnDefinition(FieldNames.IsExempt, "is_exempt", 1, DataColumnContentType.YN, 662, 40),
				new FileColumnDefinition(FieldNames.PropStreetNumber, "prop_street_number", 7, DataColumnContentType.String, 663, 41),
				new FileColumnDefinition(FieldNames.PropStreet, "prop_street", 24, DataColumnContentType.String, 670, 42),
				new FileColumnDefinition(FieldNames.PropStreetDir, "prop_street_dir", 3, DataColumnContentType.String, 694, 43),
				new FileColumnDefinition(FieldNames.PropCity, "prop_city", 21, DataColumnContentType.String, 697, 44),
				new FileColumnDefinition(FieldNames.PropState, "prop_state", 2, DataColumnContentType.String, 718, 45),
				new FileColumnDefinition(FieldNames.PropZip5, "prop_zip5", 5, DataColumnContentType.String, 720, 46),
				new FileColumnDefinition(FieldNames.PropZip4, "prop_zip4", 4, DataColumnContentType.String, 725, 47),
				new FileColumnDefinition(FieldNames.AbstractCode, "abstract_code", 2, DataColumnContentType.String, 729, 48),
				new FileColumnDefinition(FieldNames.AbstractSubdiv, "abstract_subdiv", 20, DataColumnContentType.String, 731, 49),
				new FileColumnDefinition(FieldNames.AbstractNumber, "abstract_number", 20, DataColumnContentType.String, 751, 50),
				new FileColumnDefinition(FieldNames.Block, "block", 8, DataColumnContentType.String, 771, 51),
				new FileColumnDefinition(FieldNames.TractLot, "tract_lot", 20, DataColumnContentType.String, 779, 52),
				new FileColumnDefinition(FieldNames.Legal1, "legal1", 50, DataColumnContentType.String, 799, 53),
				new FileColumnDefinition(FieldNames.Legal2, "legal2", 50, DataColumnContentType.String, 849, 54),
				new FileColumnDefinition(FieldNames.Legal3, "legal3", 50, DataColumnContentType.String, 899, 55),
				new FileColumnDefinition(FieldNames.Legal4, "legal4", 50, DataColumnContentType.String, 949, 56),
				new FileColumnDefinition(FieldNames.Acres, "acres", 18, DataColumnContentType.String, 999, 57),
				new FileColumnDefinition(FieldNames.PrimaryCategoryCode, "primary_category_code", 3, DataColumnContentType.String, 1017, 58),
				new FileColumnDefinition(FieldNames.SecondaryCategoryCode, "secondary_category_code", 3, DataColumnContentType.String, 1020, 59),
				new FileColumnDefinition(FieldNames.IsRendered, "is_rendered", 1, DataColumnContentType.YN, 1023, 60),
				new FileColumnDefinition(FieldNames.IsProtested, "is_protested", 1, DataColumnContentType.YN, 1024, 61),
				new FileColumnDefinition(FieldNames.Map1, "map1", 5, DataColumnContentType.String, 1025, 62),
				new FileColumnDefinition(FieldNames.Map2, "map2", 5, DataColumnContentType.String, 1030, 63),
				new FileColumnDefinition(FieldNames.MortgageCode, "mortgage_code", 10, DataColumnContentType.String, 1035, 64),
				new FileColumnDefinition(FieldNames.LoanNumber, "loan_number", 15, DataColumnContentType.String, 1045, 65),
				new FileColumnDefinition(FieldNames.RoadType, "road_type", 6, DataColumnContentType.String, 1060, 66),
				new FileColumnDefinition(FieldNames.UtilityType, "utility_type", 5, DataColumnContentType.String, 1066, 67),
				new FileColumnDefinition(FieldNames.HasLateAg, "has_late_ag", 1, DataColumnContentType.YN, 1071, 68),
				new FileColumnDefinition(FieldNames.MhLabel, "mh_label", 15, DataColumnContentType.String, 1072, 69),
				new FileColumnDefinition(FieldNames.MhSerialNumber, "mh_serial_number", 26, DataColumnContentType.String, 1087, 70),
				new FileColumnDefinition(FieldNames.MhModelName, "mh_model_name", 20, DataColumnContentType.String, 1113, 71),
				new FileColumnDefinition(FieldNames.NoticeDate, "notice_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1133, 72),
				new FileColumnDefinition(FieldNames.UserCode1, "user_code1", 5, DataColumnContentType.String, 1143, 73),
				new FileColumnDefinition(FieldNames.UserCode2, "user_code2", 5, DataColumnContentType.String, 1148, 74),
				new FileColumnDefinition(FieldNames.UserCode3, "user_code3", 5, DataColumnContentType.String, 1153, 75),
				new FileColumnDefinition(FieldNames.UserCode4, "user_code4", 5, DataColumnContentType.String, 1158, 76),
				new FileColumnDefinition(FieldNames.UserCode5, "user_code5", 5, DataColumnContentType.String, 1163, 77),
				new FileColumnDefinition(FieldNames.UserCode6, "user_code6", 10, DataColumnContentType.String, 1168, 78),
				new FileColumnDefinition(FieldNames.PollutionControl, "pollution_control", 19, DataColumnContentType.String, 1178, 79),
				new FileColumnDefinition(FieldNames.PrintNoticeYear, "print_notice_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 1197, 80),
				new FileColumnDefinition(FieldNames.HasAbatement, "has_abatement", 1, DataColumnContentType.OptionalYN, 1208, 81),
				new FileColumnDefinition(FieldNames.UserNotes, "user_notes", 30, DataColumnContentType.String, 1209, 82),
				new FileColumnDefinition(FieldNames.DBA, "dba", 50, DataColumnContentType.String, 1239, 83),
				new FileColumnDefinition(FieldNames.IsCrossOver, "is_crossover", 1, DataColumnContentType.OptionalYN, 1289, 84),
				new FileColumnDefinition(FieldNames.CapYear, "cap_year", 11, DataColumnContentType.YearOrZeroesWith7LeadingZeroes, 1290, 85),
				new FileColumnDefinition(FieldNames.CapValue, "cap_value", 11, DataColumnContentType.Decimal, 1301, 86),
				new FileColumnDefinition(FieldNames.IsCapFrozen, "is_cap_frozen", 1, DataColumnContentType.OptionalYN, 1312, 87),
				new FileColumnDefinition(FieldNames.IsCapOverride, "is_cap_override", 1, DataColumnContentType.OptionalYN, 1313, 88),
				new FileColumnDefinition(FieldNames.LastAppraisalYear, "last_appraisal_year", 19, DataColumnContentType.YearOrZeroesWith15LeadingZeroes, 1314, 89),
				new FileColumnDefinition(FieldNames.IsValueOverridden, "is_value_overridden", 1, DataColumnContentType.YN, 1333, 90),
				new FileColumnDefinition(FieldNames.LandHs, "land_hs", 11, DataColumnContentType.String, 1334, 91),
				new FileColumnDefinition(FieldNames.LandNhs, "land_nhs", 11, DataColumnContentType.String, 1345, 92),
				new FileColumnDefinition(FieldNames.IncomeImprovement, "income_improvement", 11, DataColumnContentType.String, 1356, 93),
				new FileColumnDefinition(FieldNames.LandProductivityMarket, "land_productivity_market", 11, DataColumnContentType.String, 1367, 94),
				new FileColumnDefinition(FieldNames.Land1d1, "land_1d1", 11, DataColumnContentType.String, 1378, 95),
				new FileColumnDefinition(FieldNames.Land1d, "land_1d", 11, DataColumnContentType.String, 1389, 96),
				new FileColumnDefinition(FieldNames.LandTimber, "land_timber", 11, DataColumnContentType.String, 1400, 97),
				new FileColumnDefinition(FieldNames.ImprovementHs, "improvement_hs", 11, DataColumnContentType.String, 1411, 98),
				new FileColumnDefinition(FieldNames.ImprovementNhs, "improvement_nhs", 11, DataColumnContentType.String, 1422, 99),
				new FileColumnDefinition(FieldNames.NewImprovementHs, "new_improvement_hs", 11, DataColumnContentType.String, 1433, 100),
				new FileColumnDefinition(FieldNames.NewImprovementNhs, "new_improvement_nhs", 11, DataColumnContentType.String, 1444, 101),
				new FileColumnDefinition(FieldNames.PersonalHs, "personal_hs", 11, DataColumnContentType.String, 1455, 102),
				new FileColumnDefinition(FieldNames.PersonalNhs, "personal_nhs", 11, DataColumnContentType.String, 1466, 103),
				new FileColumnDefinition(FieldNames.NewPersonalHs, "new_personal_hs", 11, DataColumnContentType.String, 1477, 104),
				new FileColumnDefinition(FieldNames.NewPersonalNhs, "new_personal_nhs", 11, DataColumnContentType.String, 1488, 105),
				new FileColumnDefinition(FieldNames.IncomeLand, "income_land", 11, DataColumnContentType.String, 1499, 106),
				new FileColumnDefinition(FieldNames.LastAppraiserName, "last_appraiser_name", 10, DataColumnContentType.String, 1510, 107),
				new FileColumnDefinition(FieldNames.LastAppraisalDate, "last_appraisal_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1520, 108),
				new FileColumnDefinition(FieldNames.NeighborhoodCode, "neighborhood_code", 10, DataColumnContentType.String, 1530, 109),
				new FileColumnDefinition(FieldNames.LargerTract, "larger_tract", 18, DataColumnContentType.String, 1540, 110),
				new FileColumnDefinition(FieldNames.IsTaxDeferred, "is_tax_deferred", 1, DataColumnContentType.YN, 1558, 111),
				new FileColumnDefinition(FieldNames.Name, "name", 50, DataColumnContentType.String, 1559, 112),
				new FileColumnDefinition(FieldNames.Careof, "careof", 50, DataColumnContentType.String, 1609, 113),
				new FileColumnDefinition(FieldNames.Street, "street", 35, DataColumnContentType.String, 1659, 114),
				new FileColumnDefinition(FieldNames.StreetOverflow, "street_overflow", 35, DataColumnContentType.String, 1694, 115),
				new FileColumnDefinition(FieldNames.City, "city", 21, DataColumnContentType.String, 1729, 116),
				new FileColumnDefinition(FieldNames.State, "state", 2, DataColumnContentType.String, 1750, 117),
				new FileColumnDefinition(FieldNames.Zip5, "zip5", 5, DataColumnContentType.String, 1752, 118),
				new FileColumnDefinition(FieldNames.Zip4, "zip4", 4, DataColumnContentType.String, 1757, 119),
				new FileColumnDefinition(FieldNames.IsOwnerConfidential, "is_owner_confidential", 1, DataColumnContentType.YN, 1761, 120),
				new FileColumnDefinition(FieldNames.TaxDeferralStartDate, "tax_deferral_start_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1762, 122),
				new FileColumnDefinition(FieldNames.TaxDeferralEndDate, "tax_deferral_end_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 1772, 123),
			};

			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		private static readonly Dictionary<SubType, Dictionary<string, FileColumnDefinition>> _fields;

		public static bool IsEndOfLineIndex(int index)
		{
			var defaultLength = GetField(SubType.Default, FieldNames.EndOfLine).ZeroBasedStartingColumn;
			var withDeferralDatesLength = GetField(SubType.AddTaxDeferralDates,FieldNames.EndOfLine).ZeroBasedStartingColumn;
			var increaseMortgageCodeLength = GetField(SubType.IncreaseMortgageCodeLengthTo10,FieldNames.EndOfLine).ZeroBasedStartingColumn;
			var increaseUserCode6Length = GetField(SubType.IncreaseUserCode6LengthTo10,FieldNames.EndOfLine).ZeroBasedStartingColumn;
			return index == defaultLength || 
			       index == withDeferralDatesLength ||
				   index == increaseMortgageCodeLength ||
                   index == increaseUserCode6Length;
		}

		public static DataloadFileFieldValue GetValue(SubType subtype, DataloadFileLine line, string key, bool trim = true)
		{
			var columnDefinition = line.GetValue(GetField(subtype,key), trim);
			return columnDefinition;
		}

		public static FileColumnDefinition GetField(SubType subType, string key)
		{
			var columnDefinitions = _fields[subType];
			return columnDefinitions[key];
		}

		public static SubType GetSubType(string line)
		{
			foreach (var subType in _fields.Keys)
			{
				var recordTypeField = GetField(subType, FieldNames.EndOfLine);
				if (recordTypeField.ZeroBasedStartingColumn == line.Length)
				{
					return subType;
				}
			}
            
			return SubType.Unknown;
		}


		public enum SubType
		{
			Unknown = 0,
			Default = 10,
			AddTaxDeferralDates = 20,
			IncreaseMortgageCodeLengthTo10 = 20201020,
			IncreaseUserCode6LengthTo10 = 20221110
		}


		public static Notification VerifyColumns(SubType subType, DataloadFileLine line)
		{
			if (!IsEndOfLineIndex(line.Length))
			{
				return Notification.ErrorFor("Line " + line.LineNumber + " has " + line.Length + " characters but should have " + GetField(subType, FieldNames.EndOfLine).ZeroBasedStartingColumn + " characters: " + line.OriginalString);
            }
			return line.VerifyColumns(_fields[subType].Values);
		}
	}
}