using System;
using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.TaxCalculation
{
	[UsedImplicitly]
	public sealed class GetRateSchedule : RequestHandler<GetRateSchedule.Request, RateSchedule>
	{

		private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public GetRateSchedule(IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<RateSchedule>
		{
			public Subjurisdiction Subjurisdiction { get; }
			public int StartYear { get; }
			public int EndYear { get; }
			public CalculationDate CalculationDate { get; }
			public int TaxYear { get; }

			public Request(Subjurisdiction subjurisdiction, CalculationDate calculationDate, int taxYear)
			{
				Subjurisdiction = subjurisdiction;
				CalculationDate = calculationDate;
				TaxYear = taxYear;
			}

			public Request(Subjurisdiction subjurisdiction, int startYear, int endYear)
			{
				Subjurisdiction = subjurisdiction;
				StartYear = startYear;
				EndYear = endYear;
			}
		}

		private RateSchedule Get(Subjurisdiction subjurisdiction, CalculationDate calculationDate, int taxYear)
		{
			return Get(subjurisdiction, Math.Min(calculationDate.Year, taxYear), Math.Max(calculationDate.Year, taxYear));
		}

		private RateSchedule Get(Subjurisdiction subjurisdiction, int startYear, int endYear)
		{
			var key = startYear + "-" + endYear;
			if (subjurisdiction.RateSchedules.TryGetValue(key, out var rateSchedule))
			{
				return rateSchedule;
			}
			rateSchedule = new RateSchedule(
				subjurisdiction.Key, 
				subjurisdiction.AttorneyFeeRate, 
				subjurisdiction.Fee3311Enabled, 
				subjurisdiction.Fee3311Rate, 
				subjurisdiction.PenaltyAndInterestRateName == "NC" ? 0 : subjurisdiction.BankruptcyCollectionFeeRate);

			PopulateRateScheduleYears(rateSchedule, startYear, endYear);
			var penaltyAndInterestRatesPerYear = GetPenaltyAndInterestRatesPerYear(endYear, subjurisdiction.PenaltyAndInterestRateName);
			AddPenaltyAndInterestRates(rateSchedule, penaltyAndInterestRatesPerYear, startYear, endYear);
			var collectionFeeRatesPerYear = GetCollectionFeeRatesPerYear(subjurisdiction, endYear);
			AddCollectionFeeRates(rateSchedule, collectionFeeRatesPerYear, startYear, endYear);

			subjurisdiction.RateSchedules.Add(key, rateSchedule);
			return rateSchedule;
		}

		public static void AddCollectionFeeRates(RateSchedule rateSchedule, IEnumerable<KeyValuePair<int, SubjurisdictionCollectionFee>> collectionFeeRatesPerYear, int startYear, int endYear)
		{
			MapRates(rateSchedule, collectionFeeRatesPerYear, startYear, endYear);
		}

		public static void AddPenaltyAndInterestRates(RateSchedule rateSchedule, IEnumerable<KeyValuePair<int, PenaltyAndInterestRate>> penaltyAndInterestRatesPerYear, int startYear, int endYear)
		{
			MapRates(rateSchedule, penaltyAndInterestRatesPerYear, startYear, endYear);
		}

		private static IEnumerable<KeyValuePair<int, T>> DistributeRatesAcrossYears<T>(IList<T> feesByEffectiveYear, [NotNull] Func<T, int> getYear, int endYear)
		{
			var distributeRatesAcrossYears = feesByEffectiveYear.ToRanges(getYear, endYear).FlattenRanges();
			return distributeRatesAcrossYears;
		}

		public static IEnumerable<KeyValuePair<int, SubjurisdictionCollectionFee>> GetCollectionFeeRatesPerYear(Subjurisdiction subjurisdiction, int endYear)
		{
			var collectionFeeRatesByStartYear = subjurisdiction.SubjurisdictionCollectionFees
				.Where(x => x.EffectiveYear <= endYear)
				.ToArray();
			return DistributeRatesAcrossYears(collectionFeeRatesByStartYear, x => x.EffectiveYear, endYear);
		}

		public IEnumerable<KeyValuePair<int, PenaltyAndInterestRate>> GetPenaltyAndInterestRatesPerYear(int endYear, string penaltyAndInterestRateName)
		{
			var penaltyAndInterestRatesByStartYear = GetPenaltyAndInterestRates(penaltyAndInterestRateName).Where(x => x.EffectiveTaxYear <= endYear).ToArray();
			return DistributeRatesAcrossYears(penaltyAndInterestRatesByStartYear, x => x.EffectiveTaxYear, endYear);
		}

		private IEnumerable<PenaltyAndInterestRate> GetPenaltyAndInterestRates(string penaltyAndInterestRateName)
		{
			var ratesWithName = _mediator.GetPenaltyAndInterestRatesByName(penaltyAndInterestRateName);

			if (!ratesWithName.Any())
			{
				aeridyAndDeveloperLogger.Warn("penalty rates named '" + penaltyAndInterestRateName + "' do not exist");
			}

			return ratesWithName;
		}

		private static void MapRates(RateSchedule rateSchedule, IEnumerable<KeyValuePair<int, PenaltyAndInterestRate>> rates, int startYear, int endYear)
		{
			foreach (var rate in rates.Where(x => x.Key >= startYear && x.Key <= endYear))
			{
				var ratesPerYear = rateSchedule.RatesPerYear[rate.Key];
				ratesPerYear.InterestCalcType = rate.Value.InterestCalcType;
				ratesPerYear.NewInterestMonthlyRate = rate.Value.NewInterestMonthlyRate;
				ratesPerYear.OldInterestMonthlyRate = rate.Value.OldInterestMonthlyRate;
				ratesPerYear.PenaltyMaxRate = rate.Value.PenaltyMaxRate;
				ratesPerYear.PenaltyMonthlyRate = rate.Value.PenaltyMonthlyRate;
				ratesPerYear.PenaltyRateOffset = rate.Value.PenaltyRateOffset;
				ratesPerYear.ExcludeFees = !rate.Value.CalculateFees;
			}
		}

		private static void MapRates(RateSchedule rateSchedule, IEnumerable<KeyValuePair<int, SubjurisdictionCollectionFee>> rates, int startYear, int endYear)
		{
			foreach (var rate in rates.Where(x => x.Key >= startYear && x.Key <= endYear))
			{
				var ratesPerYear = rateSchedule.RatesPerYear[rate.Key];
				if (rate.Value.CollectionFeeRate > 0)
				{
					ratesPerYear.CollectionFeeRateApplicable = true;
				}
				ratesPerYear.CollectionFeeRate = rate.Value.CollectionFeeRate;
			}
		}

		public static void PopulateRateScheduleYears(RateSchedule rateSchedule, int startYear, int endYear)
		{
			for (var year = startYear; year <= endYear; year++)
			{
				var ratePerYear = new RateSchedule.RatePerYear
				                  {
					                  SuitFeeRate = rateSchedule.SuitFeeRate,
									  Fee3311Enabled = rateSchedule.Fee3311Enabled,
									  Fee3311Rate = rateSchedule.Fee3311Rate,
									  BankruptcyCollectionFeeRate = rateSchedule.BankruptcyCollectionFeeRate
				                  };
				rateSchedule.RatesPerYear.Add(year, ratePerYear);
			}
		}

		protected override RateSchedule Handle(Request request)
		{
			if (!(request.CalculationDate is null))
			{
				return Get(request.Subjurisdiction, request.CalculationDate, request.TaxYear);
			}

			return Get(request.Subjurisdiction, request.StartYear, request.EndYear);
		}
	}
}