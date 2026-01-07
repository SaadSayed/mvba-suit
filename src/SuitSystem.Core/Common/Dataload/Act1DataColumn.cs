using System.Collections.Generic;
using System.Linq;

using MvbaCore;

// ReSharper disable IdentifierTypo

namespace SuitSystem.Core.Common.Dataload
{
	public static class Act1DataColumn
	{
		public static class FieldNames
		{
			public static readonly string AccountNumber = "AccountNumber";
			public static readonly string RollCode = "RollCode";
			public static readonly string LegalLine1 = "LegalLine1";
			public static readonly string LegalLine2 = "LegalLine2";
			public static readonly string LegalLine3 = "LegalLine3";
			public static readonly string LegalLine4 = "LegalLine4";
			public static readonly string LegalLine5 = "LegalLine5";
			public static readonly string AccountAcres = "AccountAcres";
			public static readonly string AccountAbslExem = "AccountAbslExem";
			public static readonly string ParcelStreetNumber = "ParcelStreetNumber";
			public static readonly string ParcelStreetName = "ParcelStreetName";
			public static readonly string ParcelZip = "ParcelZip";
			public static readonly string ParentAccount = "ParentAccount";
			public static readonly string BillSuppr = "BillSuppr";
			public static readonly string AccountStatus = "AccountStatus";
			public static readonly string TaxApprDistAcct = "TaxApprDistAcct";
			public static readonly string BankruptcyFlag = "BankruptcyFlag";
			public static readonly string TaxSuitPending = "TaxSuitPending";
			public static readonly string OwnerLine1 = "OwnerLine1";
			public static readonly string OwnerLine2 = "OwnerLine2";
			public static readonly string OwnerLine3 = "OwnerLine3";
			public static readonly string OwnerLine4 = "OwnerLine4";
			public static readonly string OwnerCity = "OwnerCity";
			public static readonly string OwnerState = "OwnerState";
			public static readonly string OwnerZipCode = "OwnerZipCode";
			public static readonly string OwnerAddressFlag = "OwnerAddressFlag";
			public static readonly string OwnerNumber = "OwnerNumber";
			public static readonly string OwnerPercent = "OwnerPercent";
			public static readonly string OwnerDeferralStart = "OwnerDeferralStart";
			public static readonly string OwnerDeferralEnd = "OwnerDeferralEnd";
			public static readonly string OwnerANameLine1 = "OwnerANameLine1";
			public static readonly string OwnerANameLine2 = "OwnerANameLine2";
			public static readonly string OwnerANameLine3 = "OwnerANameLine3";
			public static readonly string OwnerANameLine4 = "OwnerANameLine4";
			public static readonly string OwnerACity = "OwnerACity";
			public static readonly string OwnerAState = "OwnerAState";
			public static readonly string OwnerAZipCode = "OwnerAZipCode";
			public static readonly string PaymentAAddrFlag = "PaymentAAddrFlag";
			public static readonly string PaymentAgreement = "PaymentAgreement";
			public static readonly string HomesiteLand = "HomesiteLand";
			public static readonly string NonQualifyLand = "NonQualifyLand";
			public static readonly string HomesiteImprovement = "HomesiteImprovement";
			public static readonly string NonQualifyImprovement = "NonQualifyImprovement";
			public static readonly string AgUse = "AgUse";
			public static readonly string PropertyCode = "PropertyCode";
			public static readonly string ExemptionString = "ExemptionString";
			public static readonly string SplitPayFlag = "SplitPayFlag";
			public static readonly string SpecialStatus = "SpecialStatus";
			public static readonly string CurrentYearTaxUnitString = "CurrentYearTaxUnitString";
			public static readonly string CountyCode = "CountyCode";
			public static readonly string AliasKey = "AliasKey";
			public static readonly string AgMarket = "AgMarket";
			public static readonly string AgUseMaxValue = "AgUseMaxValue";
			public static readonly string TimberMarket = "TimberMarket";
			public static readonly string TimberUse = "TimberUse";
			public static readonly string MinimumLevyIncluded = "MinimumLevyIncluded";
			public static readonly string TaxDtlSicCode = "TaxDtlSicCode";
			public static readonly string TaxDtlAnnexedFromTu = "TaxDtlAnnexedFromTu";
			public static readonly string SpecialFlag = "SpecialFlag";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}

		
		private static readonly Dictionary<string, FileColumnDefinition> _fields;


		static Act1DataColumn()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.AccountNumber, "TAX-ACCT-NUMBER", 34, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.RollCode, "ROLL-CODE", 2, DataColumnContentType.String, 35, 1),
				new FileColumnDefinition(FieldNames.LegalLine1, "LEGAL-LINE-1", 40, DataColumnContentType.String, 37, 2),
				new FileColumnDefinition(FieldNames.LegalLine2, "LEGAL-LINE-2", 40, DataColumnContentType.String, 77, 3),
				new FileColumnDefinition(FieldNames.LegalLine3, "LEGAL-LINE-3", 40, DataColumnContentType.String, 117, 4),
				new FileColumnDefinition(FieldNames.LegalLine4, "LEGAL-LINE-4", 40, DataColumnContentType.String, 157, 5),
				new FileColumnDefinition(FieldNames.LegalLine5, "LEGAL-LINE-5", 40, DataColumnContentType.String, 197, 6),
				new FileColumnDefinition(FieldNames.AccountAcres, "ACCOUNT-ACRES", 11, DataColumnContentType.Decimal, 237, 7),
				new FileColumnDefinition(FieldNames.AccountAbslExem, "ACCOUNT-ABSL-EXEM", 2, DataColumnContentType.String, 248, 8),
				new FileColumnDefinition(FieldNames.ParcelStreetNumber, "PARCEL-STREET-NUMBER", 7, DataColumnContentType.Int, 250, 9),
				new FileColumnDefinition(FieldNames.ParcelStreetName, "PARCEL-STREET-NAME", 18, DataColumnContentType.String, 257, 10),
				new FileColumnDefinition(FieldNames.ParcelZip, "PARCEL-ZIP", 12, DataColumnContentType.String, 275, 11),
				new FileColumnDefinition(FieldNames.ParentAccount, "PARENT-ACCOUNT", 34, DataColumnContentType.String, 287, 12),
				new FileColumnDefinition(FieldNames.BillSuppr, "BILL-SUPPR", 2, DataColumnContentType.String, 321, 13),
				new FileColumnDefinition(FieldNames.AccountStatus, "ACCOUNT-STATUS", 2, DataColumnContentType.String, 323, 14),
				new FileColumnDefinition(FieldNames.TaxApprDistAcct, "TAX-APR-DIST-ACCT", 34, DataColumnContentType.String, 325, 15),
				new FileColumnDefinition(FieldNames.BankruptcyFlag, "BANKRUPT", 1, DataColumnContentType.String, 359, 16),
				new FileColumnDefinition(FieldNames.TaxSuitPending, "TAX-SUIT-PENDING", 1, DataColumnContentType.String, 360, 17),
				new FileColumnDefinition(FieldNames.OwnerLine1, "OWNER-LINE1", 40, DataColumnContentType.String, 361, 18),
				new FileColumnDefinition(FieldNames.OwnerLine2, "OWNER-LINE2", 40, DataColumnContentType.String, 401, 19),
				new FileColumnDefinition(FieldNames.OwnerLine3, "OWNER-LINE3", 40, DataColumnContentType.String, 441, 20),
				new FileColumnDefinition(FieldNames.OwnerLine4, "OWNER-LINE4", 40, DataColumnContentType.String, 481, 21),
				new FileColumnDefinition(FieldNames.OwnerCity, "OWNER-CITY", 24, DataColumnContentType.String, 521, 22),
				new FileColumnDefinition(FieldNames.OwnerState, "OWNER-STATE", 2, DataColumnContentType.String, 545, 23),
				new FileColumnDefinition(FieldNames.OwnerZipCode, "OWNER-ZIPCODE", 12, DataColumnContentType.String, 547, 24),
				new FileColumnDefinition(FieldNames.OwnerAddressFlag, "OWNER-ADDRESS-FLAG", 2, DataColumnContentType.String, 559, 25),
				new FileColumnDefinition(FieldNames.OwnerNumber, "OWNER-NUMBER", 9, DataColumnContentType.Int, 561, 26),
				new FileColumnDefinition(FieldNames.OwnerPercent, "OWNER-PERCENT", 7, DataColumnContentType.Decimal, 570, 27),
				new FileColumnDefinition(FieldNames.OwnerDeferralStart, "OWNER-DEFERRAL-START", 8, DataColumnContentType.String, 577, 28),
				new FileColumnDefinition(FieldNames.OwnerDeferralEnd, "OWNER-DEFERRAL-END", 8, DataColumnContentType.String, 585, 29),
				new FileColumnDefinition(FieldNames.OwnerANameLine1, "OWNER-ANAMELINE1", 40, DataColumnContentType.String, 593, 30),
				new FileColumnDefinition(FieldNames.OwnerANameLine2, "OWNER-ANAMELINE2", 40, DataColumnContentType.String, 633, 31),
				new FileColumnDefinition(FieldNames.OwnerANameLine3, "OWNER-ANAMELINE3", 40, DataColumnContentType.String, 673, 32),
				new FileColumnDefinition(FieldNames.OwnerANameLine4, "OWNER-ANAMELINE4", 40, DataColumnContentType.String, 713, 33),
				new FileColumnDefinition(FieldNames.OwnerACity, "OWNER-ACITY", 24, DataColumnContentType.String, 753, 34),
				new FileColumnDefinition(FieldNames.OwnerAState, "OWNER-ASTATE", 2, DataColumnContentType.String, 777, 35),
				new FileColumnDefinition(FieldNames.OwnerAZipCode, "OWNER-AZIPCODE", 12, DataColumnContentType.String, 779, 36),
				new FileColumnDefinition(FieldNames.PaymentAAddrFlag, "OWNER-AADDRFLAG", 2, DataColumnContentType.String, 791, 37),
				new FileColumnDefinition(FieldNames.PaymentAgreement, "PAYMENT-AGREEMENT", 1, DataColumnContentType.String, 793, 38),
				new FileColumnDefinition(FieldNames.HomesiteLand, "HOMESITE-AND", 11, DataColumnContentType.Decimal, 794, 39),
				new FileColumnDefinition(FieldNames.NonQualifyLand, "NON-QUALIFY-LAND", 11, DataColumnContentType.Decimal, 805, 40),
				new FileColumnDefinition(FieldNames.HomesiteImprovement, "HOMESITE-IMPROVEMENT", 11, DataColumnContentType.Decimal, 816, 41),
				new FileColumnDefinition(FieldNames.NonQualifyImprovement, "NON-QUALIFY-IMPROVEMENT", 11, DataColumnContentType.Decimal, 827, 42),
				new FileColumnDefinition(FieldNames.AgUse, "AG-USE", 11, DataColumnContentType.Decimal, 838, 43),
				new FileColumnDefinition(FieldNames.PropertyCode, "PROPERTY-CODE", 2, DataColumnContentType.String, 849, 44),
				new FileColumnDefinition(FieldNames.ExemptionString, "EXEMPTION-STRING", 40, DataColumnContentType.String, 851, 45),
				new FileColumnDefinition(FieldNames.SplitPayFlag, "SPLIT-PAY-FLAG", 1, DataColumnContentType.String, 891, 46),
				new FileColumnDefinition(FieldNames.SpecialStatus, "SPECIAL-STATUS", 2, DataColumnContentType.String, 892, 47),
				new FileColumnDefinition(FieldNames.CurrentYearTaxUnitString, "CURR-YR-TAX-UNIT-STRING", 60, DataColumnContentType.String, 894, 48),
				new FileColumnDefinition(FieldNames.CountyCode, "COUNTY-CODE", 3, DataColumnContentType.OptionalInt, 954, 49),
				new FileColumnDefinition(FieldNames.AliasKey, "ALIAS-KEY", 34, DataColumnContentType.String, 957, 50),
				new FileColumnDefinition(FieldNames.AgMarket, "AG-MARKET", 12, DataColumnContentType.Decimal, 991, 51),
				new FileColumnDefinition(FieldNames.AgUseMaxValue, "AG-USE-2", 12, DataColumnContentType.Decimal, 1003, 52),
				new FileColumnDefinition(FieldNames.TimberMarket, "TIMBER-MARKET", 12, DataColumnContentType.Decimal, 1015, 53),
				new FileColumnDefinition(FieldNames.TimberUse, "TIMBER-USE", 12, DataColumnContentType.Decimal, 1027, 54),
				new FileColumnDefinition(FieldNames.MinimumLevyIncluded, "MINIMUM-LEVY-INCLUDED", 10, DataColumnContentType.String, 1039, 55),
				new FileColumnDefinition(FieldNames.TaxDtlSicCode, "TAXDTL.SIC_CODE", 10, DataColumnContentType.String, 1049, 56),
				new FileColumnDefinition(FieldNames.TaxDtlAnnexedFromTu, "TAXDTL.ANNEXED_FROM_TU", 4, DataColumnContentType.OptionalInt, 1059, 57),
				new FileColumnDefinition(FieldNames.SpecialFlag, "SPECIAL-FLAG", 2, DataColumnContentType.String, 1063, 58),
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			_fields = dict;
		}
		
		public static bool IsEndOfLineIndex(int index)
		{
			return index == GetField(FieldNames.EndOfLine).ZeroBasedStartingColumn;
		}

		public static FileColumnDefinition GetField(string key)
		{
			return _fields[key];
		}

		public static Notification VerifyColumns(DataloadFileLine line)
		{
			if (!IsEndOfLineIndex(line.Length))
			{
				return Notification.ErrorFor("Line " + line.LineNumber + " has " + line.Length + " characters but should have " + GetField(FieldNames.EndOfLine).ZeroBasedStartingColumn + " characters: "+line.OriginalString);
			}
			return line.VerifyColumns(_fields.Values);
		}

		public static IEnumerable<FileColumnDefinition> GetAll()
		{
			return _fields.Values;
		}
	}
}