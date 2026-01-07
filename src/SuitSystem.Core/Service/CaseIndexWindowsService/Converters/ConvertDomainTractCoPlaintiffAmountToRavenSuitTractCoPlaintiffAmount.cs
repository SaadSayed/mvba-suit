using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainTractCoPlaintiffAmountToRavenSuitTractCoPlaintiffAmount : RequestHandler<ConvertDomainTractCoPlaintiffAmountToRavenSuitTractCoPlaintiffAmount.Request, RavenSuitTractCoPlaintiffAmount>
    {
        private static RavenSuitTractCoPlaintiffAmount Convert(TractCoPlaintiffAmount source)
        {
            return new RavenSuitTractCoPlaintiffAmount
            {
                CoPlaintiffAmountId = source.Id,
                CommonCoPlaintiffAmountTypeId = source.CommonCoPlaintiffAmountType.Id,
                BaseAmount = source.BaseAmount,
                CollectionFee = source.CollectionFee,
                CurrentTotalDue = source.CurrentTotalDue,
                DelinquencyDate = source.DelinquencyDate.ConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                DueDate = source.DueDate.TryConvertToUTCDateTimeIfTimeZoneIsNotUTC(),
                InterestDue = source.InterestDue,
                NextTotalDue = source.NextTotalDue,
                PenaltyDue = source.PenaltyDue,
                Year = source.Year
            };
        }

        protected override RavenSuitTractCoPlaintiffAmount Handle(Request request)
        {
            return Convert(request.TractCoPlaintiffAmount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitTractCoPlaintiffAmount>
        {
            public Request(TractCoPlaintiffAmount tractCoPlaintiffAmount)
            {
                TractCoPlaintiffAmount = tractCoPlaintiffAmount;
            }

            public TractCoPlaintiffAmount TractCoPlaintiffAmount { get; }
        }
    }
}