using System.Collections.Generic;
using System.Linq;

using MvbaCore;

namespace SuitSystem.Core.Common.Dataload
{
	public static class PAndATaxFileDataColumn
	{

		public static class FieldNames
		{
			public static readonly string Id = "Id";
			public static readonly string TaxYearPrefix = "TaxYearPrefix";
			public static readonly string TaxYear = "TaxYear";
			public static readonly string ParcelId = "ParcelId";
			public static readonly string OwnershipSequence = "OwnershipSequence";
			public static readonly string JurName = "JurName";
			public static readonly string Jurisdiction = "Jurisdiction";
			public static readonly string TaxValue = "TaxValue";
			public static readonly string TaxAmount = "TaxAmount";
			public static readonly string TaxDue = "TaxDue";
			public static readonly string StatementNumber = "StatementNumber";
			public static readonly string SupplementNumber = "SupplementNumber";
			public static readonly string AssessedOwner = "AssessedOwner";
			public static readonly string AssessedOwnerId = "AssessedOwnerId";
			public static readonly string PropertyType = "PropertyType";
			public static readonly string MarketValue = "MarketValue";
			public static readonly string ScheduledPayment = "ScheduledPayment";
			public static readonly string ScheduledPaymentDate = "ScheduledPaymentDate";
			public static readonly string PIFlag = "PIFlag";
			public static readonly string HasEscrow = "HasEscrow";
			public static readonly string FirstStatementDate = "FirstStatementDate";
			public static readonly string DelinquentStartDate = "DelinquentStartDate";
			public static readonly string DelinquentWorkMonthAdj = "DelinquentWorkMonthAdj";
			public static readonly string DelinquentWorkYearAdj = "DelinquentWorkYearAdj";
			public static readonly string ScheduledPaymentID = "ScheduledPaymentID";
			public static readonly string ScheduledPaymentDueDate = "ScheduledPaymentDueDate";
			public static readonly string ScheduledPaymentDueDateDPI = "ScheduledPaymentDueDateDPI";
			public static readonly string ScheduledPaymentPI = "ScheduledPaymentPI";
			public static readonly string ScheduledPaymentPIDue = "ScheduledPaymentPIDue";
			public static readonly string ScheduledPaymentAdditionalPI = "ScheduledPaymentAdditionalPI";
			public static readonly string ScheduledPaymentAdditionalPIDue = "ScheduledPaymentAdditionalPIDue";
			public static readonly string IsScheduledPaymentHomestead = "IsScheduledPaymentHomestead";
			public static readonly string IsTaxDeferred = "IsTaxDeferred";
			public static readonly string TaxDeferralBeginningDate = "TaxDeferralBeginningDate";
			public static readonly string TaxDeferralEndingDate = "TaxDeferralEndingDate";
			public static readonly string DelinquentStartDateAdditional = "DelinquentStartDateAdditional";
			public static readonly string DelinquentStatementSentDate = "DelinquentStatementSentDate";
			public static readonly string EndOfLine = GdsDataColumn.FieldNames.EndOfLine;
		}

		static PAndATaxFileDataColumn()
		{
			_fields = new Dictionary<SubType, Dictionary<string, FileColumnDefinition>>
			{
				{ SubType.Default, GetDefaultSubTypeFields() },
				{ SubType.AddTaxDeferralDates, GetAddTaxDeferralDatesSubTypeFields() },
				{ SubType.AddDelinquentStatementSentDate, GetAddDelinquentStatementSentDateSubTypeFields() }
			};
		}

		private static Dictionary<string,FileColumnDefinition> GetDefaultSubTypeFields()
		{
			var columnDefinitions = DefaultSubTypeFields;
			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		private static FileColumnDefinition[] DefaultSubTypeFields
		{
			get
			{
				var columnDefinitions = new[]
				{
					new FileColumnDefinition(FieldNames.Id, "id", 19, DataColumnContentType.Int, 1, 0),
					new FileColumnDefinition(FieldNames.TaxYearPrefix, "tax_year_prefix", 7, DataColumnContentType.Int, 20, 1),
					new FileColumnDefinition(FieldNames.TaxYear, "tax_year", 4, DataColumnContentType.Year, 27, 2),
					new FileColumnDefinition(FieldNames.ParcelId, "parcel_id", 19, DataColumnContentType.String, 31, 3),
					new FileColumnDefinition(FieldNames.OwnershipSequence, "ownership_sequence", 11, DataColumnContentType.Int, 50, 4),
					new FileColumnDefinition(FieldNames.JurName, "jur_name", 50, DataColumnContentType.String, 61, 5),
					new FileColumnDefinition(FieldNames.Jurisdiction, "jurisdiction", 5, DataColumnContentType.String, 111, 6),
					new FileColumnDefinition(FieldNames.TaxValue, "tax_value", 11, DataColumnContentType.Decimal, 116, 7),
					new FileColumnDefinition(FieldNames.TaxAmount, "tax_amount", 18, DataColumnContentType.Decimal, 127, 8),
					new FileColumnDefinition(FieldNames.TaxDue, "tax_due", 18, DataColumnContentType.Decimal, 145, 9),
					new FileColumnDefinition(FieldNames.StatementNumber, "statement_number", 11, DataColumnContentType.String, 163, 10),
					new FileColumnDefinition(FieldNames.SupplementNumber, "supplement_number", 100, DataColumnContentType.String, 174, 11),
					new FileColumnDefinition(FieldNames.AssessedOwner, "assessed_owner", 50, DataColumnContentType.String, 274, 12),
					new FileColumnDefinition(FieldNames.AssessedOwnerId, "assessed_owner_id", 25, DataColumnContentType.String, 324, 13),
					new FileColumnDefinition(FieldNames.PropertyType, "property_type", 1, DataColumnContentType.String, 349, 14),
					new FileColumnDefinition(FieldNames.MarketValue, "market_value", 19, DataColumnContentType.Decimal, 350, 15),
					new FileColumnDefinition(FieldNames.ScheduledPayment, "scheduled_payment", 10, DataColumnContentType.String, 369, 16),
					new FileColumnDefinition(FieldNames.ScheduledPaymentDate, "scheduled_payment_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 379, 17),
					new FileColumnDefinition(FieldNames.PIFlag, "pi_flag", 1, DataColumnContentType.String, 389, 18),
					new FileColumnDefinition(FieldNames.HasEscrow, "has_escrow", 1, DataColumnContentType.YN, 390, 19),
					new FileColumnDefinition(FieldNames.FirstStatementDate, "first_statement_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 391, 20),
					new FileColumnDefinition(FieldNames.DelinquentStartDate, "delinquent_start_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 401, 21),
					new FileColumnDefinition(FieldNames.DelinquentWorkMonthAdj, "delinquent_work_month_adj", 11, DataColumnContentType.Int, 411, 22),
					new FileColumnDefinition(FieldNames.DelinquentWorkYearAdj, "delinquent_work_year_adj", 11, DataColumnContentType.Int, 422, 23),
					new FileColumnDefinition(FieldNames.ScheduledPaymentID, "scheduled_payment_id", 11, DataColumnContentType.Int, 433, 24),
					new FileColumnDefinition(FieldNames.ScheduledPaymentDueDate, "scheduled_payment_due_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 444, 25),
					new FileColumnDefinition(FieldNames.ScheduledPaymentDueDateDPI, "scheduled_payment_due_date_dpi", 6, DataColumnContentType.OptionalYearMonthOrZero, 454, 26),
					new FileColumnDefinition(FieldNames.ScheduledPaymentPI, "scheduled_payment_pi", 18, DataColumnContentType.Decimal, 460, 27),
					new FileColumnDefinition(FieldNames.ScheduledPaymentPIDue, "scheduled_payment_pi_due", 18, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 478, 28),
					new FileColumnDefinition(FieldNames.ScheduledPaymentAdditionalPI, "scheduled_payment_additional_pi", 18, DataColumnContentType.Decimal, 496, 29),
					new FileColumnDefinition(FieldNames.ScheduledPaymentAdditionalPIDue, "scheduled_payment_additional_pi_due", 18, DataColumnContentType.OptionallyNegativeDecimalWithoutDot, 514, 30),
					new FileColumnDefinition(FieldNames.IsScheduledPaymentHomestead, "is_scheduled_payment_homestead", 1, DataColumnContentType.YN, 532, 31),
				};
				return columnDefinitions;
			}
		}

		private static Dictionary<string,FileColumnDefinition> GetAddTaxDeferralDatesSubTypeFields()
		{
			var columnDefinitions = DefaultSubTypeFields
				.Concat(AddTaxDeferralDatesSubTypeFields)
				.ToArray();

			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		private static IEnumerable<FileColumnDefinition> AddTaxDeferralDatesSubTypeFields
		{
			get
			{
				return new[]
				{
					new FileColumnDefinition(FieldNames.IsTaxDeferred, "is_tax_deferred", 1, DataColumnContentType.YN, 533, 32),
					new FileColumnDefinition(FieldNames.TaxDeferralBeginningDate, "tax_deferral_beginning_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 534, 33),
					new FileColumnDefinition(FieldNames.TaxDeferralEndingDate, "tax_deferral_ending_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 544, 34),
					new FileColumnDefinition(FieldNames.DelinquentStartDateAdditional, "delinquent_start_date_additional", 10, DataColumnContentType.OptionalSlashDelimitedDate, 554, 35),
				};
			}
		}

		private static Dictionary<string,FileColumnDefinition> GetAddDelinquentStatementSentDateSubTypeFields()
		{
			var columnDefinitions = DefaultSubTypeFields
				.Concat(AddTaxDeferralDatesSubTypeFields)
				.Concat(DelinquentStatementSentDateSubTypeFields)
				.ToArray();

			var dict = columnDefinitions.ToDictionary(x => x.Key);
			DataColumnTools.CheckForDuplicateKeys(columnDefinitions);
			DataColumnTools.AddEndOfLine(columnDefinitions, dict);
			return dict;
		}

		private static IEnumerable<FileColumnDefinition> DelinquentStatementSentDateSubTypeFields
		{
			get
			{
				return new[]
				{
					new FileColumnDefinition(FieldNames.DelinquentStatementSentDate, "delinquent_statement_sent_date", 10, DataColumnContentType.OptionalSlashDelimitedDate, 564, 36)
				};
			}
		}

		private static readonly Dictionary<SubType, Dictionary<string, FileColumnDefinition>> _fields;

		public static bool IsEndOfLineIndex(int index)
		{
			return index == GetField(SubType.Default, FieldNames.EndOfLine).ZeroBasedStartingColumn || 
			       index == GetField(SubType.AddTaxDeferralDates,FieldNames.EndOfLine).ZeroBasedStartingColumn ||
			       index == GetField(SubType.AddDelinquentStatementSentDate, FieldNames.EndOfLine).ZeroBasedStartingColumn;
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
			AddDelinquentStatementSentDate = 30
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