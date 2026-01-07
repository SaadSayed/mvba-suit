using System;
using System.Collections.Generic;

using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToTaxYearSubTotalModelForTemplates : RequestHandler<ConvertToTaxYearSubTotalModelForTemplates.Request, TaxYearSubTotalModelForTemplates>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public ConvertToTaxYearSubTotalModelForTemplates(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]
		public sealed class Request : IRequest<TaxYearSubTotalModelForTemplates>
		{
			public IList<IBankruptcyTaxRecord> BankruptcyTaxRecords { get; }
			public IList<CalculatedTaxRecordModel> CalculatedTaxRecordModels { get; }
			public IList<IConvertibleToTaxRecordDto> ConvertibleToTaxRecordDtos { get; }

			public Request(IList<IConvertibleToTaxRecordDto> convertibleToTaxRecordDtos)
			{
				ConvertibleToTaxRecordDtos = convertibleToTaxRecordDtos;
			}

			public Request(IList<CalculatedTaxRecordModel> calculatedTaxRecordModels)
			{
				CalculatedTaxRecordModels = calculatedTaxRecordModels;
			}

			public Request(IList<IBankruptcyTaxRecord> bankruptcyTaxRecords)
			{
				BankruptcyTaxRecords = bankruptcyTaxRecords;
			}
		}

		public TaxYearSubTotalModelForTemplates Convert(IList<IConvertibleToTaxRecordDto> source)
		{
			if (source.Any())
			{
				DateTime? nextDueDate = null;
				DateTime? thirdDueDate = null;
				var dueDate = source.First().CalculatedAmounts.DueDate;
				if (dueDate.HasValue)
				{
					nextDueDate = dueDate.Value.AddMonths(1);
					thirdDueDate = dueDate.Value.AddMonths(2);
				}

                // ReSharper disable UseObjectOrCollectionInitializer
                var convert = new TaxYearSubTotalModelForTemplates();
                convert.SuitFees = source.Sum(x => x.CalculatedAmounts.CurrentMonth.SuitFee).RoundUpToNearestPenny();
				convert.SuitFeesNextMonth = source.Sum(x => x.CalculatedAmounts.NextMonth.SuitFee).RoundUpToNearestPenny();
				convert.SuitFeesThirdMonth = source.Sum(x => x.CalculatedAmounts.ThirdMonth.SuitFee).RoundUpToNearestPenny();
				convert.CollectionFees = source.Sum(x => x.CalculatedAmounts.CurrentMonth.CollectionFee).RoundUpToNearestPenny();
				convert.CollectionFeesNextMonth = source.Sum(x => x.CalculatedAmounts.NextMonth.CollectionFee).RoundUpToNearestPenny();
				convert.CollectionFeesThirdMonth = source.Sum(x => x.CalculatedAmounts.ThirdMonth.CollectionFee).RoundUpToNearestPenny();
				convert.CollectionFeesFourthMonth = source.Sum(x => x.CalculatedAmounts.FourthMonth.CollectionFee).RoundUpToNearestPenny();
				convert.BaseTax = source.Sum(x => x.BaseTax).RoundUpToNearestPenny();
				convert.DueDate = dueDate;
				convert.NextDueDate = nextDueDate;
				convert.ThirdDueDate = thirdDueDate;
				convert.PenaltyAndInterest = source.Sum(x => x.CalculatedAmounts.CurrentMonth.PenaltyDue + x.CalculatedAmounts.CurrentMonth.InterestDue).RoundUpToNearestPenny();
				convert.PenaltyAndInterestNextMonth = source.Sum(x => x.CalculatedAmounts.NextMonth.PenaltyDue + x.CalculatedAmounts.NextMonth.InterestDue).RoundUpToNearestPenny();
				convert.PenaltyAndInterestThirdMonth = source.Sum(x => x.CalculatedAmounts.ThirdMonth.PenaltyDue + x.CalculatedAmounts.ThirdMonth.InterestDue).RoundUpToNearestPenny();
				convert.PenaltyAndInterestFourthMonth = source.Sum(x => x.CalculatedAmounts.FourthMonth.PenaltyDue + x.CalculatedAmounts.FourthMonth.InterestDue).RoundUpToNearestPenny();
				convert.TotalAmountDue = source.Sum(x => x.CalculatedAmounts.CurrentMonth.TotalDue).RoundUpToNearestPenny();
				convert.TotalAmountDueNextMonth = source.Sum(x => x.CalculatedAmounts.NextMonth.TotalDue).RoundUpToNearestPenny();
				convert.TotalAmountDueThirdMonth = source.Sum(x => x.CalculatedAmounts.ThirdMonth.TotalDue).RoundUpToNearestPenny();
				convert.TotalAmountDueFourthMonth = source.Sum(x => x.CalculatedAmounts.FourthMonth.TotalDue).RoundUpToNearestPenny();
				convert.Year = source.First().TaxYear.ToString();
				convert.HasMultipleTaxRecords = source.Skip(1).Any();
				convert.SubjurisdictionName = source.First().Subjurisdiction.ContractSortName;
				convert.TaxRecords = source.Select(x => _mediator.Send(new ConvertToTaxRecordModelForTemplates.Request(x)).Result).OrderBy(x => x.DisplayOrderNumber).ToList();
                // ReSharper restore UseObjectOrCollectionInitializer
				return convert;
			}

			var currentDateTime = _mediator.CurrentDateTime();
			return new TaxYearSubTotalModelForTemplates
			{
				DueDate = currentDateTime.Date,
				Year = currentDateTime.Date.Year.ToString()
			};
		}

		public TaxYearSubTotalModelForTemplates Convert(IList<CalculatedTaxRecordModel> source)
		{
			if (source.Any())
			{
				return new TaxYearSubTotalModelForTemplates
					       {
							   AttorneyFees = source.Sum(x => x.FeeDue).RoundUpToNearestPenny(),
						       BaseTax = source.Sum(x => x.BaseTax).RoundUpToNearestPenny(),
						       Year = source.First().TaxYear.ToString(),
						       PenaltyAndInterest = source.Sum(x => x.PenaltyDue + x.InterestDue).RoundUpToNearestPenny(),
						       HasMultipleTaxRecords = source.Skip(1).Any(),
						       SubjurisdictionName = source.First().Subjurisdiction.ContractSortName,
						       TaxRecords = source.Select(x => _mediator.Send(new ConvertToTaxRecordModelForTemplates.Request(x)).Result).OrderBy(x => x.DisplayOrderNumber).ToList(),
						       TotalAmountDue = source.Sum(x => x.TotalDue).RoundUpToNearestPenny()
					       };
			}
			return new TaxYearSubTotalModelForTemplates
				       {
					       Year = _mediator.CurrentDateTime().Date.Year.ToString()
				       };
		}

		private TaxYearSubTotalModelForTemplates Convert(IList<IBankruptcyTaxRecord> source)
		{
			if (source.Any())
			{
				var subTotal = new TaxYearSubTotalModelForTemplates
				{
					SuitFees = source.Sum(x => x.SuitFee).RoundUpToNearestPenny(),
					CollectionFees = source.Sum(x => x.CollectionFee).RoundUpToNearestPenny(),
					BaseTax = source.Sum(x => x.BaseTax).RoundUpToNearestPenny(),
					Year = source.First().TaxYear.ToString(),
					PenaltyAndInterest = source.Sum(x => x.PenaltyDue + x.InterestDue).RoundUpToNearestPenny(),
					HasMultipleTaxRecords = source.Skip(1).Any(),
					SubjurisdictionName = source.First().Subjurisdiction.ContractSortName,
					TaxRecords = source.Select(x => _mediator.Send(new ConvertToTaxRecordModelForTemplates.Request(x)).Result).OrderBy(x => x.DisplayOrderNumber).ToList(),
					TotalAmountDue = source.Sum(x => x.CurrentTotalDue).RoundUpToNearestPenny(),
					HasEstimatedTaxes = source.Any(x => x.IsEstimate)
				};
				return subTotal;
			}
			return new TaxYearSubTotalModelForTemplates
			{
				Year = _mediator.CurrentDateTime().Date.Year.ToString()
			};
		}


		protected override TaxYearSubTotalModelForTemplates Handle(Request request)
		{
			if (!(request.ConvertibleToTaxRecordDtos is null))
			{
				return Convert(request.ConvertibleToTaxRecordDtos);
			}

			if (!(request.BankruptcyTaxRecords is null))
			{
				return Convert(request.BankruptcyTaxRecords);
			}

			return Convert(request.CalculatedTaxRecordModels);
		}
	}
}