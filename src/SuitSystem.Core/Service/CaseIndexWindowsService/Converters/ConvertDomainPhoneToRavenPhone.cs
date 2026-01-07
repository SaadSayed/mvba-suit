using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainPhoneToRavenPhone : RequestHandler<ConvertDomainPhoneToRavenPhone.Request, RavenPhone>
    {
        private static RavenPhone Convert(Phone source)
        {
            if (source is null)
            {
                return null;
            }

            return new RavenPhone
            {
                Number = source.Number,
                Extension = source.Extension
            };
        }

        protected override RavenPhone Handle(Request request)
        {
            return Convert(request.Phone);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenPhone>
        {
            public Request(Phone phone)
            {
                Phone = phone;
            }

            public Phone Phone { get; }
        }
    }
}