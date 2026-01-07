using System.Collections.Generic;
using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class UpdateTractCoPlaintiffAmountCurrentTotalDues : RequestHandler<UpdateTractCoPlaintiffAmountCurrentTotalDues.Request>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public UpdateTractCoPlaintiffAmountCurrentTotalDues(IMediator _mediator)
        {
            this._mediator = _mediator;
        }

        private void Set(IEnumerable<TractCoPlaintiffAmount> tractCoPlaintiffAmounts, CalculationDate calculationDate)
        {
            tractCoPlaintiffAmounts.ForEach(x =>
            {
                var calculatedValues = Calculate(x);
                var nextCalculatedValues = Calculate(x); // shouldn't this be the next month? see: UpdateBankruptcyTaxRecordCurrentTotalDues
                x.PenaltyDue = calculatedValues.PenaltyDue;
                x.InterestDue = calculatedValues.InterestDue;
                x.CurrentTotalDue = calculatedValues.TotalDue;
                x.NextTotalDue = nextCalculatedValues.TotalDue;
                x.DueDate = calculationDate.Date;
            });
        }

        private CalculatedTractCoPlaintiffAmountModel Calculate(TractCoPlaintiffAmount tractCoPlaintiffAmount)
        {
            var calculatedTractTaxRecordModel = _mediator.Send(new ConvertToCalculatedTractCoPlaintiffAmountModel.Request(tractCoPlaintiffAmount)).Result;
            return calculatedTractTaxRecordModel;
        }

        protected override void Handle(Request request)
        {
            Set(request.TractCoPlaintiffAmounts, request.CalculationDate);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            public Request(IEnumerable<TractCoPlaintiffAmount> tractCoPlaintiffAmounts, CalculationDate calculationDate)
            {
                TractCoPlaintiffAmounts = tractCoPlaintiffAmounts;
                CalculationDate = calculationDate;
            }

            public IEnumerable<TractCoPlaintiffAmount> TractCoPlaintiffAmounts { get; }
            public CalculationDate CalculationDate { get; }
        }
    }
}