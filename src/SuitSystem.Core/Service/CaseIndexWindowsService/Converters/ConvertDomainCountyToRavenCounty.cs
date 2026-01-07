using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainCountyToRavenCounty : RequestHandler<ConvertDomainCountyToRavenCounty.Request, RavenCounty>
    {

        private static RavenCounty Convert(County county)
        {
            return new RavenCounty
            {
                CountyId = county.Id,
                Name = county.Name,
                Key = county.Key
            };
        }
        
        protected override RavenCounty Handle(Request request)
        {
            return Convert(request.County);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenCounty>
        {
            public County County { get; }

            public Request(County county)
            {
                County = county;
            }
        }
    }
}