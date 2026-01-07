using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

using TypeGen.Core.TypeAnnotations;

using County = SuitSystem.Core.Domain.County;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class RefreshEfileTexasCodesForCountyAngular : RequestHandler<RefreshEfileTexasCodesForCountyAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public RefreshEfileTexasCodesForCountyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public static string GetSanitizedCourtCode(string courtCode)
        {
            return courtCode is null ? "" : new string(courtCode.Where(char.IsLetterOrDigit).ToArray());
        }

        private Alert Refresh(County county)
        {
            var courtCode = county.EFileTexasCourt.Code;
            if (courtCode is null)
            {
                return Alert.Warning("The county is not configured - nothing to do.", 422);
            }

            _mediator.Send(new EnsureCodesAreCachedForCourt.Request(courtCode, county, ignoreCache:true)).Wait();
            return Alert.Success("Codes refreshed.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var county = _mediator.GetCounty(request.Id); // checked

            return Refresh(county);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeId)]
            public string Id { get; set; } = "";
        }
    }
}