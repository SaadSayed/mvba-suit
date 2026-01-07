using System.Collections.Generic;
using System.Linq;

using MvbaCore;

// ReSharper disable IdentifierTypo

namespace SuitSystem.Core.Common.Dataload
{
	public static class SpindleMediaDataColumn 
	{
		public static class FieldNames
		{
			public static readonly string AccountNumber = "AccountNumber";
			public static readonly string SptbCode = "SptbCode";
			public static readonly string RollCode = "RollCode";
			public static readonly string LegalDescription = "LegalDescription";
			public static readonly string Acres = "Acres";
			public static readonly string AppraisalDistrictNumber = "AppraisalDistrictNumber";
			public static readonly string StreetName = "StreetName";
			public static readonly string StreetNumber = "StreetNumber";
			public static readonly string SquareFeet = "SquareFeet";
			public static readonly string LotSize = "LotSize";
			public static readonly string YearBuilt = "YearBuilt";
			public static readonly string Zone = "Zone";
			public static readonly string MapNumber = "MapNumber";
			public static readonly string MapscoNumber = "MapscoNumber";
			public static readonly string AppraisalDistrictMapNumber = "AppraisalDistrictMapNumber";
			public static readonly string OwnerName1 = "OwnerName1";
			public static readonly string OwnerName2 = "OwnerName2";
			public static readonly string OwnerAddress1 = "OwnerAddress1";
			public static readonly string OwnerAddress2 = "OwnerAddress2";
			public static readonly string OwnerCity = "OwnerCity";
			public static readonly string OwnerState = "OwnerState";
			public static readonly string OwnerZipCode = "OwnerZipCode";
			public static readonly string StartDeferralDate = "StartDeferralDate";
			public static readonly string EndDeferralDate = "EndDeferralDate";
			public static readonly string DeedVolume = "DeedVolume";
			public static readonly string DeedPage = "DeedPage";
			public static readonly string DeedDate = "DeedDate";
			public static readonly string OwnerExemptionCodes = "OwnerExemptionCodes";
			public static readonly string DelinquencyDate = "DelinquencyDate";
			public static readonly string BilledTaxUnitCodes = "BilledTaxUnitCodes";
			public static readonly string NonBilledTaxUnitCodes = "NonBilledTaxUnitCodes";
			public static readonly string CurrentYearLandValue = "CurrentYearLandValue";
			public static readonly string CurrentYearImprovementValue = "CurrentYearImprovementValue";
			public static readonly string Value = "Value";
			public static readonly string Exemptions = "Exemptions";
			public static readonly string CurrentYearAdjustedLevy = "CurrentYearAdjustedLevy";
			public static readonly string CurrentYearAmountDue = "CurrentYearAmountDue";
			public static readonly string TotalAmountDue = "TotalAmountDue";
			public static readonly string PercentOwnership = "PercentOwnership";
			public static readonly string MobileHomeLabel = "MobileHomeLabel";
			public static readonly string MobileHomeModel = "MobileHomeModel";
			public static readonly string MobileHomeSerial = "MobileHomeSerial";
			public static readonly string PriorYearAmountDue = "PriorYearAmountDue";
			public static readonly string AccountStatusCodes = "AccountStatusCodes";
			public static readonly string OverlapAccountNumber = "OverlapAccountNumber";
			public static readonly string OverlapCountyCode = "OverlapCountyCode";
			public static readonly string TadLitigationFlag = "TadLitigationFlag";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}


		private static readonly Dictionary<SubType, Dictionary<string, FileColumnDefinition>> _fields;

		static SpindleMediaDataColumn()
		{
			_fields = new Dictionary<SubType, Dictionary<string, FileColumnDefinition>>
			{
				{ SubType.Default, GetDefaultSubTypeFields() },
				{ SubType.AddMobileHomeFields, GetAddMobileHomeSubTypeFields() },
				{ SubType.OverlapVariant, GetOverlapSubTypeFields() }
			};
		}

		private static FileColumnDefinition[] GetDefaultColumnDefinitions()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.AccountNumber, "account-number", 30, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.SptbCode, "sptb-code", 3, DataColumnContentType.String, 31, 1),
				new FileColumnDefinition(FieldNames.RollCode, "roll-code", 3, DataColumnContentType.String, 34, 2),
				new FileColumnDefinition(FieldNames.LegalDescription, "legal-description", 124, DataColumnContentType.String, 37, 3),
				new FileColumnDefinition(FieldNames.Acres, "acres", 13, DataColumnContentType.DecimalWithDot, 161, 4),
				new FileColumnDefinition(FieldNames.AppraisalDistrictNumber, "appraisal-district-number", 30, DataColumnContentType.String, 174, 5),
				new FileColumnDefinition(FieldNames.StreetName, "street-name", 25, DataColumnContentType.String, 204, 6),
				new FileColumnDefinition(FieldNames.StreetNumber, "street-number", 10, DataColumnContentType.String, 229, 7),
				new FileColumnDefinition(FieldNames.SquareFeet, "square-feet", 6, DataColumnContentType.String, 239, 8),
				new FileColumnDefinition(FieldNames.LotSize, "lot-size", 6, DataColumnContentType.String, 245, 9),
				new FileColumnDefinition(FieldNames.YearBuilt, "year-built", 4, DataColumnContentType.String, 251, 10),
				new FileColumnDefinition(FieldNames.Zone, "zone-number", 10, DataColumnContentType.String, 255, 11),
				new FileColumnDefinition(FieldNames.MapNumber, "map-number", 30, DataColumnContentType.String, 265, 12),
				new FileColumnDefinition(FieldNames.MapscoNumber, "mapsco-number", 20, DataColumnContentType.String, 295, 13),
				new FileColumnDefinition(FieldNames.AppraisalDistrictMapNumber, "appraisal-map-number", 20, DataColumnContentType.String, 315, 14),
				new FileColumnDefinition(FieldNames.OwnerName1, "owner-name1", 50, DataColumnContentType.String, 335, 15),
				new FileColumnDefinition(FieldNames.OwnerName2, "owner-name2", 50, DataColumnContentType.String, 385, 16),
				new FileColumnDefinition(FieldNames.OwnerAddress1, "owner-address1", 50, DataColumnContentType.String, 435, 17),
				new FileColumnDefinition(FieldNames.OwnerAddress2, "owner-address2", 50, DataColumnContentType.String, 485, 18),
				new FileColumnDefinition(FieldNames.OwnerCity, "owner-city", 50, DataColumnContentType.String, 535, 19),
				new FileColumnDefinition(FieldNames.OwnerState, "owner-state", 20, DataColumnContentType.String, 585, 20),
				new FileColumnDefinition(FieldNames.OwnerZipCode, "owner-zip-code", 18, DataColumnContentType.String, 605, 21),
				new FileColumnDefinition(FieldNames.StartDeferralDate, "start-deferral-date", 10, DataColumnContentType.String, 623, 22),
				new FileColumnDefinition(FieldNames.EndDeferralDate, "end-deferral-date", 10, DataColumnContentType.String, 633, 23),
				new FileColumnDefinition(FieldNames.DeedVolume, "deed-volume", 6, DataColumnContentType.String, 643, 24),
				new FileColumnDefinition(FieldNames.DeedPage, "deed-page", 6, DataColumnContentType.String, 649, 25),
				new FileColumnDefinition(FieldNames.DeedDate, "deed-date", 10, DataColumnContentType.String, 655, 26),
				new FileColumnDefinition(FieldNames.OwnerExemptionCodes, "owner-exemption-codes", 15, DataColumnContentType.String, 665, 27),
				new FileColumnDefinition(FieldNames.DelinquencyDate, "delinquency-date", 10, DataColumnContentType.String, 680, 28),
				new FileColumnDefinition(FieldNames.BilledTaxUnitCodes, "billed-tax-unit-codes", 30, DataColumnContentType.String, 690, 29),
				new FileColumnDefinition(FieldNames.NonBilledTaxUnitCodes, "non-billed-tax-units", 50, DataColumnContentType.String, 720, 30),
				new FileColumnDefinition(FieldNames.CurrentYearLandValue, "current-year-land-value", 10, DataColumnContentType.String, 770, 31),
				new FileColumnDefinition(FieldNames.CurrentYearImprovementValue, "current-year-improvement-value", 11, DataColumnContentType.String, 780, 32),
				new FileColumnDefinition(FieldNames.Value, "value", 11, DataColumnContentType.String, 791, 33),
				new FileColumnDefinition(FieldNames.Exemptions, "exemptions", 10, DataColumnContentType.String, 802, 34),
				new FileColumnDefinition(FieldNames.CurrentYearAdjustedLevy, "current-year-adjusted-levy", 12, DataColumnContentType.String, 812, 35),
				new FileColumnDefinition(FieldNames.CurrentYearAmountDue, "current-year-amount-due", 12, DataColumnContentType.String, 824, 36),
				new FileColumnDefinition(FieldNames.TotalAmountDue, "total-amount-due", 12, DataColumnContentType.String, 836, 37),
			};
			return columnDefinitions;
		}

		private static Dictionary<string, FileColumnDefinition> GetDefaultSubTypeFields()
		{
			var columnDefinitions = GetDefaultColumnDefinitions();
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		private static Dictionary<string, FileColumnDefinition> GetAddMobileHomeSubTypeFields()
		{
			var columnDefinitions = GetDefaultColumnDefinitions().Concat(new[]
			{
				new FileColumnDefinition(FieldNames.PercentOwnership, "percent_ownership", 13, DataColumnContentType.String, 848, 38),
				new FileColumnDefinition(FieldNames.MobileHomeLabel, "mobile_home_label", 30, DataColumnContentType.String, 861, 39),
				new FileColumnDefinition(FieldNames.MobileHomeModel, "mobile_home_model", 30, DataColumnContentType.String, 891, 40),
				new FileColumnDefinition(FieldNames.MobileHomeSerial, "mobile_home_serial", 30, DataColumnContentType.String, 921, 41),
			}).ToArray();

			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		private static Dictionary<string, FileColumnDefinition> GetOverlapSubTypeFields()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.AccountNumber, "account-number", 30, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.SptbCode, "sptb-code", 3, DataColumnContentType.String, 31, 1),
				new FileColumnDefinition(FieldNames.RollCode, "roll-code", 2, DataColumnContentType.String, 34, 2),
				new FileColumnDefinition(FieldNames.LegalDescription, "legal-description", 120, DataColumnContentType.String, 36, 3),
				new FileColumnDefinition(FieldNames.Acres, "acres", 13, DataColumnContentType.DecimalWithDot, 156, 4),
				new FileColumnDefinition(FieldNames.AppraisalDistrictNumber, "appraisal-district-number", 30, DataColumnContentType.String, 169, 5),
				new FileColumnDefinition(FieldNames.StreetName, "street-name", 25, DataColumnContentType.String, 199, 6),
				new FileColumnDefinition(FieldNames.StreetNumber, "street-number", 7, DataColumnContentType.String, 224, 7),
				new FileColumnDefinition(FieldNames.SquareFeet, "square-feet", 6, DataColumnContentType.OptionalInt, 231, 8),
				new FileColumnDefinition(FieldNames.LotSize, "lot-size", 6, DataColumnContentType.OptionalInt, 237, 9),
				new FileColumnDefinition(FieldNames.YearBuilt, "year-built", 4, DataColumnContentType.OptionalInt, 243, 10),
				new FileColumnDefinition(FieldNames.Zone, "zone-number", 10, DataColumnContentType.String, 247, 11),
				new FileColumnDefinition(FieldNames.MapNumber, "map-number", 30, DataColumnContentType.String, 257, 12),
				new FileColumnDefinition(FieldNames.MapscoNumber, "mapsco-number", 20, DataColumnContentType.String, 287, 13),
				new FileColumnDefinition(FieldNames.AppraisalDistrictMapNumber, "appraisal-map-number", 20, DataColumnContentType.String, 307, 14),
				new FileColumnDefinition(FieldNames.OwnerName1, "owner-name1", 30, DataColumnContentType.String, 327, 15),
				new FileColumnDefinition(FieldNames.OwnerName2, "owner-name2", 30, DataColumnContentType.String, 357, 16),
				new FileColumnDefinition(FieldNames.OwnerAddress1, "owner-address1", 30, DataColumnContentType.String, 387, 17),
				new FileColumnDefinition(FieldNames.OwnerAddress2, "owner-address2", 30, DataColumnContentType.String, 417, 18),
				new FileColumnDefinition(FieldNames.OwnerCity, "owner-city", 30, DataColumnContentType.String, 447, 19),
				new FileColumnDefinition(FieldNames.OwnerState, "owner-state", 20, DataColumnContentType.String, 477, 20),
				new FileColumnDefinition(FieldNames.OwnerZipCode, "owner-zip-code", 18, DataColumnContentType.String, 497, 21),
				new FileColumnDefinition(FieldNames.StartDeferralDate, "start-deferral-date", 10, DataColumnContentType.SlashDelimitedDateOr_01019999, 515, 22),
				new FileColumnDefinition(FieldNames.EndDeferralDate, "end-deferral-date", 10, DataColumnContentType.SlashDelimitedDateOr_01019999, 525, 23),
				new FileColumnDefinition(FieldNames.DeedVolume, "deed-volume", 6, DataColumnContentType.OptionalInt, 535, 24),
				new FileColumnDefinition(FieldNames.DeedPage, "deed-page", 6, DataColumnContentType.OptionalInt, 541, 25),
				new FileColumnDefinition(FieldNames.DeedDate, "deed-date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 547, 26),
				new FileColumnDefinition(FieldNames.OwnerExemptionCodes, "owner-exemption-codes", 15, DataColumnContentType.String, 557, 27),
				new FileColumnDefinition(FieldNames.DelinquencyDate, "delinquency-date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 572, 28),
				new FileColumnDefinition(FieldNames.BilledTaxUnitCodes, "billed-tax-unit-codes", 30, DataColumnContentType.String, 582, 29),
				new FileColumnDefinition(FieldNames.NonBilledTaxUnitCodes, "non-billed-tax-units", 15, DataColumnContentType.String, 612, 30),
				new FileColumnDefinition(FieldNames.CurrentYearLandValue, "current-year-land-value", 11, DataColumnContentType.String, 627, 31),
				new FileColumnDefinition(FieldNames.CurrentYearImprovementValue, "current-year-improvement-value", 11, DataColumnContentType.String, 638, 32),
				new FileColumnDefinition(FieldNames.CurrentYearAdjustedLevy, "current-year-adjusted-levy", 12, DataColumnContentType.String, 649, 33),
				new FileColumnDefinition(FieldNames.CurrentYearAmountDue, "current-year-amount-due", 12, DataColumnContentType.String, 661, 34),
				new FileColumnDefinition(FieldNames.PriorYearAmountDue, "prior-year-amount-due", 12, DataColumnContentType.String, 673, 35),
				new FileColumnDefinition(FieldNames.AccountStatusCodes, "account-status-codes", 15, DataColumnContentType.String, 685, 36),
				new FileColumnDefinition(FieldNames.OverlapAccountNumber, "overlap-account-number", 30, DataColumnContentType.String, 700, 37),
				new FileColumnDefinition(FieldNames.OverlapCountyCode, "overlap-county-code", 10, DataColumnContentType.String, 730, 38),
				new FileColumnDefinition(FieldNames.TadLitigationFlag, "tad-litigation-flag", 2, DataColumnContentType.String, 740, 39),
			};

			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}


		public static bool IsEndOfLineIndex(int index)
		{
			return index == GetField(SubType.Default, FieldNames.EndOfLine).ZeroBasedStartingColumn ||
			       index == GetField(SubType.AddMobileHomeFields, FieldNames.EndOfLine).ZeroBasedStartingColumn ||
			       index == GetField(SubType.OverlapVariant, FieldNames.EndOfLine).ZeroBasedStartingColumn;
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
			AddMobileHomeFields = 20, // 20220414
			OverlapVariant = 30 // 20220425
		}

		public static Notification VerifyColumns(SubType subType, DataloadFileLine line)
		{
			if (!IsEndOfLineIndex(line.Length))
            {
                var expectedLength = GetField(subType, FieldNames.EndOfLine).ZeroBasedStartingColumn;
                return Notification.ErrorFor("Line " + line.LineNumber + " has " + line.Length + " characters but should have " + expectedLength + " characters: " + line.OriginalString);
            }
			return line.VerifyColumns(_fields[subType].Values);
		}

	}
}