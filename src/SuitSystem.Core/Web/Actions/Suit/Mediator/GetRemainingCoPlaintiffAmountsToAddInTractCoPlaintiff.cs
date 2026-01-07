using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetRemainingCoPlaintiffAmountsToAddInTractCoPlaintiff : RequestHandler<GetRemainingCoPlaintiffAmountsToAddInTractCoPlaintiff.Request, IList<CommonCoPlaintiffAmountType>>
    {
        private static IList<CommonCoPlaintiffAmountType> Get(TractCoPlaintiff tractCoPlaintiff, int? year)
        {
            var amountTypes = tractCoPlaintiff.CommonCoPlaintiff.AmountTypes;
            var amountTypesWithCurrentYearAmounts = tractCoPlaintiff.TractCoPlaintiffAmounts.Where(x => x.Year == year).Select(x => x.CommonCoPlaintiffAmountType).Distinct().ToList();
            var remainingCommonCoPlaintiffAmountTypes = amountTypes.Except(amountTypesWithCurrentYearAmounts).ToList();
            return remainingCommonCoPlaintiffAmountTypes;
        }

        protected override IList<CommonCoPlaintiffAmountType> Handle(Request request)
        {
            return Get(request.TractCoPlaintiff, request.Year);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<CommonCoPlaintiffAmountType>>
        {
            public Request(TractCoPlaintiff tractCoPlaintiff, int? year)
            {
                TractCoPlaintiff = tractCoPlaintiff;
                Year = year;
            }

            public TractCoPlaintiff TractCoPlaintiff { get; }
            public int? Year { get; }
        }
    }
}