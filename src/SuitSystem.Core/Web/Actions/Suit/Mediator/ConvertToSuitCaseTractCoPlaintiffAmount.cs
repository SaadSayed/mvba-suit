using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseTractCoPlaintiffAmount : RequestHandler<ConvertToSuitCaseTractCoPlaintiffAmount.Request, TractCoPlaintiffAmount>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseTractCoPlaintiffAmount(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private TractCoPlaintiffAmount Convert(TractCoPlaintiffAmountModel2 amount, TractCoPlaintiff tractCoPlaintiff)
        {
// ReSharper disable once PossibleInvalidOperationException
            var year = amount.Year ?? _mediator.CurrentDateTime().Year;
            var commonCoPlaintiffAmountType = _mediator.GetCommonCoPlaintiffAmountType(amount.AmountTypeId);

            var tractCoPlaintiffAmount = tractCoPlaintiff.TractCoPlaintiffAmounts
                                             .FirstOrDefault(x => x.CommonCoPlaintiffAmountType == commonCoPlaintiffAmountType && x.Year == year)
                                         ?? new TractCoPlaintiffAmount
                                         {
                                             CommonCoPlaintiffAmountType = commonCoPlaintiffAmountType,
                                             DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(year, amount.DelinquencyDate),
                                             Year = year,
                                             TractCoPlaintiff = tractCoPlaintiff
                                         };
            tractCoPlaintiffAmount.BaseAmount = amount.BaseAmount ?? 0;
            return tractCoPlaintiffAmount;
        }

        protected override TractCoPlaintiffAmount Handle(Request request)
        {
            return Convert(request.TractCoPlaintiffAmountModel2, request.TractCoPlaintiff);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<TractCoPlaintiffAmount>
        {
            public Request(TractCoPlaintiffAmountModel2 tractCoPlaintiffAmountModel2, TractCoPlaintiff tractCoPlaintiff)
            {
                TractCoPlaintiffAmountModel2 = tractCoPlaintiffAmountModel2;
                TractCoPlaintiff = tractCoPlaintiff;
            }

            public TractCoPlaintiffAmountModel2 TractCoPlaintiffAmountModel2 { get; }
            public TractCoPlaintiff TractCoPlaintiff { get; }
        }
    }
}