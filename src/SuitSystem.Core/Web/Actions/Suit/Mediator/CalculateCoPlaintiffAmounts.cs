using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class CalculateCoPlaintiffAmounts : RequestHandler<CalculateCoPlaintiffAmounts.Request, IEnumerable<CalculatedTractCoPlaintiffAmountModel>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public CalculateCoPlaintiffAmounts(IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<CalculatedTractCoPlaintiffAmountModel> Calculate(IEnumerable<TractCoPlaintiffAmount> tractCoPlaintiffAmounts)
        {
            var calculatedTractTaxRecordModelList = new List<CalculatedTractCoPlaintiffAmountModel>(tractCoPlaintiffAmounts.Select(Calculate));
            return calculatedTractTaxRecordModelList;
        }

        private CalculatedTractCoPlaintiffAmountModel Calculate(TractCoPlaintiffAmount tractCoPlaintiffAmount)
        {
            var calculatedTractTaxRecordModel = _mediator.Send(new ConvertToCalculatedTractCoPlaintiffAmountModel.Request(tractCoPlaintiffAmount)).Result;
            return calculatedTractTaxRecordModel;
        }

        protected override IEnumerable<CalculatedTractCoPlaintiffAmountModel> Handle(Request request)
        {
            return Calculate(request.TractCoPlaintiffAmounts);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<CalculatedTractCoPlaintiffAmountModel>>
        {
            public Request(IEnumerable<TractCoPlaintiffAmount> tractCoPlaintiffAmounts)
            {
                TractCoPlaintiffAmounts = tractCoPlaintiffAmounts;
            }

            public IEnumerable<TractCoPlaintiffAmount> TractCoPlaintiffAmounts { get; }
        }
    }
}