using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class TheSoftwareGroupDataColumn
	{
		public static class FieldNames
		{
			public static readonly string SubjurisdictionCode = "SubjurisdictionCode";
			public static readonly string Receipt = "Receipt";
			public static readonly string AccountNumber = "AccountNumber";
			public static readonly string GeoNumber = "GeoNumber";
			public static readonly string Name = "Name";
			public static readonly string Address1 = "Address1";
			public static readonly string Address2 = "Address2";
			public static readonly string City = "City";
			public static readonly string State = "State";
			public static readonly string Zip = "Zip";
			public static readonly string MortgageLender = "MortgageLender";
			public static readonly string Description1 = "Description1";
			public static readonly string Description2 = "Description2";
			public static readonly string Description3 = "Description3";
			public static readonly string SitusAddress = "SitusAddress";
			public static readonly string PenaltyAndInterest = "PenaltyAndInterest";
			public static readonly string AttorneyFee = "AttorneyFee";
			public static readonly string Discount = "Discount";
			public static readonly string FreezeYear = "FreezeYear";
			public static readonly string FreezeCeiling = "FreezeCeiling";
			public static readonly string AssessedValue = "AssessedValue";
			public static readonly string PropExempt = "PropExempt";
			public static readonly string PropNetTaxable = "PropNetTaxable";
			public static readonly string TaxMO = "TaxMO";
			public static readonly string TaxIS = "TaxIS";
			public static readonly string TaxYear = "TaxYear";
			public static readonly string PaidDate = "PaidDate";
			public static readonly string PaidAmount = "PaidAmount";
			public static readonly string MortgageAccountNumber = "MortgageAccountNumber";
			public static readonly string MiscCode = "MiscCode";
			public static readonly string MiscCode2 = "MiscCode2";
			public static readonly string MiscCode3 = "MiscCode3";
			public static readonly string MiscCode4 = "MiscCode4";
			public static readonly string MiscCode5 = "MiscCode5";
			public static readonly string OwnerId = "OwnerId";
			public static readonly string TaxDueMO = "TaxDueMO";
			public static readonly string TaxDueIS = "TaxDueIS";
			public static readonly string MortLender = "MortLender";
			public static readonly string DeferralStartDate = "DeferralStartDate";
			public static readonly string DeferralEndDate = "DeferralEndDate";
			public static readonly string Address3 = "Address3";
			public static readonly string UndeliverableFlag = "UndeliverableFlag";
			public static readonly string ForeignFlag = "ForeignFlag";
			public static readonly string MobileHomeLienDate = "MobileHomeLienDate";
			public static readonly string MobileHomeRelDate = "MobileHomeRelDate";
			public static readonly string Exemptions = "Exemptions";
			public static readonly string DelinquencyDate = "DelinquencyDate";
			public static readonly string HalfPay = "HalfPay";
			public static readonly string ConfOwnerFlag = "ConfOwnerFlag";
			public static readonly string AltRefId2 = "AltRefId2";
			public static readonly string LegalActionCode = "LegalActionCode";
			public static readonly string RecordType = "RecordType";
			public static readonly string CadId = "CadId";
			public static readonly string EndRecordFiller = "EndRecordFiller";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}


		static TheSoftwareGroupDataColumn()
		{
			_fields = new Dictionary<SubType, Dictionary<string, FileColumnDefinition>>
			{
				{ SubType.Default, GetDefaultSubTypeFields() },
				{ SubType.AddSitus, GetAddSitusSubTypeFields() }
			};
		}

		private static Dictionary<string, FileColumnDefinition> GetDefaultSubTypeFields()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.SubjurisdictionCode, "I-JURIS", 5, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.Receipt, "I-RECEIPT", 10, DataColumnContentType.String, 6, 1),
				new FileColumnDefinition(FieldNames.AccountNumber, "I-PROP-ID", 10, DataColumnContentType.String, 16, 2),
				new FileColumnDefinition(FieldNames.GeoNumber, "I-ACCT", 25, DataColumnContentType.String, 26, 3),
				new FileColumnDefinition(FieldNames.Name, "I-NAME", 35, DataColumnContentType.String, 51, 4),
				new FileColumnDefinition(FieldNames.Address1, "I-ADDR1", 35, DataColumnContentType.String, 86, 5),
				new FileColumnDefinition(FieldNames.Address2, "I-ADDR2", 35, DataColumnContentType.String, 121, 6),
				new FileColumnDefinition(FieldNames.City, "I-CITY", 25, DataColumnContentType.String, 156, 7),
				new FileColumnDefinition(FieldNames.State, "I-STATE", 10, DataColumnContentType.String, 181, 8),
				new FileColumnDefinition(FieldNames.Zip, "I-ZIP", 10, DataColumnContentType.String, 191, 9),
				new FileColumnDefinition(FieldNames.MortgageLender, "I-MORTGAGE-LENDER", 4, DataColumnContentType.String, 201, 10),
				new FileColumnDefinition(FieldNames.Description1, "I-DESC1", 75, DataColumnContentType.String, 205, 11),
				new FileColumnDefinition(FieldNames.Description2, "I-DESC2", 75, DataColumnContentType.String, 280, 12),
				new FileColumnDefinition(FieldNames.Description3, "I-DESC3", 20, DataColumnContentType.String, 355, 13),
				new FileColumnDefinition(FieldNames.PenaltyAndInterest, "I-PANDI", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 375, 14),
				new FileColumnDefinition(FieldNames.AttorneyFee, "I-ATTYFEE", 10, DataColumnContentType.Decimal, 385, 15),
				new FileColumnDefinition(FieldNames.Discount, "I-DISCOUNT", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 395, 16),
				new FileColumnDefinition(FieldNames.FreezeYear, "I-FREEZE-YEAR", 2, DataColumnContentType.OptionalInt, 405, 17),
				new FileColumnDefinition(FieldNames.FreezeCeiling, "I-FREEZE-CEILING", 10, DataColumnContentType.Decimal, 407, 18),
				new FileColumnDefinition(FieldNames.AssessedValue, "I-ASSESSED-VALUE", 10, DataColumnContentType.Decimal, 417, 19),
				new FileColumnDefinition(FieldNames.PropExempt, "I-PROP-EXEMPT", 10, DataColumnContentType.Decimal, 427, 20),
				new FileColumnDefinition(FieldNames.PropNetTaxable, "I-PROP-NET-TAXABLE", 10, DataColumnContentType.Decimal, 437, 21),
				new FileColumnDefinition(FieldNames.TaxMO, "I-TAX-MO", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 447, 22),
				new FileColumnDefinition(FieldNames.TaxIS, "I-TAX-IS", 10, DataColumnContentType.Decimal, 457, 23),
				new FileColumnDefinition(FieldNames.TaxYear, "I-YEAR", 4, DataColumnContentType.Year, 467, 24),
				new FileColumnDefinition(FieldNames.PaidDate, "I-PAID-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 471, 25),
				new FileColumnDefinition(FieldNames.PaidAmount, "I-PAID-AMT", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 479, 26),
				new FileColumnDefinition(FieldNames.MortgageAccountNumber, "I-MORTGAGE-ACCT-NO", 18, DataColumnContentType.String, 489, 27),
				new FileColumnDefinition(FieldNames.MiscCode, "I-MISC-CODE", 5, DataColumnContentType.String, 507, 28),
				new FileColumnDefinition(FieldNames.MiscCode2, "I-MISC-CODE2", 5, DataColumnContentType.String, 512, 29),
				new FileColumnDefinition(FieldNames.MiscCode3, "I-MISC-CODE3", 5, DataColumnContentType.String, 517, 30),
				new FileColumnDefinition(FieldNames.MiscCode4, "I-MISC-CODE4", 5, DataColumnContentType.String, 522, 31),
				new FileColumnDefinition(FieldNames.MiscCode5, "I-MISC-CODE5", 5, DataColumnContentType.String, 527, 32),
				new FileColumnDefinition(FieldNames.OwnerId, "I-OWNER-ID", 10, DataColumnContentType.String, 532, 33),
				new FileColumnDefinition(FieldNames.TaxDueMO, "I-TAX-DUE-MO", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 542, 34),
				new FileColumnDefinition(FieldNames.TaxDueIS, "I-TAX-DUE-IS", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 552, 35),
				new FileColumnDefinition(FieldNames.MortLender, "I-MORT-LENDER", 10, DataColumnContentType.String, 562, 36),
				new FileColumnDefinition(FieldNames.DeferralStartDate, "DEFERRAL-START-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 572, 37),
				new FileColumnDefinition(FieldNames.DeferralEndDate, "DEFERRAL-END-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 580, 38),
				new FileColumnDefinition(FieldNames.Address3, "I-ADDR3", 35, DataColumnContentType.String, 588, 39),
				new FileColumnDefinition(FieldNames.UndeliverableFlag, "I-UNDELIVER-FLAG", 3, DataColumnContentType.String, 623, 40),
				new FileColumnDefinition(FieldNames.ForeignFlag, "I-FOREIGN-FLAG", 3, DataColumnContentType.String, 626, 41),
				new FileColumnDefinition(FieldNames.MobileHomeLienDate, "I-MHLIEN-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 629, 42),
				new FileColumnDefinition(FieldNames.MobileHomeRelDate, "I-MHREL-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 637, 43),
				new FileColumnDefinition(FieldNames.Exemptions, "I-EXEMPTIONS", 23, DataColumnContentType.String, 645, 44),
				new FileColumnDefinition(FieldNames.DelinquencyDate, "I-DELQ-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 668, 45),
				new FileColumnDefinition(FieldNames.HalfPay, "HALF-PAY", 1, DataColumnContentType.String, 676, 46),
				new FileColumnDefinition(FieldNames.ConfOwnerFlag, "CONF-OWNER-FLAG", 1, DataColumnContentType.String, 677, 47),
				new FileColumnDefinition(FieldNames.AltRefId2, "ALT-REF-ID2", 30, DataColumnContentType.String, 678, 48),
				new FileColumnDefinition(FieldNames.LegalActionCode, "LEGAL-ACTION-CODE", 80, DataColumnContentType.String, 708, 49),
				new FileColumnDefinition(FieldNames.RecordType, "RECORD-TYPE", 1, DataColumnContentType.String, 788, 50),
				new FileColumnDefinition(FieldNames.CadId, "CAD-ID", 60, DataColumnContentType.String, 789, 51),
				new FileColumnDefinition(FieldNames.EndRecordFiller, "END-RECORD-FILLER", 190, DataColumnContentType.String, 849, 52),
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		private static Dictionary<string, FileColumnDefinition> GetAddSitusSubTypeFields()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.SubjurisdictionCode, "I-JURIS", 5, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.Receipt, "I-RECEIPT", 10, DataColumnContentType.String, 6, 1),
				new FileColumnDefinition(FieldNames.AccountNumber, "I-PROP-ID", 10, DataColumnContentType.String, 16, 2),
				new FileColumnDefinition(FieldNames.GeoNumber, "I-ACCT", 25, DataColumnContentType.String, 26, 3),
				new FileColumnDefinition(FieldNames.Name, "I-NAME", 35, DataColumnContentType.String, 51, 4),
				new FileColumnDefinition(FieldNames.Address1, "I-ADDR1", 35, DataColumnContentType.String, 86, 5),
				new FileColumnDefinition(FieldNames.Address2, "I-ADDR2", 35, DataColumnContentType.String, 121, 6),
				new FileColumnDefinition(FieldNames.City, "I-CITY", 25, DataColumnContentType.String, 156, 7),
				new FileColumnDefinition(FieldNames.State, "I-STATE", 10, DataColumnContentType.String, 181, 8),
				new FileColumnDefinition(FieldNames.Zip, "I-ZIP", 10, DataColumnContentType.String, 191, 9),
				new FileColumnDefinition(FieldNames.MortgageLender, "I-MORTGAGE-LENDER", 4, DataColumnContentType.String, 201, 10),
				new FileColumnDefinition(FieldNames.Description1, "I-DESC1", 75, DataColumnContentType.String, 205, 11),
				new FileColumnDefinition(FieldNames.Description2, "I-DESC2", 75, DataColumnContentType.String, 280, 12),
				new FileColumnDefinition(FieldNames.Description3, "I-DESC3", 20, DataColumnContentType.String, 355, 13),
				new FileColumnDefinition(FieldNames.SitusAddress, "I-SITUS", 100, DataColumnContentType.String, 375, 14),
				new FileColumnDefinition(FieldNames.PenaltyAndInterest, "I-PANDI", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 475, 15),
				new FileColumnDefinition(FieldNames.AttorneyFee, "I-ATTYFEE", 10, DataColumnContentType.Decimal, 485, 16),
				new FileColumnDefinition(FieldNames.Discount, "I-DISCOUNT", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 495, 17),
				new FileColumnDefinition(FieldNames.FreezeYear, "I-FREEZE-YEAR", 2, DataColumnContentType.OptionalInt, 505, 18),
				new FileColumnDefinition(FieldNames.FreezeCeiling, "I-FREEZE-CEILING", 10, DataColumnContentType.Decimal, 507, 19),
				new FileColumnDefinition(FieldNames.AssessedValue, "I-ASSESSED-VALUE", 10, DataColumnContentType.Decimal, 517, 20),
				new FileColumnDefinition(FieldNames.PropExempt, "I-PROP-EXEMPT", 10, DataColumnContentType.Decimal, 527, 21),
				new FileColumnDefinition(FieldNames.PropNetTaxable, "I-PROP-NET-TAXABLE", 10, DataColumnContentType.Decimal, 537, 22),
				new FileColumnDefinition(FieldNames.TaxMO, "I-TAX-MO", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 547, 23),
				new FileColumnDefinition(FieldNames.TaxIS, "I-TAX-IS", 10, DataColumnContentType.Decimal, 557, 24),
				new FileColumnDefinition(FieldNames.TaxYear, "I-YEAR", 4, DataColumnContentType.Year, 567, 25),
				new FileColumnDefinition(FieldNames.PaidDate, "I-PAID-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 571, 26),
				new FileColumnDefinition(FieldNames.PaidAmount, "I-PAID-AMT", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 579, 27),
				new FileColumnDefinition(FieldNames.MortgageAccountNumber, "I-MORTGAGE-ACCT-NO", 18, DataColumnContentType.String, 589, 28),
				new FileColumnDefinition(FieldNames.MiscCode, "I-MISC-CODE", 5, DataColumnContentType.String, 607, 29),
				new FileColumnDefinition(FieldNames.MiscCode2, "I-MISC-CODE2", 5, DataColumnContentType.String, 612, 30),
				new FileColumnDefinition(FieldNames.MiscCode3, "I-MISC-CODE3", 5, DataColumnContentType.String, 617, 31),
				new FileColumnDefinition(FieldNames.MiscCode4, "I-MISC-CODE4", 5, DataColumnContentType.String, 622, 32),
				new FileColumnDefinition(FieldNames.MiscCode5, "I-MISC-CODE5", 5, DataColumnContentType.String, 627, 33),
				new FileColumnDefinition(FieldNames.OwnerId, "I-OWNER-ID", 10, DataColumnContentType.String, 632, 34),
				new FileColumnDefinition(FieldNames.TaxDueMO, "I-TAX-DUE-MO", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 642, 35),
				new FileColumnDefinition(FieldNames.TaxDueIS, "I-TAX-DUE-IS", 10, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 652, 36),
				new FileColumnDefinition(FieldNames.MortLender, "I-MORT-LENDER", 10, DataColumnContentType.String, 662, 37),
				new FileColumnDefinition(FieldNames.DeferralStartDate, "DEFERRAL-START-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 672, 38),
				new FileColumnDefinition(FieldNames.DeferralEndDate, "DEFERRAL-END-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 680, 39),
				new FileColumnDefinition(FieldNames.Address3, "I-ADDR3", 35, DataColumnContentType.String, 688, 40),
				new FileColumnDefinition(FieldNames.UndeliverableFlag, "I-UNDELIVER-FLAG", 3, DataColumnContentType.String, 723, 41),
				new FileColumnDefinition(FieldNames.ForeignFlag, "I-FOREIGN-FLAG", 3, DataColumnContentType.String, 726, 42),
				new FileColumnDefinition(FieldNames.MobileHomeLienDate, "I-MHLIEN-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 729, 43),
				new FileColumnDefinition(FieldNames.MobileHomeRelDate, "I-MHREL-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 737, 44),
				new FileColumnDefinition(FieldNames.Exemptions, "I-EXEMPTIONS", 23, DataColumnContentType.String, 745, 45),
				new FileColumnDefinition(FieldNames.DelinquencyDate, "I-DELQ-DATE", 8, DataColumnContentType.OptionalDate_MMDDYYYY, 768, 46),
				new FileColumnDefinition(FieldNames.HalfPay, "HALF-PAY", 1, DataColumnContentType.String, 776, 47),
				new FileColumnDefinition(FieldNames.ConfOwnerFlag, "CONF-OWNER-FLAG", 1, DataColumnContentType.String, 777, 48),
				new FileColumnDefinition(FieldNames.AltRefId2, "ALT-REF-ID2", 30, DataColumnContentType.String, 778, 49),
				new FileColumnDefinition(FieldNames.LegalActionCode, "LEGAL-ACTION-CODE", 80, DataColumnContentType.String, 808, 50),
				new FileColumnDefinition(FieldNames.RecordType, "RECORD-TYPE", 1, DataColumnContentType.String, 888, 51),
				new FileColumnDefinition(FieldNames.CadId, "CAD-ID", 60, DataColumnContentType.String, 889, 52),
				new FileColumnDefinition(FieldNames.EndRecordFiller, "END-RECORD-FILLER", 190, DataColumnContentType.String, 949, 53),
			};
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}
		
		private static readonly Dictionary<SubType, Dictionary<string, FileColumnDefinition>> _fields;

		public static bool IsEndOfLineIndex(int index)
		{
			return index == GetField(SubType.Default, FieldNames.EndOfLine)?.ZeroBasedStartingColumn || 
			       index == GetField(SubType.AddSitus,FieldNames.EndOfLine)?.ZeroBasedStartingColumn;
		}

		[CanBeNull]
		public static FileColumnDefinition GetField(SubType subType, string key)
		{
			var columnDefinitions = _fields[subType];
			if (columnDefinitions.TryGetValue(key, out var definition))
			{
				return definition;
			}

			return null;
		}

		public static SubType GetSubType(string line)
		{
			foreach (var subType in _fields.Keys)
			{
				var fileColumnDefinition = GetField(subType, FieldNames.RecordType);
				if (fileColumnDefinition is null)
				{
					continue;
				}
				if (line.Length < fileColumnDefinition.ZeroBasedStartingColumn + fileColumnDefinition.Length)
				{
					continue;
				}
				var value = line.Substring(fileColumnDefinition.ZeroBasedStartingColumn, fileColumnDefinition.Length);
				if (value == "2")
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
			AddSitus = 20
		}

		public static Notification VerifyColumns(SubType subType, DataloadFileLine line)
		{
			if (!IsEndOfLineIndex(line.Length))
			{
				return Notification.ErrorFor("Line " + line.LineNumber + " has " + line.Length + " characters but should have " + GetField(subType, FieldNames.EndOfLine)?.ZeroBasedStartingColumn + " characters: " + line.OriginalString);
            }

			var fields = _fields[subType].Values;
			return line.VerifyColumns(fields);
		}
	}
}