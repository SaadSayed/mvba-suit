using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainNonMvbaClientToMessageNonMvbaClient : RequestHandler<ConvertDomainNonMvbaClientToMessageNonMvbaClient.Request, RavenNonMvbaClient>
    {
        private static RavenNonMvbaClient Convert(NonMvbaClientTract source)
        {
            return new RavenNonMvbaClient
            {
                PartyId = source.Party.Id,
                TaxYear = source.TaxYear,
                TotalDue = source.TotalDue,
                AmountNotProvided = source.AmountNotProvided,
                NoTaxesDue = source.NoTaxesDue
            };
        }

        protected override RavenNonMvbaClient Handle(Request request)
        {
            return Convert(request.NonMvbaClientTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenNonMvbaClient>
        {
            public Request(NonMvbaClientTract nonMvbaClientTract)
            {
                NonMvbaClientTract = nonMvbaClientTract;
            }

            public NonMvbaClientTract NonMvbaClientTract { get; }
        }
    }
}