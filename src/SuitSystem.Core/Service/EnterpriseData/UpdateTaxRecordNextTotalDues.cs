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
	public sealed class UpdateTaxRecordNextTotalDues : RequestHandler<UpdateTaxRecordNextTotalDues.Request>
	{
		private readonly IMediator _mediator;

		[System.Diagnostics.DebuggerStepThrough]
		public UpdateTaxRecordNextTotalDues(
			IMediator mediator)
		{
			_mediator = mediator;
		}

		private void Update(IHaveInfoToCalculateTaxes propertyAccount, CalculationDate nextCalculationDate, SubjurisdictionCache subjurisdictionCache)
		{
			// ReSharper disable once ConditionIsAlwaysTrueOrFalse
			if (!(propertyAccount.TaxRecords is null))
			{
				var nextDueDateInUtc = nextCalculationDate.Date.ConvertToUTCDateTimeIfTimeZoneIsNotUTC();
				var lookup = propertyAccount.TaxRecords.ToDictionary(x => x.Key, x => x);
				foreach (var calculatedTaxRecordModel in _mediator.Send(new CalculatePropertyAccountTotalDue.Request(propertyAccount, nextCalculationDate, subjurisdictionCache)).Result)
				{
					var match = lookup[calculatedTaxRecordModel.Key];
					match.NextTotalDue = calculatedTaxRecordModel.TotalDue;
					match.NextDueDate = nextDueDateInUtc;
					match.NextFeeDue = calculatedTaxRecordModel.FeeDue;
					match.NextInterestDue = calculatedTaxRecordModel.InterestDue;
					match.NextPenaltyDue = calculatedTaxRecordModel.PenaltyDue;
					match.NextFeeSource = calculatedTaxRecordModel.FeeSource.Key;
				}
			}
		}

		protected override void Handle(Request request)
		{
			Update(request.PropertyAccount, request.NextCalculationDate, request.SubjurisdictionCache);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(IHaveInfoToCalculateTaxes propertyAccount, CalculationDate nextCalculationDate, SubjurisdictionCache subjurisdictionCache)
            {
                PropertyAccount = propertyAccount;
                NextCalculationDate = nextCalculationDate;
                SubjurisdictionCache = subjurisdictionCache;
            }

            public IHaveInfoToCalculateTaxes PropertyAccount { get; }
            public CalculationDate NextCalculationDate { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
        }
    }
}