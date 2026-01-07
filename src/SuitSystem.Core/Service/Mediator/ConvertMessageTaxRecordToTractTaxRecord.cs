using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

using Subjurisdiction = SuitSystem.Core.Domain.Subjurisdiction;

namespace SuitSystem.Core.Service.Mediator
{

	[UsedImplicitly]
	public sealed class ConvertMessageTaxRecordToTractTaxRecord : RequestHandler<ConvertMessageTaxRecordToTractTaxRecord.Request, TractTaxRecord>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<TractTaxRecord>
		{
			public Request(TaxRecord taxRecord, Subjurisdiction subjurisdiction)
			{
				TaxRecord = taxRecord;
				Subjurisdiction = subjurisdiction;
			}

			public TaxRecord TaxRecord { get; }
			public Subjurisdiction Subjurisdiction { get; }
		}

		protected override TractTaxRecord Handle(Request request)
		{
			var source = request.TaxRecord;
			var tractTaxRecord = new TractTaxRecord
			{
				BaseTax = source.BaseTax,
				CancelIndicator = CancelIndicatorType.GetFor(source.CancelIndicator).OrDefault(),
				PaidIndicator = PaidIndicatorType.GetFor(source.PaidIndicator).OrDefault(),
				InterestSinkingTax = source.InterestSinkingTax,
				MaintenanceOperationsTax = source.MaintenanceOperationsTax,
				TaxYear = source.TaxYear,
				DelinquencyDate = source.DelinquencyDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC(),
				RollbackIndicatorType = RollbackIndicatorType.GetFor(source.RollbackIndicator).OrDefault(),
				Subjurisdiction = request.Subjurisdiction
			};
			return tractTaxRecord;
		}
	}
}