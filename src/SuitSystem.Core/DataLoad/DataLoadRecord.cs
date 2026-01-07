using System;
using System.Collections.Generic;

using EtlGate;

using JetBrains.Annotations;

using MvbaCore;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.DataLoad
{
	public class DataLoadRecord
	{
		public enum FieldNumber
		{
			DataLoadEventID = 0,
			ID,
			TaxRollKey,
			JurisdictionCode,
			SubjurisdictionCode,
			Name1,
			Name2,
			MailingStreet,
			MailingCity,
			MailingState,
			MailingZipcode,
			MailingZipplus,
			ReturnIndicator,
			PropertyType,
			AccountNumber,
			GeoNumber,
			TaxRollLegalDescription,
			SelectFlag,
			CauseNumber,
			Bankruptcy,
			JurisCause,
			JudgmentDate,
			SitusStreet,
			SitusCity,
			SitusState,
			SitusZipcode,
			SitusZipplus,
			Acres,
			Tract,
			Block,
			Lot,
			Addition,
			MineralInterest,
			TypeInterest,
			DecimalInterest,
			LeaseType,
			MineralLeaseNumber,
			Receipt,
			PropertyLoadComment,
			HoldIndicator,
			TaxYear,
			DelinquencyDate,
			OriginalTax,
			BaseTax,
			MaintenanceOperationsTax,
			InterestSinkingTax,
			CancelIndicator,
			PaidIndicator,
			RollbackIndicator,
			DataLoadPipID,
			JudgmentFromDate,
			JudgmentToDate,
			PayoutDate,
			MvbaAccountNumber,
			Law3311Flag
		}

		private readonly Record _row;

		public DataLoadRecord(Record row)
		{
			_row = row;
		}

		public IEnumerable<string> GetErrors(ValidationLookups lookups)
		{
			var errors = new List<string>();
			foreach (var field in Field.GetAll())
			{
				var fieldErrors = field.GetErrors(this, lookups);
				errors.AddRange(fieldErrors);
			}
			return errors;
		}

		[NotNull]
		public string TryGetValue([NotNull] string name)
		{
			return _row.GetField(name) ?? "";
		}

		[NotNull]
		public string TryGetValue(FieldNumber fieldNumber)
		{
			return _row.GetField((int)fieldNumber) ?? "";
		}

		public class Field : NamedConstant<Field>
		{
			public static readonly Field AccountNumber = new Field("ACCOUNT_NUMBER", FieldNumber.AccountNumber, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field Acres = new Field("ACRES", FieldNumber.Acres, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field Addition = new Field("ADDITION", FieldNumber.Addition, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field Bankruptcy = new Field("BANKRUPTCY", FieldNumber.Bankruptcy, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field BaseTax = new Field("BASE_TAX", FieldNumber.BaseTax, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field Block = new Field("BLOCK", FieldNumber.Block, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field CancelIndicator = new Field("CANCEL_INDICATOR", FieldNumber.CancelIndicator, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field CauseNumber = new Field("CAUSE_NUMBER", FieldNumber.CauseNumber, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field DataLoadEventId = new Field("DATA_LOAD_EVENT_ID", FieldNumber.DataLoadEventID, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field DataLoadPipId = new Field("DATA_LOAD_PIP_ID", FieldNumber.DataLoadPipID, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field DecimalInterest = new Field("DECIMAL_INTEREST", FieldNumber.DecimalInterest, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field DelinquencyDate = new Field("DELINQUENCY_DATE", FieldNumber.DelinquencyDate, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field GeoNumber = new Field("GEO_NUMBER", FieldNumber.GeoNumber, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field HoldIndicator = new Field("HOLD_INDICATOR", FieldNumber.HoldIndicator, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field Id = new Field("ID", FieldNumber.ID, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field InterestSinkingTax = new Field("INTEREST_SINKING_TAX", FieldNumber.InterestSinkingTax, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field JudgmentDate = new Field("JUDGMENT_DATE", FieldNumber.JudgmentDate, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field JudgmentFromDate = new Field("JUDGMENT_FROM_DATE", FieldNumber.JudgmentFromDate, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field JudgmentToDate = new Field("JUDGMENT_TO_DATE", FieldNumber.JudgmentToDate, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field JurisCause = new Field("JURIS_CAUSE", FieldNumber.JurisCause, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field JurisdictionCode = new Field("JURISDICTION_CODE", FieldNumber.JurisdictionCode, GetJurisdictionCodeErrors);
			public static readonly Field Law3311Flag = new Field("LAW_3311_FLAG", FieldNumber.Law3311Flag, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field LeaseType = new Field("LEASE_TYPE", FieldNumber.LeaseType, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field Lot = new Field("LOT", FieldNumber.Lot, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field MailingCity = new Field("MAILING_CITY", FieldNumber.MailingCity, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field MailingState = new Field("MAILING_STATE", FieldNumber.MailingState, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field MailingStreet = new Field("MAILING_STREET", FieldNumber.MailingStreet, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field MailingZipcode = new Field("MAILING_ZIPCODE", FieldNumber.MailingZipcode, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field MailingZipplus = new Field("MAILING_ZIPPLUS", FieldNumber.MailingZipplus, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field MaintenanceOperationsTax = new Field("MAINTENANCE_OPERATIONS_TAX", FieldNumber.MaintenanceOperationsTax, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field MineralInterest = new Field("MINERAL_INTEREST", FieldNumber.MineralInterest, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field MineralLeaseNumber = new Field("MINERAL_LEASE_NUMBER", FieldNumber.MineralLeaseNumber, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field MvbaAccountNumber = new Field("MVBA_ACCOUNT_NUMBER", FieldNumber.MvbaAccountNumber, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field Name1 = new Field("NAME_1", FieldNumber.Name1, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field Name2 = new Field("NAME_2", FieldNumber.Name2, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field OriginalTax = new Field("ORIGINAL_TAX", FieldNumber.OriginalTax, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field PaidIndicator = new Field("PAID_INDICATOR", FieldNumber.PaidIndicator, GetPaidIndicatorErrors);
			public static readonly Field PayoutDate = new Field("PAYOUT_DATE", FieldNumber.PayoutDate, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field PropertyLoadComment = new Field("PROPERTY_LOAD_COMMENT", FieldNumber.PropertyLoadComment, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field PropertyType = new Field("PROPERTY_TYPE", FieldNumber.PropertyType, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field Receipt = new Field("RECEIPT", FieldNumber.Receipt, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field ReturnIndicator = new Field("RETURN_INDICATOR", FieldNumber.ReturnIndicator, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field RollbackIndicator = new Field("ROLLBACK_INDICATOR", FieldNumber.RollbackIndicator, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field SelectFlag = new Field("SELECT_FLAG", FieldNumber.SelectFlag, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field SitusCity = new Field("SITUS_CITY", FieldNumber.SitusCity, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field SitusState = new Field("SITUS_STATE", FieldNumber.SitusState, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field SitusStreet = new Field("SITUS_STREET", FieldNumber.SitusStreet, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field SitusZipcode = new Field("SITUS_ZIPCODE", FieldNumber.SitusZipcode, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field SitusZipplus = new Field("SITUS_ZIPPLUS", FieldNumber.SitusZipplus, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field SubjurisdictionCode = new Field("SUBJURISDICTION_CODE", FieldNumber.SubjurisdictionCode, GetSubjurisdictionCodeErrors);
			public static readonly Field TaxRollKey = new Field("TAX_ROLL_KEY", FieldNumber.TaxRollKey, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field TaxRollLegalDescription = new Field("TAX_ROLL_LEGAL_DESCRIPTION", FieldNumber.TaxRollLegalDescription, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field TaxYear = new Field("TAX_YEAR", FieldNumber.TaxYear, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field Tract = new Field("TRACT", FieldNumber.Tract, (dlr, lookups) => Array.Empty<string>());
			public static readonly Field TypeInterest = new Field("TYPE_INTEREST", FieldNumber.TypeInterest, (dlr, lookups) => Array.Empty<string>());

			private Field(string key, FieldNumber index, Func<DataLoadRecord, ValidationLookups, IEnumerable<string>> getErrors)
			{
				GetErrors = getErrors;
				Index = index;
				Add(key, this);
			}

			public Func<DataLoadRecord, ValidationLookups, IEnumerable<string>> GetErrors { get; }

			// ReSharper disable once UnusedAutoPropertyAccessor.Global
			// ReSharper disable once MemberCanBePrivate.Global
			public FieldNumber Index { get; }

			private static IEnumerable<string> GetJurisdictionCodeErrors(DataLoadRecord dataLoadRecord, ValidationLookups validationLookups)
			{
				var code = dataLoadRecord.TryGetValue(FieldNumber.JurisdictionCode);
				if (code.Length == 0)
				{
					yield return "Jurisdiction Code cannot be blank.";
				}
			}

			private static IEnumerable<string> GetPaidIndicatorErrors(DataLoadRecord dataLoadRecord, ValidationLookups validationLookups)
			{
				var code = dataLoadRecord.TryGetValue(FieldNumber.PaidIndicator);
				if (code.Length == 0)
				{
					yield break;
				}

				var paidIndicatorType = PaidIndicatorType.GetFor(code);
				if (paidIndicatorType is null)
				{
					yield return $"'{code}' is not a valid Paid Indicator.";
				}
			}

			private static IEnumerable<string> GetSubjurisdictionCodeErrors(DataLoadRecord dataLoadRecord, ValidationLookups validationLookups)
			{
				var code = dataLoadRecord.TryGetValue(FieldNumber.SubjurisdictionCode);
				if (code.Length == 0)
				{
					yield return "Subjurisdiction Code cannot be blank.";
				}
				else if (!validationLookups.SubjurisdictionCodes.Contains(code))
				{
					yield return $"'{code}' is not a valid Subjurisdiction Code.";
				}
			}
		}
	}
}