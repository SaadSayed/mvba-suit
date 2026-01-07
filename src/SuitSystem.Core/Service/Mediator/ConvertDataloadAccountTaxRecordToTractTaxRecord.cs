using System;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.Mediator
{
	[UsedImplicitly]
	public sealed class ConvertDataloadAccountTaxRecordToTractTaxRecord : RequestHandler<ConvertDataloadAccountTaxRecordToTractTaxRecord.Request, TractTaxRecord>
	{
		[System.Diagnostics.DebuggerStepThrough]public sealed class Request : IRequest<TractTaxRecord>
		{
			public Request(DataloadAccountTaxRecord taxRecord, Subjurisdiction subjurisdiction)
			{
				TaxRecord = taxRecord;
				Subjurisdiction = subjurisdiction;
			}

			public DataloadAccountTaxRecord TaxRecord { get; }
			public Subjurisdiction Subjurisdiction { get; }
		}

		protected override TractTaxRecord Handle(Request request)
		{
			var source = request.TaxRecord;
			DateTime? delinquencyDate = null;
			if (DateTime.TryParse(source.DelinquencyDate, out var dd))
			{
				delinquencyDate = dd;
			}

			var taxYear = int.Parse(source.TaxYear);
			var tractTaxRecord = new TractTaxRecord
			{
				BaseTax = source.BaseTax,
				CancelIndicator = CancelIndicatorType.GetFor(source.CancelIndicator).OrDefault(),
				PaidIndicator = PaidIndicatorType.GetFor(source.PaidIndicator).OrDefault(),
				InterestSinkingTax = source.InterestSinkingTax??0,
				MaintenanceOperationsTax = source.MaintenanceOperationsTax??0,
				TaxYear = taxYear,
				DelinquencyDate = delinquencyDate.TryConvertToLocalDateTimeIfTimeZoneIsUTC(),
				RollbackIndicatorType = RollbackIndicatorType.GetFor(source.RollbackIndicator).OrDefault(),
				Subjurisdiction = request.Subjurisdiction
			};
			return tractTaxRecord;
		}
	}
}