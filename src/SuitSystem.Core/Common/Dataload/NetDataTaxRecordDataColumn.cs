using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class NetDataTaxRecordDataColumn
	{

		public static class FieldNames
		{
			public static readonly string FileType = "REC_CNT";
			public static readonly string AccountNumber = "ACCOUNT_NO";
			public static readonly string TaxYear = "ROLL_YEAR";
			public static readonly string TaxAgency1 = "AGENCY_1";
			public static readonly string TaxAgency2 = "AGENCY_2";
			public static readonly string TaxAgency3 = "AGENCY_3";
			public static readonly string TaxAgency4 = "AGENCY_4";
			public static readonly string TaxAgency5 = "AGENCY_5";
			public static readonly string TaxAgency6 = "AGENCY_6";
			public static readonly string TaxAgency7 = "AGENCY_7";
			public static readonly string TaxAgency8 = "AGENCY_8";
			public static readonly string TaxAgency9 = "AGENCY_9";
			public static readonly string TaxAgency10 = "AGENCY_10";
			public static readonly string TaxAgency1TaxDue = "DUE_1";
			public static readonly string TaxAgency2TaxDue = "DUE_2";
			public static readonly string TaxAgency3TaxDue = "DUE_3";
			public static readonly string TaxAgency4TaxDue = "DUE_4";
			public static readonly string TaxAgency5TaxDue = "DUE_5";
			public static readonly string TaxAgency6TaxDue = "DUE_6";
			public static readonly string TaxAgency7TaxDue = "DUE_7";
			public static readonly string TaxAgency8TaxDue = "DUE_8";
			public static readonly string TaxAgency9TaxDue = "DUE_9";
			public static readonly string TaxAgency10TaxDue = "DUE_10";
			public static readonly string CourtCost = "COURT_COST";
			public static readonly string AbstractFees = "ABSTRACT_FEES";
			public static readonly string OtherFees = "OTHER_FEES";
			public static readonly string Penalty1Number1 = "PENALTY_1_1";
			public static readonly string Penalty2Number1 = "PENALTY_2_1";
			public static readonly string Penalty3Number1 = "PENALTY_3_1";
			public static readonly string Penalty4Number1 = "PENALTY_4_1";
			public static readonly string Penalty5Number1 = "PENALTY_5_1";
			public static readonly string Penalty6Number1 = "PENALTY_6_1";
			public static readonly string Penalty7Number1 = "PENALTY_7_1";
			public static readonly string Penalty8Number1 = "PENALTY_8_1";
			public static readonly string Penalty9Number1 = "PENALTY_9_1";
			public static readonly string Penalty10Number1 = "PENALTY_10_1";
			public static readonly string AttorneyFees1Number1 = "ATTY_FEES_1_1";
			public static readonly string AttorneyFees2Number1 = "ATTY_FEES_2_1";
			public static readonly string AttorneyFees3Number1 = "ATTY_FEES_3_1";
			public static readonly string AttorneyFees4Number1 = "ATTY_FEES_4_1";
			public static readonly string AttorneyFees5Number1 = "ATTY_FEES_5_1";
			public static readonly string AttorneyFees6Number1 = "ATTY_FEES_6_1";
			public static readonly string AttorneyFees7Number1 = "ATTY_FEES_7_1";
			public static readonly string AttorneyFees8Number1 = "ATTY_FEES_8_1";
			public static readonly string AttorneyFees9Number1 = "ATTY_FEES_9_1";
			public static readonly string AttorneyFees10Number1 = "ATTY_FEES_10_1";
			public static readonly string TotalNumber1 = "ATTY_TOTAL_10_1";
			public static readonly string Penalty1Number2 = "PENALTY_1_2";
			public static readonly string Penalty2Number2 = "PENALTY_2_2";
			public static readonly string Penalty3Number2 = "PENALTY_3_2";
			public static readonly string Penalty4Number2 = "PENALTY_4_2";
			public static readonly string Penalty5Number2 = "PENALTY_5_2";
			public static readonly string Penalty6Number2 = "PENALTY_6_2";
			public static readonly string Penalty7Number2 = "PENALTY_7_2";
			public static readonly string Penalty8Number2 = "PENALTY_8_2";
			public static readonly string Penalty9Number2 = "PENALTY_9_2";
			public static readonly string Penalty10Number2 = "PENALTY_10_2";
			public static readonly string AttorneyFees1Number2 = "ATTY_FEES_1_2";
			public static readonly string AttorneyFees2Number2 = "ATTY_FEES_2_2";
			public static readonly string AttorneyFees3Number2 = "ATTY_FEES_3_2";
			public static readonly string AttorneyFees4Number2 = "ATTY_FEES_4_2";
			public static readonly string AttorneyFees5Number2 = "ATTY_FEES_5_2";
			public static readonly string AttorneyFees6Number2 = "ATTY_FEES_6_2";
			public static readonly string AttorneyFees7Number2 = "ATTY_FEES_7_2";
			public static readonly string AttorneyFees8Number2 = "ATTY_FEES_8_2";
			public static readonly string AttorneyFees9Number2 = "ATTY_FEES_9_2";
			public static readonly string AttorneyFees10Number2 = "ATTY_FEES_10_2";
			public static readonly string TotalNumber2 = "ATTY_TOTAL_10_2";
			public static readonly string Penalty1Number3 = "PENALTY_1_3";
			public static readonly string Penalty2Number3 = "PENALTY_2_3";
			public static readonly string Penalty3Number3 = "PENALTY_3_3";
			public static readonly string Penalty4Number3 = "PENALTY_4_3";
			public static readonly string Penalty5Number3 = "PENALTY_5_3";
			public static readonly string Penalty6Number3 = "PENALTY_6_3";
			public static readonly string Penalty7Number3 = "PENALTY_7_3";
			public static readonly string Penalty8Number3 = "PENALTY_8_3";
			public static readonly string Penalty9Number3 = "PENALTY_9_3";
			public static readonly string Penalty10Number3 = "PENALTY_10_3";
			public static readonly string AttorneyFees1Number3 = "ATTY_FEES_1_3";
			public static readonly string AttorneyFees2Number3 = "ATTY_FEES_2_3";
			public static readonly string AttorneyFees3Number3 = "ATTY_FEES_3_3";
			public static readonly string AttorneyFees4Number3 = "ATTY_FEES_4_3";
			public static readonly string AttorneyFees5Number3 = "ATTY_FEES_5_3";
			public static readonly string AttorneyFees6Number3 = "ATTY_FEES_6_3";
			public static readonly string AttorneyFees7Number3 = "ATTY_FEES_7_3";
			public static readonly string AttorneyFees8Number3 = "ATTY_FEES_8_3";
			public static readonly string AttorneyFees9Number3 = "ATTY_FEES_9_3";
			public static readonly string AttorneyFees10Number3 = "ATTY_FEES_10_3";
			public static readonly string TotalNumber3 = "ATTY_TOTAL_10_3";
			public static readonly string Penalty1Number4 = "PENALTY_1_4";
			public static readonly string Penalty2Number4 = "PENALTY_2_4";
			public static readonly string Penalty3Number4 = "PENALTY_3_4";
			public static readonly string Penalty4Number4 = "PENALTY_4_4";
			public static readonly string Penalty5Number4 = "PENALTY_5_4";
			public static readonly string Penalty6Number4 = "PENALTY_6_4";
			public static readonly string Penalty7Number4 = "PENALTY_7_4";
			public static readonly string Penalty8Number4 = "PENALTY_8_4";
			public static readonly string Penalty9Number4 = "PENALTY_9_4";
			public static readonly string Penalty10Number4 = "PENALTY_10_4";
			public static readonly string AttorneyFees1Number4 = "ATTY_FEES_1_4";
			public static readonly string AttorneyFees2Number4 = "ATTY_FEES_2_4";
			public static readonly string AttorneyFees3Number4 = "ATTY_FEES_3_4";
			public static readonly string AttorneyFees4Number4 = "ATTY_FEES_4_4";
			public static readonly string AttorneyFees5Number4 = "ATTY_FEES_5_4";
			public static readonly string AttorneyFees6Number4 = "ATTY_FEES_6_4";
			public static readonly string AttorneyFees7Number4 = "ATTY_FEES_7_4";
			public static readonly string AttorneyFees8Number4 = "ATTY_FEES_8_4";
			public static readonly string AttorneyFees9Number4 = "ATTY_FEES_9_4";
			public static readonly string AttorneyFees10Number4 = "ATTY_FEES_10_4";
			public static readonly string TotalNumber4 = "ATTY_TOTAL_10_4";
			public static readonly string AgRollbackDate = "AG_ROLL_BACK";
			public static readonly string DueDateYear = "DueDateYear";
			public static readonly string DueDateMonth = "DueDateMonth";
			public static readonly string StatementNumber = "STATEMENT_NO";
			public static readonly string Filler1 = "Filler1";
			public static readonly string RenditionPenaltyDue1 = "RENDITION_PEN_1";
			public static readonly string RenditionPenaltyDue2 = "RENDITION_PEN_2";
			public static readonly string RenditionPenaltyDue3 = "RENDITION_PEN_3";
			public static readonly string RenditionPenaltyDue4 = "RENDITION_PEN_4";
			public static readonly string RenditionPenaltyDue5 = "RENDITION_PEN_5";
			public static readonly string RenditionPenaltyDue6 = "RENDITION_PEN_6";
			public static readonly string RenditionPenaltyDue7 = "RENDITION_PEN_7";
			public static readonly string RenditionPenaltyDue8 = "RENDITION_PEN_8";
			public static readonly string RenditionPenaltyDue9 = "RENDITION_PEN_9";
			public static readonly string RenditionPenaltyDue10 = "RENDITION_PEN_10";
			public static readonly string AttorneyFeesYearMonth1 = "ATTY_FEE_DATE_1";
			public static readonly string AttorneyFeesYearMonth2 = "ATTY_FEE_DATE_2";
			public static readonly string AttorneyFeesYearMonth3 = "ATTY_FEE_DATE_3";
			public static readonly string AttorneyFeesYearMonth4 = "ATTY_FEE_DATE_4";
			public static readonly string AttorneyFeesYearMonth5 = "ATTY_FEE_DATE_5";
			public static readonly string AttorneyFeesYearMonth6 = "ATTY_FEE_DATE_6";
			public static readonly string AttorneyFeesYearMonth7 = "ATTY_FEE_DATE_7";
			public static readonly string AttorneyFeesYearMonth8 = "ATTY_FEE_DATE_8";
			public static readonly string AttorneyFeesYearMonth9 = "ATTY_FEE_DATE_9";
			public static readonly string AttorneyFeesYearMonth10 = "ATTY_FEE_DATE_10";
			public static readonly string YearInactiveSw = "YEAR_INACT_SW";
			public static readonly string DatePaidYear = "DatePaidYear";
			public static readonly string DatePaidMonth = "DatePaidMonth";
			public static readonly string DatePaidDay = "DATE_PAID";
			public static readonly string CadAccountNumber = "CAD_ACCT_NO";
			public static readonly string Filler2 = "Filler2";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}

		
		static NetDataTaxRecordDataColumn()
		{
			_fields = new Dictionary<SubType, Dictionary<string, FileColumnDefinition>>
			{
				{ SubType.Before_20200801, GetBefore20200801SubTypeFields() },
				{ SubType.Current, GetCurrentSubTypeFields() }
			};
		}

		
		private static Dictionary<string,FileColumnDefinition> GetBefore20200801SubTypeFields()
		{
			var columnDefinitions = GetDefaultColumnDefinitions().Concat(new []
			{
				new FileColumnDefinition(FieldNames.Filler2, FieldNames.Filler2, 36, DataColumnContentType.String, 965, 139),
			}).ToArray();
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		

		private static Dictionary<string,FileColumnDefinition> GetCurrentSubTypeFields()
		{
			var columnDefinitions = GetDefaultColumnDefinitions().Concat(new[]
			{
				new FileColumnDefinition(FieldNames.CadAccountNumber, FieldNames.CadAccountNumber, 50, DataColumnContentType.String, 965, 139),
				new FileColumnDefinition(FieldNames.Filler2, FieldNames.Filler2, 36, DataColumnContentType.String, 1015, 140),
			}).ToArray();
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		private static IEnumerable<FileColumnDefinition> GetDefaultColumnDefinitions()
		{
			var columnDefinitions = new[]
			{
				new FileColumnDefinition(FieldNames.FileType, "file-type", 1, DataColumnContentType.String, 1, 0),
				new FileColumnDefinition(FieldNames.AccountNumber, "account-number", 25, DataColumnContentType.String, 2, 1),
				new FileColumnDefinition(FieldNames.TaxYear, "tax-year", 4, DataColumnContentType.Year, 27, 2),
				new FileColumnDefinition(FieldNames.TaxAgency1, "tax-agency-1", 4, DataColumnContentType.String, 31, 3),
				new FileColumnDefinition(FieldNames.TaxAgency2, "tax-agency-2", 4, DataColumnContentType.String, 35, 4),
				new FileColumnDefinition(FieldNames.TaxAgency3, "tax-agency-3", 4, DataColumnContentType.String, 39, 5),
				new FileColumnDefinition(FieldNames.TaxAgency4, "tax-agency-4", 4, DataColumnContentType.String, 43, 6),
				new FileColumnDefinition(FieldNames.TaxAgency5, "tax-agency-5", 4, DataColumnContentType.String, 47, 7),
				new FileColumnDefinition(FieldNames.TaxAgency6, "tax-agency-6", 4, DataColumnContentType.String, 51, 8),
				new FileColumnDefinition(FieldNames.TaxAgency7, "tax-agency-7", 4, DataColumnContentType.String, 55, 9),
				new FileColumnDefinition(FieldNames.TaxAgency8, "tax-agency-8", 4, DataColumnContentType.String, 59, 10),
				new FileColumnDefinition(FieldNames.TaxAgency9, "tax-agency-9", 4, DataColumnContentType.String, 63, 11),
				new FileColumnDefinition(FieldNames.TaxAgency10, "tax-agency-10", 4, DataColumnContentType.String, 67, 12),
				new FileColumnDefinition(FieldNames.TaxAgency1TaxDue, "tax-agency-1-tax-due", 9, DataColumnContentType.Decimal, 71, 13),
				new FileColumnDefinition(FieldNames.TaxAgency2TaxDue, "tax-agency-2-tax-due", 9, DataColumnContentType.Decimal, 80, 14),
				new FileColumnDefinition(FieldNames.TaxAgency3TaxDue, "tax-agency-3-tax-due", 9, DataColumnContentType.Decimal, 89, 15),
				new FileColumnDefinition(FieldNames.TaxAgency4TaxDue, "tax-agency-4-tax-due", 9, DataColumnContentType.Decimal, 98, 16),
				new FileColumnDefinition(FieldNames.TaxAgency5TaxDue, "tax-agency-5-tax-due", 9, DataColumnContentType.Decimal, 107, 17),
				new FileColumnDefinition(FieldNames.TaxAgency6TaxDue, "tax-agency-6-tax-due", 9, DataColumnContentType.Decimal, 116, 18),
				new FileColumnDefinition(FieldNames.TaxAgency7TaxDue, "tax-agency-7-tax-due", 9, DataColumnContentType.Decimal, 125, 19),
				new FileColumnDefinition(FieldNames.TaxAgency8TaxDue, "tax-agency-8-tax-due", 9, DataColumnContentType.Decimal, 134, 20),
				new FileColumnDefinition(FieldNames.TaxAgency9TaxDue, "tax-agency-9-tax-due", 9, DataColumnContentType.Decimal, 143, 21),
				new FileColumnDefinition(FieldNames.TaxAgency10TaxDue, "tax-agency-10-tax-due", 9, DataColumnContentType.Decimal, 152, 22),
				new FileColumnDefinition(FieldNames.CourtCost, "court-cost", 9, DataColumnContentType.Decimal, 161, 23),
				new FileColumnDefinition(FieldNames.AbstractFees, "abstract-fees", 9, DataColumnContentType.Decimal, 170, 24),
				new FileColumnDefinition(FieldNames.OtherFees, "other-fees", 9, DataColumnContentType.Decimal, 179, 25),
				new FileColumnDefinition(FieldNames.Penalty1Number1, "penalty-1-number-1", 7, DataColumnContentType.Decimal, 188, 26),
				new FileColumnDefinition(FieldNames.Penalty2Number1, "penalty-2-number-1", 7, DataColumnContentType.Decimal, 195, 27),
				new FileColumnDefinition(FieldNames.Penalty3Number1, "penalty-3-number-1", 7, DataColumnContentType.Decimal, 202, 28),
				new FileColumnDefinition(FieldNames.Penalty4Number1, "penalty-4-number-1", 7, DataColumnContentType.Decimal, 209, 29),
				new FileColumnDefinition(FieldNames.Penalty5Number1, "penalty-5-number-1", 7, DataColumnContentType.Decimal, 216, 30),
				new FileColumnDefinition(FieldNames.Penalty6Number1, "penalty-6-number-1", 7, DataColumnContentType.Decimal, 223, 31),
				new FileColumnDefinition(FieldNames.Penalty7Number1, "penalty-7-number-1", 7, DataColumnContentType.Decimal, 230, 32),
				new FileColumnDefinition(FieldNames.Penalty8Number1, "penalty-8-number-1", 7, DataColumnContentType.Decimal, 237, 33),
				new FileColumnDefinition(FieldNames.Penalty9Number1, "penalty-9-number-1", 7, DataColumnContentType.Decimal, 244, 34),
				new FileColumnDefinition(FieldNames.Penalty10Number1, "penalty-10-number-1", 7, DataColumnContentType.Decimal, 251, 35),
				new FileColumnDefinition(FieldNames.AttorneyFees1Number1, "attorney-fees-1-number-1", 7, DataColumnContentType.Decimal, 258, 36),
				new FileColumnDefinition(FieldNames.AttorneyFees2Number1, "attorney-fees-2-number-1", 7, DataColumnContentType.Decimal, 265, 37),
				new FileColumnDefinition(FieldNames.AttorneyFees3Number1, "attorney-fees-3-number-1", 7, DataColumnContentType.Decimal, 272, 38),
				new FileColumnDefinition(FieldNames.AttorneyFees4Number1, "attorney-fees-4-number-1", 7, DataColumnContentType.Decimal, 279, 39),
				new FileColumnDefinition(FieldNames.AttorneyFees5Number1, "attorney-fees-5-number-1", 7, DataColumnContentType.Decimal, 286, 40),
				new FileColumnDefinition(FieldNames.AttorneyFees6Number1, "attorney-fees-6-number-1", 7, DataColumnContentType.Decimal, 293, 41),
				new FileColumnDefinition(FieldNames.AttorneyFees7Number1, "attorney-fees-7-number-1", 7, DataColumnContentType.Decimal, 300, 42),
				new FileColumnDefinition(FieldNames.AttorneyFees8Number1, "attorney-fees-8-number-1", 7, DataColumnContentType.Decimal, 307, 43),
				new FileColumnDefinition(FieldNames.AttorneyFees9Number1, "attorney-fees-9-number-1", 7, DataColumnContentType.Decimal, 314, 44),
				new FileColumnDefinition(FieldNames.AttorneyFees10Number1, "attorney-fees-10-number-1", 7, DataColumnContentType.Decimal, 321, 45),
				new FileColumnDefinition(FieldNames.TotalNumber1, "total-number-1", 9, DataColumnContentType.Decimal, 328, 46),
				new FileColumnDefinition(FieldNames.Penalty1Number2, "penalty-1-number-2", 7, DataColumnContentType.Decimal, 337, 47),
				new FileColumnDefinition(FieldNames.Penalty2Number2, "penalty-2-number-2", 7, DataColumnContentType.Decimal, 344, 48),
				new FileColumnDefinition(FieldNames.Penalty3Number2, "penalty-3-number-2", 7, DataColumnContentType.Decimal, 351, 49),
				new FileColumnDefinition(FieldNames.Penalty4Number2, "penalty-4-number-2", 7, DataColumnContentType.Decimal, 358, 50),
				new FileColumnDefinition(FieldNames.Penalty5Number2, "penalty-5-number-2", 7, DataColumnContentType.Decimal, 365, 51),
				new FileColumnDefinition(FieldNames.Penalty6Number2, "penalty-6-number-2", 7, DataColumnContentType.Decimal, 372, 52),
				new FileColumnDefinition(FieldNames.Penalty7Number2, "penalty-7-number-2", 7, DataColumnContentType.Decimal, 379, 53),
				new FileColumnDefinition(FieldNames.Penalty8Number2, "penalty-8-number-2", 7, DataColumnContentType.Decimal, 386, 54),
				new FileColumnDefinition(FieldNames.Penalty9Number2, "penalty-9-number-2", 7, DataColumnContentType.Decimal, 393, 55),
				new FileColumnDefinition(FieldNames.Penalty10Number2, "penalty-10-number-2", 7, DataColumnContentType.Decimal, 400, 56),
				new FileColumnDefinition(FieldNames.AttorneyFees1Number2, "attorney-fees-1-number-2", 7, DataColumnContentType.Decimal, 407, 57),
				new FileColumnDefinition(FieldNames.AttorneyFees2Number2, "attorney-fees-2-number-2", 7, DataColumnContentType.Decimal, 414, 58),
				new FileColumnDefinition(FieldNames.AttorneyFees3Number2, "attorney-fees-3-number-2", 7, DataColumnContentType.Decimal, 421, 59),
				new FileColumnDefinition(FieldNames.AttorneyFees4Number2, "attorney-fees-4-number-2", 7, DataColumnContentType.Decimal, 428, 60),
				new FileColumnDefinition(FieldNames.AttorneyFees5Number2, "attorney-fees-5-number-2", 7, DataColumnContentType.Decimal, 435, 61),
				new FileColumnDefinition(FieldNames.AttorneyFees6Number2, "attorney-fees-6-number-2", 7, DataColumnContentType.Decimal, 442, 62),
				new FileColumnDefinition(FieldNames.AttorneyFees7Number2, "attorney-fees-7-number-2", 7, DataColumnContentType.Decimal, 449, 63),
				new FileColumnDefinition(FieldNames.AttorneyFees8Number2, "attorney-fees-8-number-2", 7, DataColumnContentType.Decimal, 456, 64),
				new FileColumnDefinition(FieldNames.AttorneyFees9Number2, "attorney-fees-9-number-2", 7, DataColumnContentType.Decimal, 463, 65),
				new FileColumnDefinition(FieldNames.AttorneyFees10Number2, "attorney-fees-10-number-2", 7, DataColumnContentType.Decimal, 470, 66),
				new FileColumnDefinition(FieldNames.TotalNumber2, "total-number-2", 9, DataColumnContentType.Decimal, 477, 67),
				new FileColumnDefinition(FieldNames.Penalty1Number3, "penalty-1-number-3", 7, DataColumnContentType.Decimal, 486, 68),
				new FileColumnDefinition(FieldNames.Penalty2Number3, "penalty-2-number-3", 7, DataColumnContentType.Decimal, 493, 69),
				new FileColumnDefinition(FieldNames.Penalty3Number3, "penalty-3-number-3", 7, DataColumnContentType.Decimal, 500, 70),
				new FileColumnDefinition(FieldNames.Penalty4Number3, "penalty-4-number-3", 7, DataColumnContentType.Decimal, 507, 71),
				new FileColumnDefinition(FieldNames.Penalty5Number3, "penalty-5-number-3", 7, DataColumnContentType.Decimal, 514, 72),
				new FileColumnDefinition(FieldNames.Penalty6Number3, "penalty-6-number-3", 7, DataColumnContentType.Decimal, 521, 73),
				new FileColumnDefinition(FieldNames.Penalty7Number3, "penalty-7-number-3", 7, DataColumnContentType.Decimal, 528, 74),
				new FileColumnDefinition(FieldNames.Penalty8Number3, "penalty-8-number-3", 7, DataColumnContentType.Decimal, 535, 75),
				new FileColumnDefinition(FieldNames.Penalty9Number3, "penalty-9-number-3", 7, DataColumnContentType.Decimal, 542, 76),
				new FileColumnDefinition(FieldNames.Penalty10Number3, "penalty-10-number-3", 7, DataColumnContentType.Decimal, 549, 77),
				new FileColumnDefinition(FieldNames.AttorneyFees1Number3, "attorney-fees-1-number-3", 7, DataColumnContentType.Decimal, 556, 78),
				new FileColumnDefinition(FieldNames.AttorneyFees2Number3, "attorney-fees-2-number-3", 7, DataColumnContentType.Decimal, 563, 79),
				new FileColumnDefinition(FieldNames.AttorneyFees3Number3, "attorney-fees-3-number-3", 7, DataColumnContentType.Decimal, 570, 80),
				new FileColumnDefinition(FieldNames.AttorneyFees4Number3, "attorney-fees-4-number-3", 7, DataColumnContentType.Decimal, 577, 81),
				new FileColumnDefinition(FieldNames.AttorneyFees5Number3, "attorney-fees-5-number-3", 7, DataColumnContentType.Decimal, 584, 82),
				new FileColumnDefinition(FieldNames.AttorneyFees6Number3, "attorney-fees-6-number-3", 7, DataColumnContentType.Decimal, 591, 83),
				new FileColumnDefinition(FieldNames.AttorneyFees7Number3, "attorney-fees-7-number-3", 7, DataColumnContentType.Decimal, 598, 84),
				new FileColumnDefinition(FieldNames.AttorneyFees8Number3, "attorney-fees-8-number-3", 7, DataColumnContentType.Decimal, 605, 85),
				new FileColumnDefinition(FieldNames.AttorneyFees9Number3, "attorney-fees-9-number-3", 7, DataColumnContentType.Decimal, 612, 86),
				new FileColumnDefinition(FieldNames.AttorneyFees10Number3, "attorney-fees-10-number-3", 7, DataColumnContentType.Decimal, 619, 87),
				new FileColumnDefinition(FieldNames.TotalNumber3, "total-number-3", 9, DataColumnContentType.Decimal, 626, 88),
				new FileColumnDefinition(FieldNames.Penalty1Number4, "penalty-1-number-4", 7, DataColumnContentType.Decimal, 635, 89),
				new FileColumnDefinition(FieldNames.Penalty2Number4, "penalty-2-number-4", 7, DataColumnContentType.Decimal, 642, 90),
				new FileColumnDefinition(FieldNames.Penalty3Number4, "penalty-3-number-4", 7, DataColumnContentType.Decimal, 649, 91),
				new FileColumnDefinition(FieldNames.Penalty4Number4, "penalty-4-number-4", 7, DataColumnContentType.Decimal, 656, 92),
				new FileColumnDefinition(FieldNames.Penalty5Number4, "penalty-5-number-4", 7, DataColumnContentType.Decimal, 663, 93),
				new FileColumnDefinition(FieldNames.Penalty6Number4, "penalty-6-number-4", 7, DataColumnContentType.Decimal, 670, 94),
				new FileColumnDefinition(FieldNames.Penalty7Number4, "penalty-7-number-4", 7, DataColumnContentType.Decimal, 677, 95),
				new FileColumnDefinition(FieldNames.Penalty8Number4, "penalty-8-number-4", 7, DataColumnContentType.Decimal, 684, 96),
				new FileColumnDefinition(FieldNames.Penalty9Number4, "penalty-9-number-4", 7, DataColumnContentType.Decimal, 691, 97),
				new FileColumnDefinition(FieldNames.Penalty10Number4, "penalty-10-number-4", 7, DataColumnContentType.Decimal, 698, 98),
				new FileColumnDefinition(FieldNames.AttorneyFees1Number4, "attorney-fees-1-number-4", 7, DataColumnContentType.Decimal, 705, 99),
				new FileColumnDefinition(FieldNames.AttorneyFees2Number4, "attorney-fees-2-number-4", 7, DataColumnContentType.Decimal, 712, 100),
				new FileColumnDefinition(FieldNames.AttorneyFees3Number4, "attorney-fees-3-number-4", 7, DataColumnContentType.Decimal, 719, 101),
				new FileColumnDefinition(FieldNames.AttorneyFees4Number4, "attorney-fees-4-number-4", 7, DataColumnContentType.Decimal, 726, 102),
				new FileColumnDefinition(FieldNames.AttorneyFees5Number4, "attorney-fees-5-number-4", 7, DataColumnContentType.Decimal, 733, 103),
				new FileColumnDefinition(FieldNames.AttorneyFees6Number4, "attorney-fees-6-number-4", 7, DataColumnContentType.Decimal, 740, 104),
				new FileColumnDefinition(FieldNames.AttorneyFees7Number4, "attorney-fees-7-number-4", 7, DataColumnContentType.Decimal, 747, 105),
				new FileColumnDefinition(FieldNames.AttorneyFees8Number4, "attorney-fees-8-number-4", 7, DataColumnContentType.Decimal, 754, 106),
				new FileColumnDefinition(FieldNames.AttorneyFees9Number4, "attorney-fees-9-number-4", 7, DataColumnContentType.Decimal, 761, 107),
				new FileColumnDefinition(FieldNames.AttorneyFees10Number4, "attorney-fees-10-number-4", 7, DataColumnContentType.Decimal, 768, 108),
				new FileColumnDefinition(FieldNames.TotalNumber4, "total-number-4", 9, DataColumnContentType.Decimal, 775, 109),
				new FileColumnDefinition(FieldNames.AgRollbackDate, "ag-rollback-date", 8, DataColumnContentType.Date_YYYYMMDD_OrZeroes, 784, 110),
				new FileColumnDefinition(FieldNames.DueDateYear, "due-date-year", 4, DataColumnContentType.Year, 792, 111),
				new FileColumnDefinition(FieldNames.DueDateMonth, "due-date-month", 2, DataColumnContentType.Int, 796, 112),
				new FileColumnDefinition(FieldNames.StatementNumber, "statement-number", 6, DataColumnContentType.Int, 798, 113),
				new FileColumnDefinition(FieldNames.Filler1, "filler1", 2, DataColumnContentType.String, 804, 114),
				new FileColumnDefinition(FieldNames.RenditionPenaltyDue1, "rendition-penalty-due-1", 9, DataColumnContentType.Decimal, 806, 115),
				new FileColumnDefinition(FieldNames.RenditionPenaltyDue2, "rendition-penalty-due-2", 9, DataColumnContentType.Decimal, 815, 116),
				new FileColumnDefinition(FieldNames.RenditionPenaltyDue3, "rendition-penalty-due-3", 9, DataColumnContentType.Decimal, 824, 117),
				new FileColumnDefinition(FieldNames.RenditionPenaltyDue4, "rendition-penalty-due-4", 9, DataColumnContentType.Decimal, 833, 118),
				new FileColumnDefinition(FieldNames.RenditionPenaltyDue5, "rendition-penalty-due-5", 9, DataColumnContentType.Decimal, 842, 119),
				new FileColumnDefinition(FieldNames.RenditionPenaltyDue6, "rendition-penalty-due-6", 9, DataColumnContentType.Decimal, 851, 120),
				new FileColumnDefinition(FieldNames.RenditionPenaltyDue7, "rendition-penalty-due-7", 9, DataColumnContentType.Decimal, 860, 121),
				new FileColumnDefinition(FieldNames.RenditionPenaltyDue8, "rendition-penalty-due-8", 9, DataColumnContentType.Decimal, 869, 122),
				new FileColumnDefinition(FieldNames.RenditionPenaltyDue9, "rendition-penalty-due-9", 9, DataColumnContentType.Decimal, 878, 123),
				new FileColumnDefinition(FieldNames.RenditionPenaltyDue10, "rendition-penalty-due-10", 9, DataColumnContentType.Decimal, 887, 124),
				new FileColumnDefinition(FieldNames.AttorneyFeesYearMonth1, "attorney-fees-year-month-1", 6, DataColumnContentType.String, 896, 125),
				new FileColumnDefinition(FieldNames.AttorneyFeesYearMonth2, "attorney-fees-year-month-2", 6, DataColumnContentType.String, 902, 126),
				new FileColumnDefinition(FieldNames.AttorneyFeesYearMonth3, "attorney-fees-year-month-3", 6, DataColumnContentType.String, 908, 127),
				new FileColumnDefinition(FieldNames.AttorneyFeesYearMonth4, "attorney-fees-year-month-4", 6, DataColumnContentType.String, 914, 128),
				new FileColumnDefinition(FieldNames.AttorneyFeesYearMonth5, "attorney-fees-year-month-5", 6, DataColumnContentType.String, 920, 129),
				new FileColumnDefinition(FieldNames.AttorneyFeesYearMonth6, "attorney-fees-year-month-6", 6, DataColumnContentType.String, 926, 130),
				new FileColumnDefinition(FieldNames.AttorneyFeesYearMonth7, "attorney-fees-year-month-7", 6, DataColumnContentType.String, 932, 131),
				new FileColumnDefinition(FieldNames.AttorneyFeesYearMonth8, "attorney-fees-year-month-8", 6, DataColumnContentType.String, 938, 132),
				new FileColumnDefinition(FieldNames.AttorneyFeesYearMonth9, "attorney-fees-year-month-9", 6, DataColumnContentType.String, 944, 133),
				new FileColumnDefinition(FieldNames.AttorneyFeesYearMonth10, "attorney-fees-year-month-10", 6, DataColumnContentType.String, 950, 134),
				new FileColumnDefinition(FieldNames.YearInactiveSw, "year-inactive-sw", 1, DataColumnContentType.String, 956, 135),
				new FileColumnDefinition(FieldNames.DatePaidYear, "date-paid-year", 4, DataColumnContentType.YearOrZeroes, 957, 136),
				new FileColumnDefinition(FieldNames.DatePaidMonth, "date-paid-mm", 2, DataColumnContentType.Int, 961, 137),
				new FileColumnDefinition(FieldNames.DatePaidDay, "date-paid-dd", 2, DataColumnContentType.Int, 963, 138),
			};
			return columnDefinitions;
		}

		private static readonly Dictionary<SubType, Dictionary<string, FileColumnDefinition>> _fields;

		public static bool IsEndOfLineIndex(int index)
		{
			return index == GetField(SubType.Before_20200801, FieldNames.EndOfLine).ZeroBasedStartingColumn || 
			       index == GetField(SubType.Current,FieldNames.EndOfLine).ZeroBasedStartingColumn;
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
			Before_20200801 = 10,
			Current = 20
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