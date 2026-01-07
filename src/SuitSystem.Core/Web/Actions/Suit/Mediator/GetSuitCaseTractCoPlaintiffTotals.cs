using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCaseTractCoPlaintiffTotals : RequestHandler<GetSuitCaseTractCoPlaintiffTotals.Request, IList<TractCoPlaintiffAmountModel2>>
    {
        private static IList<TractCoPlaintiffAmountModel2> GetTotals(IList<TractCoPlaintiffAmountModel2> tractCoPlaintiffAmounts)
        {
            var yearTotals = new List<TractCoPlaintiffAmountModel2>();
            yearTotals.AddRange(tractCoPlaintiffAmounts.GroupBy(x => x.Year).Select(GetTractCoPlaintiffAmountModel2));

            tractCoPlaintiffAmounts.AddRange(yearTotals);
            tractCoPlaintiffAmounts = tractCoPlaintiffAmounts
                .OrderBy(x => x.Year)
                .ThenBy(x => x.IsSubTotal).ToList();

            if (tractCoPlaintiffAmounts.Count > 0)
            {
                tractCoPlaintiffAmounts.Add(new TractCoPlaintiffAmountModel2
                {
                    BaseAmount = yearTotals.Sum(y => y.BaseAmount),
                    PenaltyDue = yearTotals.Sum(y => y.PenaltyDue),
                    InterestDue = yearTotals.Sum(y => y.InterestDue),
                    FeeDue = yearTotals.Sum(y => y.FeeDue),
                    TotalDue = yearTotals.Sum(y => y.TotalDue),
                    IsTotal = true
                });
            }

            return tractCoPlaintiffAmounts;
        }

        private static TractCoPlaintiffAmountModel2 GetTractCoPlaintiffAmountModel2(IGrouping<int?, TractCoPlaintiffAmountModel2> x)
        {
            return new TractCoPlaintiffAmountModel2
            {
                BaseAmount = x.Sum(y => y.BaseAmount),
                PenaltyDue = x.Sum(y => y.PenaltyDue),
                InterestDue = x.Sum(y => y.InterestDue),
                FeeDue = x.Sum(y => y.FeeDue),
                TotalDue = x.Sum(y => y.TotalDue),
                Year = x.Key,
                IsSubTotal = true
            };
        }

        protected override IList<TractCoPlaintiffAmountModel2> Handle(Request request)
        {
            return GetTotals(request.TractCoPlaintiffAmounts);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<TractCoPlaintiffAmountModel2>>
        {
            public Request(IList<TractCoPlaintiffAmountModel2> tractCoPlaintiffAmounts)
            {
                TractCoPlaintiffAmounts = tractCoPlaintiffAmounts;
            }

            public IList<TractCoPlaintiffAmountModel2> TractCoPlaintiffAmounts { get; }
        }
    }
}