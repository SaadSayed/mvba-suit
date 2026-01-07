using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainAlternateNameToRavenBankruptcyParticipantAKA : RequestHandler<ConvertDomainAlternateNameToRavenBankruptcyParticipantAKA.Request, RavenBankruptcyParticipantAKA>
    {
        private static RavenBankruptcyParticipantAKA Convert(AlternateName source)
        {
            var result = new RavenBankruptcyParticipantAKA
            {
                AkaId = source.Id,
                Name = source.Name,
                NameType = source.NameType.Key
            };
            return result;
        }

        protected override RavenBankruptcyParticipantAKA Handle(Request request)
        {
            return Convert(request.AlternateName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyParticipantAKA>
        {
            public Request(AlternateName alternateName)
            {
                AlternateName = alternateName;
            }

            public AlternateName AlternateName { get; }
        }
    }
}