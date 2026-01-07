using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainTractCoPlaintiffToRavenSuitTractCoPlaintiff : RequestHandler<ConvertDomainTractCoPlaintiffToRavenSuitTractCoPlaintiff.Request, RavenSuitTractCoPlaintiff>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainTractCoPlaintiffToRavenSuitTractCoPlaintiff(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RavenSuitTractCoPlaintiff Convert(TractCoPlaintiff source)
        {
            return new RavenSuitTractCoPlaintiff
            {
                AccountNumber = source.AccountNumber,
                CoPlaintiffId = source.Id,
                CommonCoPlaintiffId = source.CommonCoPlaintiff.Id,
                CoPlaintiffAmounts = source.TractCoPlaintiffAmounts.OrderBy(x => x.Id).Select(x => _mediator.Send(new ConvertDomainTractCoPlaintiffAmountToRavenSuitTractCoPlaintiffAmount.Request(x)).Result).ToArray()
            };
        }

        protected override RavenSuitTractCoPlaintiff Handle(Request request)
        {
            return Convert(request.TractCoPlaintiff);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitTractCoPlaintiff>
        {
            public Request(TractCoPlaintiff tractCoPlaintiff)
            {
                TractCoPlaintiff = tractCoPlaintiff;
            }

            public TractCoPlaintiff TractCoPlaintiff { get; }
        }
    }
}