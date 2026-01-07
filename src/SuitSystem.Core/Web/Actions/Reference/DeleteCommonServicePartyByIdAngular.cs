using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteCommonServicePartyByIdAngular : RequestHandler<DeleteCommonServicePartyByIdAngular.Request, Alert>
    {
        private readonly ISaveService _saveService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteCommonServicePartyByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(int id)
        {
            var notification = _saveService.Delete<CommonServiceParty>(id);

            var alert = notification.BuildAlert<CommonServiceParty>(Operation.Delete);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var commonServiceParty = _mediator.GetCommonServiceParty(request.CommonServicePartyId); // checked

            return Delete(commonServiceParty.Id);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string commonServicePartyId)
            {
                CommonServicePartyId = commonServicePartyId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(CommonServiceParty))]
            public string CommonServicePartyId { get; }
        }
    }
}