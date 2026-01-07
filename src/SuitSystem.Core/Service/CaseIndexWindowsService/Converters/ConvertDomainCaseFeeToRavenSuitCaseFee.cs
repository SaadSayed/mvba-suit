using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainCaseFeeToRavenSuitCaseFee : RequestHandler<ConvertDomainCaseFeeToRavenSuitCaseFee.Request, RavenSuitCaseFee>
    {
        private static RavenSuitCaseFee Convert(CaseFee source)
        {
            // ReSharper disable UseObjectOrCollectionInitializer
            var result = new RavenSuitCaseFee();
            result.CaseFeeId = source.Id;
            result.Amount = source.Amount;
            result.Description = source.Description;
            result.Type = source.Type.Key ?? SuitCaseFeeType.GetDefault().Key;
            result.Payee = source.Payee;
            result.Paid = source.Paid;
            result.DisplayOrderNumber = source.DisplayOrderNumber;
            // ReSharper restore UseObjectOrCollectionInitializer
            return result;
        }

        protected override RavenSuitCaseFee Handle(Request request)
        {
            return Convert(request.CaseFee);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitCaseFee>
        {
            public Request(CaseFee caseFee)
            {
                CaseFee = caseFee;
            }

            public CaseFee CaseFee { get; }
        }
    }
}