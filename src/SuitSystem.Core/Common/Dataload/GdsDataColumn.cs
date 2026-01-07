using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
    public static class GdsDataColumn
	{
		public static class FieldNames
		{
			public static readonly string TaxYear = "TaxYear";
			public static readonly string SubjurisdictionCode = "SubjurisdictionCode";
			public static readonly string AccountNumber = "AccountNumber";
			public static readonly string GeoNumber = "GeoNumber";
			public static readonly string Name = "Name";
			public static readonly string Address1 = "Address1";
			public static readonly string Address2 = "Address2";
			public static readonly string Address3 = "Address3";
			public static readonly string Address4 = "Address4";
			public static readonly string ZipCode = "ZipCode";
			public static readonly string Description1 = "Description1";
			public static readonly string Description2 = "Description2";
			public static readonly string Description3 = "Description3";
			public static readonly string Description4 = "Description4";
			public static readonly string BaseTax = "BaseTax";
			public static readonly string PropertyType = "PropertyType";
			public static readonly string CoExemptCodes = "CoExemptCodes";
			public static readonly string SuitTest = "SuitTest";
			public static readonly string SuitNumber = "SuitNumber";
			public static readonly string Acres = "Acres";
			public static readonly string LoanNumber = "LoanNumber";
			public static readonly string StreetName = "StreetName";
			public static readonly string StreetNumber = "StreetNumber";
			public static readonly string LateRendition = "LateRendition";
			public static readonly string LateAg = "LateAg";
			public static readonly string LateOther = "LateOther";
			public static readonly string AltDelinquencyDate = "AltDelinquencyDate";
			public static readonly string UseCode = "UseCode";
			public static readonly string FreezeFlag = "FreezeFlag";
			public static readonly string FreezeYear = "FreezeYear";
			public static readonly string FreezeAmount = "FreezeAmount";
			public static readonly string NetTaxable = "NetTaxable";
			public static readonly string TaxLevy = "TaxLevy";
			public static readonly string TaxStatus = "TaxStatus";
			public static readonly string AccountInterest = "AccountInterest";
			public static readonly string DeferralStart = "DeferralStart";
			public static readonly string DeferralEnd = "DeferralEnd";
			public static readonly string Omitted = "Omitted";
			public static readonly string OmittedDate = "OmittedDate";
			public static readonly string DelinquencyDate = "DelinquencyDate";
			public static readonly string CountyAd = "CountyAd";
			public static readonly string DateTimeRan = "DateTimeRan";

			public static readonly string EndOfLine = "EndOfLine";
		}

		static GdsDataColumn()
		{
			_fields = new Dictionary<SubType, Dictionary<string, FileColumnDefinition>>
			{
				{ SubType.FlatBefore201909, GetFlatSubTypeFields() },
				{ SubType.CsvStarting201909, GetCsvSubTypeFields() }
			};
		}

		private static Dictionary<string, FileColumnDefinition> GetFlatSubTypeFields()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.TaxYear, "I-YEAR", 4, DataColumnContentType.Year, 1, 0),
				new FileColumnDefinition(FieldNames.SubjurisdictionCode, "I-JURIS", 4, DataColumnContentType.String, 5, 1),
				new FileColumnDefinition(FieldNames.AccountNumber, "I-PROP-NUM", 14, DataColumnContentType.String, 9, 2),
				new FileColumnDefinition(FieldNames.GeoNumber, "I-ACCT", 25, DataColumnContentType.String, 23, 3),
				new FileColumnDefinition(FieldNames.Name, "I-NAME", 35, DataColumnContentType.String, 48, 4),
				new FileColumnDefinition(FieldNames.Address1, "I-ADDR1", 35, DataColumnContentType.String, 83, 5),
				new FileColumnDefinition(FieldNames.Address2, "I-ADDR2", 35, DataColumnContentType.String, 118, 6),
				new FileColumnDefinition(FieldNames.Address3, "I-ADDR3", 35, DataColumnContentType.String, 153, 7),
				new FileColumnDefinition(FieldNames.Address4, "I-ADDR4", 35, DataColumnContentType.String, 188, 8),
				new FileColumnDefinition(FieldNames.ZipCode, "I-ZIP", 9, DataColumnContentType.String, 223, 9),
				new FileColumnDefinition(FieldNames.Description1, "I-DESC1", 30, DataColumnContentType.String, 232, 10),
				new FileColumnDefinition(FieldNames.Description2, "I-DESC2", 30, DataColumnContentType.String, 262, 11),
				new FileColumnDefinition(FieldNames.Description3, "I-DESC3", 30, DataColumnContentType.String, 292, 12),
				new FileColumnDefinition(FieldNames.Description4, "I-DESC4", 30, DataColumnContentType.String, 322, 13),
				new FileColumnDefinition(FieldNames.BaseTax, "I-TAX-DUE", 10, DataColumnContentType.Decimal, 352, 14),
				new FileColumnDefinition(FieldNames.PropertyType, "I-TYPE", 1, DataColumnContentType.Char, 362, 15),
				new FileColumnDefinition(FieldNames.CoExemptCodes, "CO-EXEMPT-CODES", 3, DataColumnContentType.String, 363, 16),
				new FileColumnDefinition(FieldNames.SuitTest, "SUIT-TEST", 6, DataColumnContentType.String, 366, 17),
				new FileColumnDefinition(FieldNames.SuitNumber, "SUIT-NUMBER", 40, DataColumnContentType.String, 372, 18),
				new FileColumnDefinition(FieldNames.Acres, "I-ACRES", 9, DataColumnContentType.Decimal, 412, 19),
				new FileColumnDefinition(FieldNames.LoanNumber, "I-LOAN-NUM", 12, DataColumnContentType.String, 421, 20),
				new FileColumnDefinition(FieldNames.StreetName, "I-STREET-NAME", 23, DataColumnContentType.String, 433, 21),
				new FileColumnDefinition(FieldNames.StreetNumber, "I-STREET-NUM", 7, DataColumnContentType.String, 456, 22),
				new FileColumnDefinition(FieldNames.LateRendition, "I-LATE-REN", 10, DataColumnContentType.Decimal, 463, 23),
				new FileColumnDefinition(FieldNames.LateAg, "I-LATE-AG", 10, DataColumnContentType.Decimal, 473, 24),
				new FileColumnDefinition(FieldNames.LateOther, "I-OTHER-DUE", 10, DataColumnContentType.Decimal, 483, 25),
				new FileColumnDefinition(FieldNames.AltDelinquencyDate, "I-ALT-DELQDATE", 8, DataColumnContentType.Date_YYYYMMDD_OrZeroes_Or99991231, 493, 26),
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
            DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
            DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}
		private static Dictionary<string, FileColumnDefinition> GetCsvSubTypeFields()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.TaxYear, "TAX_YEAR", 4, DataColumnContentType.Year, 0),
				new FileColumnDefinition(FieldNames.SubjurisdictionCode, "TAX_ENTITY", 4, DataColumnContentType.String,  1),
				new FileColumnDefinition(FieldNames.AccountNumber, "ACCOUNT_NUMBER", 14, DataColumnContentType.String, 2),
				new FileColumnDefinition(FieldNames.GeoNumber, "ACCOUNT_PIDN", 25, DataColumnContentType.String, 3),
				new FileColumnDefinition(FieldNames.Name, "OWNER_NAME", 70, DataColumnContentType.String, 4),
				new FileColumnDefinition(FieldNames.Address1, "OWNER_ADDR1", 70, DataColumnContentType.String, 5),
				new FileColumnDefinition(FieldNames.Address2, "OWNER_ADDR2", 70, DataColumnContentType.String, 6),
				new FileColumnDefinition(FieldNames.Address3, "OWNER_ADDR3", 70, DataColumnContentType.String, 7),
				new FileColumnDefinition(FieldNames.Address4, "OWNER_ADDR4", 70, DataColumnContentType.String, 8),
				new FileColumnDefinition(FieldNames.ZipCode, "OWNER_ZIP", 9, DataColumnContentType.String,  9),
				new FileColumnDefinition(FieldNames.Description1, "OWNER_LEGAL1", 30, DataColumnContentType.String,  10),
				new FileColumnDefinition(FieldNames.Description2, "OWNER_LEGAL2", 30, DataColumnContentType.String,  11),
				new FileColumnDefinition(FieldNames.Description3, "OWNER_LEGAL3", 30, DataColumnContentType.String,  12),
				new FileColumnDefinition(FieldNames.Description4, "OWNER_LEGAL4", 30, DataColumnContentType.String,  13),
				new FileColumnDefinition(FieldNames.BaseTax, "TAXDUE_AMOUNT", 11, DataColumnContentType.DecimalWithDot,  14),
				new FileColumnDefinition(FieldNames.PropertyType, "PROPERTY_TYPE", 1, DataColumnContentType.Char,  15),
				new FileColumnDefinition(FieldNames.CoExemptCodes, "EXEMPT_CODES", 3, DataColumnContentType.String, 16),
				new FileColumnDefinition(FieldNames.SuitTest, "ACCOUNT_STATUS", 6, DataColumnContentType.String, 17),
				new FileColumnDefinition(FieldNames.SuitNumber, "SPECIAL_NOTES", 40, DataColumnContentType.String, 18),
				new FileColumnDefinition(FieldNames.Acres, "ACCOUNT_ACRES", 10, DataColumnContentType.DecimalWithDot, 19),
				new FileColumnDefinition(FieldNames.LoanNumber, "LOAN_NUMBER", 12, DataColumnContentType.String,  20),
				new FileColumnDefinition(FieldNames.StreetName, "STREET_NAME", 23, DataColumnContentType.String, 21),
				new FileColumnDefinition(FieldNames.StreetNumber, "STREET_NUMBER", 7, DataColumnContentType.String, 22),
				new FileColumnDefinition(FieldNames.LateRendition, "LATEREND_DUE", 11, DataColumnContentType.DecimalWithDot,23),
				new FileColumnDefinition(FieldNames.LateAg, "LATEAG_DUE", 11, DataColumnContentType.DecimalWithDot,  24),
				new FileColumnDefinition(FieldNames.LateOther, "OTHER_DUE", 11, DataColumnContentType.DecimalWithDot,  25),
				new FileColumnDefinition(FieldNames.AltDelinquencyDate, "ALT_DELQ_DATE", 8, DataColumnContentType.Date_YYYYMMDD_OrZeroes_Or99991231, 26),

				new FileColumnDefinition(FieldNames.UseCode, "USE_CODE", 3, DataColumnContentType.String, 27),
				new FileColumnDefinition(FieldNames.FreezeFlag, "FREEZE_FLAG", 1, DataColumnContentType.String, 28),
				new FileColumnDefinition(FieldNames.FreezeYear, "FREEZE_YEAR", 4, DataColumnContentType.YearOrZeroes, 29),
				new FileColumnDefinition(FieldNames.FreezeAmount, "FREEZE_AMOUNT", 11, DataColumnContentType.DecimalWithDot, 30),
				new FileColumnDefinition(FieldNames.NetTaxable, "NET_TAXABLE", 9, DataColumnContentType.DecimalWithDot, 31),
				new FileColumnDefinition(FieldNames.TaxLevy, "TAX_LEVY", 11, DataColumnContentType.DecimalWithDot, 32),
				new FileColumnDefinition(FieldNames.TaxStatus, "TAX_STATUS", 1, DataColumnContentType.String, 33),
				new FileColumnDefinition(FieldNames.AccountInterest, "ACCOUNT_INTEREST", 9, DataColumnContentType.DecimalWithDot, 34),
				new FileColumnDefinition(FieldNames.DeferralStart, "DEFERRAL_START", 8, DataColumnContentType.Date_YYYYMMDD_OrZeroes_Or99991231, 35),
				new FileColumnDefinition(FieldNames.DeferralEnd, "DEFERRAL_END", 8, DataColumnContentType.Date_YYYYMMDD_OrZeroes, 36),
				new FileColumnDefinition(FieldNames.Omitted, "OMITTED", 1, DataColumnContentType.String, 37),
				new FileColumnDefinition(FieldNames.OmittedDate, "OMITTED_DATE", 8, DataColumnContentType.Date_YYYYMMDD_OrZeroes, 38),
				new FileColumnDefinition(FieldNames.DelinquencyDate, "DELINQUENCY_DATE", 8, DataColumnContentType.Date_YYYYMMDD_OrZeroes, 39),
				new FileColumnDefinition(FieldNames.CountyAd, "COUNTY_AD", 4, DataColumnContentType.String, 40),
				new FileColumnDefinition(FieldNames.DateTimeRan, "DATE_TIME_RAN", 19, DataColumnContentType.FormattedDateTime, 41),
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
            DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			return dict;
		}
		
		private static readonly Dictionary<SubType, Dictionary<string, FileColumnDefinition>> _fields;

        

		public static bool IsEndOfLineIndex(int index)
		{
			var flatTypeLastColumnIndex = GetField(SubType.FlatBefore201909, FieldNames.EndOfLine).ZeroBasedStartingColumn;
			return index == flatTypeLastColumnIndex ||
				   index == _fields[SubType.CsvStarting201909].Keys.Count;
		}


		public static FileColumnDefinition GetField(SubType subType, string key)
		{
			var columnDefinitions = _fields[subType];
			var field = columnDefinitions[key];
			return field;
		}

		public static SubType GetSubType(string firstLine)
		{
			if (firstLine.Length == GetField(SubType.FlatBefore201909, FieldNames.EndOfLine).ZeroBasedStartingColumn)
			{
				return SubType.FlatBefore201909;
			}

			if (DataColumnTools.GetCsvFieldValues(firstLine).Length == _fields[SubType.CsvStarting201909].Keys.Count)
			{
				return SubType.CsvStarting201909;
			}

			return SubType.Unknown;
		}

		public enum SubType
		{
			Unknown = 0,
			FlatBefore201909 = 10,
			CsvStarting201909 = 20
		}

		public static Notification VerifyColumns(SubType subType, DataloadFileLine line)
		{
			if (subType == SubType.FlatBefore201909)
			{
				if (!IsEndOfLineIndex(line.Length))
				{
					return Notification.ErrorFor("Line " + line.LineNumber + " has " + line.Length + " characters but should have " + GetField(subType, FieldNames.EndOfLine).ZeroBasedStartingColumn + " characters: " + line.OriginalString);
                }
				return line.VerifyColumns(_fields[subType].Values);
			}

			if (subType == SubType.CsvStarting201909)
			{
				var csvFieldValues = DataColumnTools.GetCsvFieldValues(line.OriginalString);
				if (!IsEndOfLineIndex(csvFieldValues.Length))
				{
					return Notification.ErrorFor("Line " + line.LineNumber + " has " + csvFieldValues.Length + " fields but should have " + _fields[SubType.CsvStarting201909].Keys.Count + " fields.");
				}

				return line.VerifyColumns(_fields[subType].Values);
			}

			return Notification.ErrorFor("Cannot verify columns for unknown file structure.");
		}
    }
}