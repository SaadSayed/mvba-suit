using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Service.EnterpriseData
{
	[UsedImplicitly]
	public sealed class CalculatePropertyAccountTotalDue : RequestHandler<CalculatePropertyAccountTotalDue.Request, IEnumerable<CalculatedTaxRecordModel>>
	{
		private readonly ITaxCalculator _taxCalculator;
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public CalculatePropertyAccountTotalDue(
			ITaxCalculator taxCalculator,
			IMediator mediator)
		{
			_taxCalculator = taxCalculator;
			_mediator = mediator;
		}

		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<IEnumerable<CalculatedTaxRecordModel>>
		{
			public Request(IHaveInfoToCalculateTaxes propertyAccount, CalculationDate calculationDate, SubjurisdictionCache subjurisdictionCache)
			{
				PropertyAccount = propertyAccount;
				CalculationDate = calculationDate;
				SubjurisdictionCache = subjurisdictionCache;
			}

			public IHaveInfoToCalculateTaxes PropertyAccount { get; }
			public CalculationDate CalculationDate { get; }
			public SubjurisdictionCache SubjurisdictionCache { get; }
		}

		private IEnumerable<CalculatedTaxRecordModel> Calculate(IHaveInfoToCalculateTaxes propertyAccount, CalculationDate calculationDate, SubjurisdictionCache subjurisdictionCache)
		{
			var calculated = new List<CalculatedTaxRecordModel>();
			foreach (var taxRecord in propertyAccount.TaxRecords)
			{
				var subjurisdiction = subjurisdictionCache.TryGet(taxRecord.SubjurisdictionKey);
				if (subjurisdiction is null)
				{
					continue;
				}
				var taxRecordDto = _mediator.Send(new ConvertToTaxRecordDto.Request(taxRecord, subjurisdiction, propertyAccount.HasCauseNumber, calculationDate, propertyAccount.GetJudgmentDate(), PropertyAccountType.GetFor(propertyAccount.PropertyType))).Result;
				var rateSchedule = _mediator.Send(new GetRateSchedule.Request(subjurisdiction, calculationDate, taxRecord.TaxYear)).Result;
				var calculationResult = _taxCalculator.Calculate(taxRecordDto, rateSchedule);
				var calculatedTaxRecord = _mediator.Send(new ConvertTaxRecordDtoToCalculatedTaxRecordModel.Request(calculationResult, subjurisdiction, subjurisdiction.DisplayOrderNumber, taxRecord.Key)).Result;
				calculated.Add(calculatedTaxRecord);
				calculatedTaxRecord.Key = taxRecord.Key;
			}
			return calculated;
		}

		protected override IEnumerable<CalculatedTaxRecordModel> Handle(Request request)
		{
			return Calculate(request.PropertyAccount, request.CalculationDate, request.SubjurisdictionCache);
		}
	}
}