using System;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.TaxCalculation
{
	[UsedImplicitly]
	public sealed class ConvertToTaxRecordDto : RequestHandler<ConvertToTaxRecordDto.Request, TaxRecordDto>
	{
		[DebuggerStepThrough]
		public sealed class Request : IRequest<TaxRecordDto>
		{
			public RavenBankruptcyTaxRecord RavenBankruptcyTaxRecord { get; }
			public TaxRecord TaxRecord { get; }
			public RavenSuitTractTaxRecord RavenSuitTaxRecord { get; }
			public Jurisdiction Jurisdiction { get; }
			public Subjurisdiction Subjurisdiction { get; }
			public DateTime? BankruptcyFileDate { get; }
			public BankruptcyTaxRecord BankruptcyTaxRecord { get; }
			public IConvertibleToTaxRecordDto ConvertibleToTaxRecord { get; }
			public bool IncludeSuitFees { get; }
			public CalculationDate CalculationDate { get; }
			public PropertyAccountType PropertyType { get; }
			public DateTime? JudgmentDate { get; }

			public Request(IConvertibleToTaxRecordDto convertibleToTaxRecord, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate)
			{
				ConvertibleToTaxRecord = convertibleToTaxRecord;
				IncludeSuitFees = includeSuitFees;
				CalculationDate = calculationDate;
				JudgmentDate = judgmentDate;
			}

			public Request(BankruptcyTaxRecord bankruptcyTaxRecord, CalculationDate calculationDate)
			{
				BankruptcyTaxRecord = bankruptcyTaxRecord;
				CalculationDate = calculationDate;
			}

			public Request(RavenSuitTractTaxRecord ravenSuitTaxRecord, Jurisdiction jurisdiction, Subjurisdiction subjurisdiction, bool includeSuitFees, CalculationDate calculationDate, PropertyAccountType propertyType)
			{
				RavenSuitTaxRecord = ravenSuitTaxRecord;
				Jurisdiction = jurisdiction;
				Subjurisdiction = subjurisdiction;
				IncludeSuitFees = includeSuitFees;
				CalculationDate = calculationDate;
				PropertyType = propertyType;
			}

			public Request(TaxRecord taxRecord, Subjurisdiction subjurisdiction, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate, PropertyAccountType propertyType)
			{
				TaxRecord = taxRecord;
				Subjurisdiction = subjurisdiction;
				IncludeSuitFees = includeSuitFees;
				CalculationDate = calculationDate;
				JudgmentDate = judgmentDate;
				PropertyType = propertyType;
			}

			public Request(RavenBankruptcyTaxRecord ravenBankruptcyTaxRecord, Subjurisdiction subjurisdiction, DateTime? bankruptcyFileDate, CalculationDate calculationDate, PropertyAccountType propertyType)
			{
				RavenBankruptcyTaxRecord = ravenBankruptcyTaxRecord;
				Subjurisdiction = subjurisdiction;
				BankruptcyFileDate = bankruptcyFileDate;
				CalculationDate = calculationDate;
				PropertyType = propertyType;
			}
		}

		public static TaxRecordDto Convert(IConvertibleToTaxRecordDto taxRecord, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate)
		{
			var jurisdiction = taxRecord.Subjurisdiction.Jurisdiction;
			var taxRecordDto = new TaxRecordDto
			{
				BaseTax = taxRecord.BaseTax,
				BaseTaxType = taxRecord.BaseTaxType,
				CancelIndicator = taxRecord.CancelIndicator,
				CurrentDueDate = calculationDate.Date,
				// ReSharper disable once PossibleInvalidOperationException
				DelinquencyDate = GetDelinquencyDateInLocalTimeZone(taxRecord.DelinquencyDate.Value),
				DisplayDelinquencyDate = GetDisplayDelinquencyDateInLocalTimeZone(taxRecord.DelinquencyDate.Value),
				InterestSinkingTax = taxRecord.InterestSinkingTax,
				JurisdictionCode = taxRecord.JurisdictionCode,
				MaintenanceOperationsTax = taxRecord.MaintenanceOperationsTax,
				PaidIndicator = taxRecord.PaidIndicator,
				SubjurisdictionCode = taxRecord.SubjurisdictionCode,
				TaxYear = taxRecord.TaxYear,
				UnderSuit = includeSuitFees,
				RollbackIndicator = taxRecord.RollbackIndicatorType,
				TaxCalcRoundingType = jurisdiction.TaxCalcRoundingType,
				TaxCalcCombinePenaltyAndInterest = jurisdiction.TaxCalcCombinePenaltyAndInterest,
				TaxCalcRoundMoisFeesSeparately = jurisdiction.TaxCalcRoundMoisFeesSeparately,
				JudgmentDate = judgmentDate,
				PropertyType = taxRecord.TractPropertyAccount.AccountType
			};

			return taxRecordDto;
		}

		private static DateTime GetDelinquencyDateInLocalTimeZone(DateTime rawDelinquencyDate)
		{
			var delinquencyDate = rawDelinquencyDate.ConvertToLocalDateTimeIfTimeZoneIsUTC();
			return new DateTime(delinquencyDate.Year, delinquencyDate.Month, 1); // bugz 48369
		}

		private static DateTime GetDisplayDelinquencyDateInLocalTimeZone(DateTime rawDelinquencyDate)
		{
			var delinquencyDate = rawDelinquencyDate.ConvertToLocalDateTimeIfTimeZoneIsUTC();
			return new DateTime(delinquencyDate.Year, delinquencyDate.Month, delinquencyDate.Day);
		}

		public static TaxRecordDto Convert(BankruptcyTaxRecord taxRecord, CalculationDate calculationDate)
		{
			var taxRecordDto = new TaxRecordDto();
            taxRecordDto.BankruptcyFileDate = taxRecord.BankruptcyPropertyAccount.BankruptcyTract.BankruptcyCase.DateFiled;
            taxRecordDto.BaseTax = taxRecord.BaseTax;
            taxRecordDto.BaseTaxType = taxRecord.Subjurisdiction.Jurisdiction.BaseTaxType;
            taxRecordDto.CancelIndicator = taxRecord.CancelIndicator;
            taxRecordDto.CurrentDueDate = calculationDate.Date;
            taxRecordDto.DelinquencyDate = GetDelinquencyDateInLocalTimeZone(taxRecord.DelinquencyDate);
            taxRecordDto.InterestSinkingTax = taxRecord.InterestSinkingTax;
            taxRecordDto.JurisdictionCode = taxRecord.Subjurisdiction.Jurisdiction.JurisdictionCode;
            taxRecordDto.MaintenanceOperationsTax = taxRecord.MaintenanceOperationsTax;
            taxRecordDto.PaidIndicator = taxRecord.PaidIndicator;
            taxRecordDto.PropertyType = taxRecord.BankruptcyPropertyAccount.AccountType;
            taxRecordDto.SubjurisdictionCode = taxRecord.Subjurisdiction.SubjurisdictionCode;
            taxRecordDto.TaxYear = taxRecord.TaxYear;
            taxRecordDto.TaxCalcRoundingType = taxRecord.Subjurisdiction.Jurisdiction.TaxCalcRoundingType;
            taxRecordDto.TaxCalcCombinePenaltyAndInterest = taxRecord.Subjurisdiction.Jurisdiction.TaxCalcCombinePenaltyAndInterest;
            taxRecordDto.TaxCalcRoundMoisFeesSeparately = taxRecord.Subjurisdiction.Jurisdiction.TaxCalcRoundMoisFeesSeparately;
            taxRecordDto.UnderSuit = false;
            taxRecordDto.UnderBankruptcy = true;
            return taxRecordDto;
		}

		private static TaxRecordDto Convert(RavenSuitTractTaxRecord taxRecord, Jurisdiction jurisdiction, Subjurisdiction subjurisdiction, bool includeSuitFees, CalculationDate calculationDate, PropertyAccountType propertyType)
		{
			var taxRecordDto = new TaxRecordDto
			{
				BaseTax = taxRecord.BaseTax,
				BaseTaxType = jurisdiction.BaseTaxType,
				CancelIndicator = taxRecord.CancelIndicator,
				CurrentDueDate = calculationDate.Date,
				// ReSharper disable once PossibleInvalidOperationException
				DelinquencyDate = GetDelinquencyDateInLocalTimeZone(taxRecord.DelinquencyDate.Value),
				InterestSinkingTax = taxRecord.InterestSinkingTax,
				JurisdictionCode = jurisdiction.JurisdictionCode,
				MaintenanceOperationsTax = taxRecord.MaintenanceOperationsTax,
				PaidIndicator = taxRecord.PaidIndicator,
				SubjurisdictionCode = subjurisdiction.SubjurisdictionCode,
				TaxYear = taxRecord.TaxYear,
				UnderSuit = includeSuitFees,
				RollbackIndicator = taxRecord.RollbackIndicatorType,
				TaxCalcRoundingType = jurisdiction.TaxCalcRoundingType,
				TaxCalcCombinePenaltyAndInterest = jurisdiction.TaxCalcCombinePenaltyAndInterest,
				TaxCalcRoundMoisFeesSeparately = jurisdiction.TaxCalcRoundMoisFeesSeparately,
				PropertyType = propertyType
			};
			return taxRecordDto;
		}

		private static TaxRecordDto Convert(RavenBankruptcyTaxRecord taxRecord, Subjurisdiction subjurisdiction, DateTime? bankruptcyFileDate, CalculationDate calculationDate, PropertyAccountType propertyType)
		{
			var taxRecordDto = new TaxRecordDto
			{
				BaseTax = taxRecord.BaseTax,
				BaseTaxType = subjurisdiction.Jurisdiction.BaseTaxType,
				CancelIndicator = taxRecord.CancelIndicator,
				CurrentDueDate = calculationDate.Date,
				DelinquencyDate = GetDelinquencyDateInLocalTimeZone(taxRecord.DelinquencyDate.TryConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().GetValueOrDefault()),
				InterestSinkingTax = taxRecord.InterestSinkingTax,
				JurisdictionCode = subjurisdiction.Jurisdiction.JurisdictionCode,
				MaintenanceOperationsTax = taxRecord.MaintenanceOperationsTax,
				PaidIndicator = taxRecord.PaidIndicator,
				SubjurisdictionCode = subjurisdiction.SubjurisdictionCode,
				TaxYear = taxRecord.TaxYear,
				UnderSuit = false,
				UnderBankruptcy = true,
				BankruptcyFileDate = bankruptcyFileDate,
				TaxCalcRoundingType = subjurisdiction.Jurisdiction.TaxCalcRoundingType,
				TaxCalcCombinePenaltyAndInterest = subjurisdiction.Jurisdiction.TaxCalcCombinePenaltyAndInterest,
				TaxCalcRoundMoisFeesSeparately = subjurisdiction.Jurisdiction.TaxCalcRoundMoisFeesSeparately,
				PropertyType = propertyType
			};
			return taxRecordDto;
		}

		private static TaxRecordDto Convert(TaxRecord taxRecord, Subjurisdiction subjurisdiction, bool includeSuitFees, CalculationDate calculationDate, DateTime? judgmentDate, PropertyAccountType propertyType)
		{
			var jurisdiction = subjurisdiction.Jurisdiction;
            // ReSharper disable UseObjectOrCollectionInitializer
            var taxRecordDto = new TaxRecordDto();
            taxRecordDto.BaseTax = taxRecord.BaseTax;
			taxRecordDto.BaseTaxType = jurisdiction.BaseTaxType;
			taxRecordDto.CancelIndicator = CancelIndicatorType.GetFor(taxRecord.CancelIndicator).OrDefault();
			taxRecordDto.CurrentDueDate = calculationDate.Date;
			taxRecordDto.InterestSinkingTax = taxRecord.InterestSinkingTax;
			taxRecordDto.JurisdictionCode = jurisdiction.JurisdictionCode;
			taxRecordDto.MaintenanceOperationsTax = taxRecord.MaintenanceOperationsTax;
			taxRecordDto.PaidIndicator = PaidIndicatorType.GetFor(taxRecord.PaidIndicator).OrDefault();
			taxRecordDto.SubjurisdictionCode = subjurisdiction.SubjurisdictionCode;
			taxRecordDto.TaxYear = taxRecord.TaxYear;
			taxRecordDto.UnderSuit = includeSuitFees;
			taxRecordDto.RollbackIndicator = RollbackIndicatorType.GetFor(taxRecord.RollbackIndicator).OrDefault();
			taxRecordDto.TaxCalcRoundingType = jurisdiction.TaxCalcRoundingType;
			taxRecordDto.TaxCalcCombinePenaltyAndInterest = jurisdiction.TaxCalcCombinePenaltyAndInterest;
			taxRecordDto.TaxCalcRoundMoisFeesSeparately = jurisdiction.TaxCalcRoundMoisFeesSeparately;
			taxRecordDto.JudgmentDate = judgmentDate;
			taxRecordDto.PropertyType = propertyType;
            // ReSharper restore UseObjectOrCollectionInitializer

            if (taxRecord.DelinquencyDate.HasValue)
            {
                taxRecordDto.DelinquencyDate = GetDelinquencyDateInLocalTimeZone(taxRecord.DelinquencyDate.Value);
            }

            return taxRecordDto;
		}

		protected override TaxRecordDto Handle(Request request)
		{
			if (!(request.ConvertibleToTaxRecord is null))
			{
				return Convert(request.ConvertibleToTaxRecord, request.IncludeSuitFees, request.CalculationDate, request.JudgmentDate);
			}

			if (!(request.BankruptcyTaxRecord is null))
			{
				return Convert(request.BankruptcyTaxRecord, request.CalculationDate);
			}

			if (!(request.RavenBankruptcyTaxRecord is null))
			{
				return Convert(request.RavenBankruptcyTaxRecord, request.Subjurisdiction, request.BankruptcyFileDate, request.CalculationDate, request.PropertyType);
			}

			if (!(request.TaxRecord is null))
			{
				return Convert(request.TaxRecord, request.Subjurisdiction, request.IncludeSuitFees, request.CalculationDate, request.JudgmentDate, request.PropertyType);
			}

			if (!(request.RavenSuitTaxRecord is null))
			{
				return Convert(request.RavenSuitTaxRecord, request.Jurisdiction, request.Subjurisdiction, request.IncludeSuitFees, request.CalculationDate, request.PropertyType);
			}

			throw new NotImplementedException("Don't know how to convert inputs to " + nameof(TaxRecordDto));
		}
	}
}