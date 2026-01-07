using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainAlternateBusinessNameToRavenBankruptcyDebtorDBA : RequestHandler<ConvertDomainAlternateBusinessNameToRavenBankruptcyDebtorDBA.Request, RavenBankruptcyDebtorDBA>
    {
        private static RavenBankruptcyDebtorDBA Convert(AlternateBusinessName source)
        {
            var result = new RavenBankruptcyDebtorDBA
            {
                DbaId = source.Id,
                Name = source.Name,
                NameType = source.NameType.Key
            };
            return result;
        }

        protected override RavenBankruptcyDebtorDBA Handle(Request request)
        {
            return Convert(request.AlternateBusinessName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyDebtorDBA>
        {
            public Request(AlternateBusinessName alternateBusinessName)
            {
                AlternateBusinessName = alternateBusinessName;
            }

            public AlternateBusinessName AlternateBusinessName { get; }
        }
    }
}