using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class CapitalAppraisalGroupDataColumn
	{
		public static class FieldNames
		{
			public static readonly string AsOfTimestamp = "AsOfTimestamp";
			public static readonly string ClientCode = "ClientCode";
			public static readonly string AccountNumber = "AccountNumber";
			public static readonly string AccountCrossRef = "AccountCrossRef";
			public static readonly string AlternateCrossRef = "AlternateCrossRef";
			public static readonly string PropertyType = "PropertyType";
			public static readonly string OwnerKey = "OwnerKey";
			public static readonly string OwnerCrossRef = "OwnerCrossRef";
			public static readonly string OwnerName1 = "OwnerName1";
			public static readonly string OwnerName2 = "OwnerName2";
			public static readonly string OwnerNameDba = "OwnerNameDba";
			public static readonly string Address1 = "Address1";
			public static readonly string Address2 = "Address2";
			public static readonly string Address3 = "Address3";
			public static readonly string City = "City";
			public static readonly string State = "State";
			public static readonly string PostalCode = "PostalCode";
			public static readonly string HoldMailFlag = "HoldMailFlag";
			public static readonly string Legal1 = "Legal1";
			public static readonly string Legal2 = "Legal2";
			public static readonly string Legal3 = "Legal3";
			public static readonly string Legal4 = "Legal4";
			public static readonly string Legal5 = "Legal5";
			public static readonly string Legal6 = "Legal6";
			public static readonly string BankruptcyFlag = "BankruptcyFlag";
			public static readonly string Uncollectable = "Uncollectable";
			public static readonly string TaxDeferType = "TaxDeferType";
			public static readonly string DeferBeginDate = "DeferBeginDate";
			public static readonly string DeferEndDate = "DeferEndDate";
			public static readonly string ComptrollerPuc = "ComptrollerPuc";
			public static readonly string UndividedInterestFraction = "UndividedInterestFraction";
			public static readonly string TypeInterest = "TypeInterest";
			public static readonly string CauseKey = "CauseKey";
			public static readonly string CauseCrossRef = "CauseCrossRef";
			public static readonly string CauseDesc = "CauseDesc";
			public static readonly string MortgageCompanyKey = "MortgageCompanyKey";
			public static readonly string MortgageCompanyCode = "MortgageCompanyCode";
			public static readonly string MortgageCompanyName = "MortgageCompanyName";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}


		private static readonly Dictionary<string, FileColumnDefinition> _fields;


		static CapitalAppraisalGroupDataColumn()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.AsOfTimestamp, "DTASOF", 14, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.ClientCode, "DTAUDCCD", 4, DataColumnContentType.String, 15, 1),
				new FileColumnDefinition(FieldNames.AccountNumber, "DTACCKEY", 8, DataColumnContentType.String, 19, 2),
				new FileColumnDefinition(FieldNames.AccountCrossRef, "DTAXRXRF", 40, DataColumnContentType.String, 27, 3),
				new FileColumnDefinition(FieldNames.AlternateCrossRef, "DTAXRXRF2", 40, DataColumnContentType.String, 67, 4),
				new FileColumnDefinition(FieldNames.PropertyType, "DTPRPTYP", 4, DataColumnContentType.String, 107, 5),
				new FileColumnDefinition(FieldNames.OwnerKey, "DTOWNKEY", 8, DataColumnContentType.String, 111, 6),
				new FileColumnDefinition(FieldNames.OwnerCrossRef, "DTOXRXRF", 60, DataColumnContentType.String, 119,7),
				new FileColumnDefinition(FieldNames.OwnerName1, "DTOWNNM1", 35, DataColumnContentType.String, 179, 8),
				new FileColumnDefinition(FieldNames.OwnerName2, "DTOWNNM2", 35, DataColumnContentType.String, 214, 9),
				new FileColumnDefinition(FieldNames.OwnerNameDba, "DTOWNDBA", 30, DataColumnContentType.String, 249, 10),
				new FileColumnDefinition(FieldNames.Address1, "DTADDAD1", 35, DataColumnContentType.String, 279, 11),
				new FileColumnDefinition(FieldNames.Address2, "DTADDAD2", 35, DataColumnContentType.String, 314, 12),
				new FileColumnDefinition(FieldNames.Address3, "DTADDAD3", 35, DataColumnContentType.String, 349, 13),
				new FileColumnDefinition(FieldNames.City, "DTADDCTY", 24, DataColumnContentType.String, 384, 14),
				new FileColumnDefinition(FieldNames.State, "DTADDSTA", 2, DataColumnContentType.String, 408, 15),
				new FileColumnDefinition(FieldNames.PostalCode, "DTADDPST", 20, DataColumnContentType.String, 410, 16),
				new FileColumnDefinition(FieldNames.HoldMailFlag, "DTADDHLD", 1, DataColumnContentType.TF, 430, 17),
				new FileColumnDefinition(FieldNames.Legal1, "DTACCLG1", 40, DataColumnContentType.String, 431, 18),
				new FileColumnDefinition(FieldNames.Legal2, "DTACCLG2", 40, DataColumnContentType.String, 471, 19),
				new FileColumnDefinition(FieldNames.Legal3, "DTACCLG3", 40, DataColumnContentType.String, 511, 20),
				new FileColumnDefinition(FieldNames.Legal4, "DTACCLG4", 40, DataColumnContentType.String, 551, 21),
				new FileColumnDefinition(FieldNames.Legal5, "DTACCLG5", 40, DataColumnContentType.String, 591, 22),
				new FileColumnDefinition(FieldNames.Legal6, "DTACCLG6", 40, DataColumnContentType.String, 631, 23),
				new FileColumnDefinition(FieldNames.BankruptcyFlag, "DTACCBRF", 1, DataColumnContentType.TF, 671, 24),
				new FileColumnDefinition(FieldNames.Uncollectable, "DTACCUCF", 1, DataColumnContentType.TF, 672, 25),
				new FileColumnDefinition(FieldNames.TaxDeferType, "DTACCDFR", 4, DataColumnContentType.String, 673, 26),
				new FileColumnDefinition(FieldNames.DeferBeginDate, "DTACCDDT", 8, DataColumnContentType.Date_YYYYMMDD, 677, 27),
				new FileColumnDefinition(FieldNames.DeferEndDate, "DTACCDET", 8, DataColumnContentType.Date_YYYYMMDD, 685, 28),
				new FileColumnDefinition(FieldNames.ComptrollerPuc, "DTATYPUC", 4, DataColumnContentType.String, 693, 29),
				new FileColumnDefinition(FieldNames.UndividedInterestFraction, "DTATYUDI", 7, DataColumnContentType.String, 697, 30),
				new FileColumnDefinition(FieldNames.TypeInterest, "DTATYTIN", 1, DataColumnContentType.String, 704, 31),
				new FileColumnDefinition(FieldNames.CauseKey, "DTLAWKEY", 8, DataColumnContentType.String, 705, 32),
				new FileColumnDefinition(FieldNames.CauseCrossRef, "DTLXRXRF", 40, DataColumnContentType.String, 713, 33),
				new FileColumnDefinition(FieldNames.CauseDesc, "DTLAWDSC", 40, DataColumnContentType.String, 753, 34),
				new FileColumnDefinition(FieldNames.MortgageCompanyKey, "DTMORKEY", 8, DataColumnContentType.String, 793, 35),
				new FileColumnDefinition(FieldNames.MortgageCompanyCode, "DTMORCOD", 4, DataColumnContentType.String, 801, 36),
				new FileColumnDefinition(FieldNames.MortgageCompanyName, "DTMORNAM", 35, DataColumnContentType.String, 805, 37),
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
				return Notification.ErrorFor("Line " + line.LineNumber + " has " + line.Length + " characters but should have " + GetField(FieldNames.EndOfLine).ZeroBasedStartingColumn + " characters: " + line.OriginalString);
            }
			return line.VerifyColumns(_fields.Values);
		}

		public static IEnumerable<FileColumnDefinition> GetAll()
		{
			return _fields.Values;
		}

	}
}