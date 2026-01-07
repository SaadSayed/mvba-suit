using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Actions.Dataload.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class UpdateJurisdictionDataloadTheirCodeAngular : RequestHandler<UpdateJurisdictionDataloadTheirCodeAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateJurisdictionDataloadTheirCodeAngular(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Update(Request request)
        {
            var dataloadCodeKey = _mediator.Send(new GetJurisdictionDataloadCodeKey.Request(request.JurisdictionDataloadCodeKey)).Result;
            var mappingCodes = _mediator.GetJurisdictionDataloadMappingCodes(dataloadCodeKey.JurisdictionKey);
            var notification = Notification.Empty;

            if (dataloadCodeKey.MappingCodeType.GetDataMappingCodes(mappingCodes)
                .Any(x => x.JurisdictionKey == dataloadCodeKey.JurisdictionKey && x.TheirCode == request.TheirCode))
            {
                return Alert.Failure("Their Code "+request.TheirCode+" is already in use.");
            }

            var mappingCode = MappingCodeType.GetFor(request.MappingCodeType).GetDataMappingCodes(mappingCodes).FirstOrDefault(x => x.JurisdictionKey == dataloadCodeKey.JurisdictionKey && x.TheirCode == request.OriginalTheirCode);
            if (mappingCode is null)
            {
                return Alert.Failure($"The mapping for Their Code: {request.OriginalTheirCode} was not found in the system.");
            }

            mappingCode.TheirCode = request.TheirCode;

            if (!notification.IsValid)
            {
                return notification.ToAlert();
            }

            _ravenDbSaveService.Save(mappingCodes);
            return Alert.Success("Successfully changed Their Code in the mapping to: "+request.TheirCode);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Update(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull]
            public string TheirCode { get; set; } = "";
            [TsNull, CanBeNull]
            public string OriginalTheirCode { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string JurisdictionDataloadCodeKey { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(MappingCodeType))]
            public string MappingCodeType { get; set; } = "";
        }
    }
}