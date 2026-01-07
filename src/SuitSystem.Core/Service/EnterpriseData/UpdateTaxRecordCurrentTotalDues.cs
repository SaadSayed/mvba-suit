using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Service.EnterpriseData
{
	[UsedImplicitly]
	public sealed class UpdateTaxRecordCurrentTotalDues : RequestHandler<UpdateTaxRecordCurrentTotalDues.Request>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public UpdateTaxRecordCurrentTotalDues(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private void Update(IHaveInfoToCalculateTaxes propertyAccount, CalculationDate calculationDate, SubjurisdictionCache subjurisdictionCache)
		{
			// ReSharper disable once ConditionIsAlwaysTrueOrFalse
			if (!(propertyAccount.TaxRecords is null))
			{
				var currentDueDateInUtc = calculationDate.Date.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
                var duplicateKeys = propertyAccount.TaxRecords.Select(x => x.Key).GroupBy(x => x).Where(x => x.Count() > 1).ToList();
                if (duplicateKeys.Any())
                {
                    throw new Exception("Account " + propertyAccount.AccountNumber + " has multiple tax records for: " + duplicateKeys);
                }
                var lookup = propertyAccount.TaxRecords.ToDictionary(x => x.Key);
				foreach (var calculatedTaxRecordModel in _mediator.Send(new CalculatePropertyAccountTotalDue.Request(propertyAccount, calculationDate, subjurisdictionCache)).Result)
				{
					var match = lookup[calculatedTaxRecordModel.Key];
					match.CurrentTotalDue = calculatedTaxRecordModel.TotalDue;
					match.CurrentDueDate = currentDueDateInUtc;
					match.CurrentFeeDue = calculatedTaxRecordModel.FeeDue;
					match.CurrentInterestDue = calculatedTaxRecordModel.InterestDue;
					match.CurrentPenaltyDue = calculatedTaxRecordModel.PenaltyDue;
					match.CurrentFeeSource = calculatedTaxRecordModel.FeeSource.Key;
				}
			}
		}

		protected override void Handle(Request request)
		{
			Update(request.PropertyAccount, request.CalculationDate, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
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
    }
}