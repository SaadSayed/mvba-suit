using System;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;
using SuitSystem.Core.TaxCalculation;
using SuitSystem.Core.Xpertdoc.Model;

namespace SuitSystem.Core.Xpertdoc.Converters
{
	[UsedImplicitly]
	public sealed class ConvertToTaxRecordModelForTemplates : RequestHandler<ConvertToTaxRecordModelForTemplates.Request, TaxRecordModelForTemplates>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<TaxRecordModelForTemplates>
		{
			public CalculatedTaxRecordModel CalculatedTaxRecordModel { get; }
			public IBankruptcyTaxRecord BankruptcyTaxRecord { get; }
			public IConvertibleToTaxRecordDto ConvertibleToTaxRecordDto { get; }

			public Request([NotNull] IBankruptcyTaxRecord bankruptcyTaxRecord)
			{
				BankruptcyTaxRecord = bankruptcyTaxRecord;
			}

			public Request([NotNull] IConvertibleToTaxRecordDto convertibleToTaxRecordDto)
			{
				ConvertibleToTaxRecordDto = convertibleToTaxRecordDto;
			}

			public Request([NotNull] CalculatedTaxRecordModel calculatedTaxRecordModel)
			{
				CalculatedTaxRecordModel = calculatedTaxRecordModel;
			}
		}

		private static TaxRecordModelForTemplates Convert(IBankruptcyTaxRecord source)
		{
			var taxRecordModel = new TaxRecordModelForTemplates
				                     {
					                     CollectionFeeDue = source.CollectionFee == 0 ? (decimal?)null : source.CollectionFee,
					                     SuitFeeDue = source.SuitFee == 0 ? (decimal?)null : source.SuitFee,
					                     BaseTax = source.BaseTax,
					                     TaxYear = source.TaxYear,
					                     PenaltyAndInterestDue = source.PenaltyDue + source.InterestDue,
					                     TotalDue = source.CurrentTotalDue,
					                     SubjurisdictionName = source.Subjurisdiction.ContractSortName,
					                     DisplayOrderNumber = source.Subjurisdiction.DisplayOrderNumber
				                     };
			return taxRecordModel;
		}

		public static TaxRecordModelForTemplates Convert(IConvertibleToTaxRecordDto source)
		{
			var taxRecordModel = new TaxRecordModelForTemplates
			{
				CollectionFeeDue = source.CalculatedAmounts.CurrentMonth.CollectionFee == 0 ? (decimal?)null : source.CalculatedAmounts.CurrentMonth.CollectionFee,
				SuitFeeDue = source.CalculatedAmounts.CurrentMonth.SuitFee == 0 ? (decimal?)null : source.CalculatedAmounts.CurrentMonth.SuitFee,
				BaseTax = source.BaseTax,
				TaxYear = source.TaxYear,
				PenaltyAndInterestDue = source.CalculatedAmounts.CurrentMonth.PenaltyDue + source.CalculatedAmounts.CurrentMonth.InterestDue,
				TotalDue = source.CalculatedAmounts.CurrentMonth.TotalDue,
				SubjurisdictionName = source.Subjurisdiction.ContractSortName,
				DisplayOrderNumber = source.Subjurisdiction.DisplayOrderNumber
			};
			return taxRecordModel;
		}

		public static TaxRecordModelForTemplates Convert(CalculatedTaxRecordModel source)
		{
			var taxRecordModel = new TaxRecordModelForTemplates
			{
				//				CollectionFeeDue = source.CollectionFee == 0 ? (decimal?)null : source.CollectionFee,
				SuitFeeDue = source.FeeDue == 0 ? (decimal?)null : source.FeeDue,
				BaseTax = source.BaseTax,
				TaxYear = source.TaxYear,
				PenaltyAndInterestDue = source.PenaltyDue + source.InterestDue,
				TotalDue = source.TotalDue,
				SubjurisdictionName = source.Subjurisdiction.ContractSortName,
				DisplayOrderNumber = source.Subjurisdiction.DisplayOrderNumber
			};
			return taxRecordModel;
		}


		protected override TaxRecordModelForTemplates Handle(Request request)
		{
			if (!(request.BankruptcyTaxRecord is null))
			{
				return Convert(request.BankruptcyTaxRecord);
			}
			if (!(request.ConvertibleToTaxRecordDto is null))
			{
				return Convert(request.ConvertibleToTaxRecordDto);
			}
			if (!(request.CalculatedTaxRecordModel is null))
			{
				return Convert(request.CalculatedTaxRecordModel);
			}

			throw new ArgumentException("Can't convert null to " + nameof(TaxRecordModelForTemplates));
		}
	}
}