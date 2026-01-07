using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetCommonServicePartyAngular : RequestHandler<GetCommonServicePartyAngular.Request, CommonServicePartyAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCommonServicePartyAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CommonServicePartyAngularModel Edit(CommonServiceParty commonServiceParty)
        {
            var model = _mediator.Send(new ConvertToCommonServicePartyAngularModel.Request(commonServiceParty)).Result;
            return model;
        }

        protected override CommonServicePartyAngularModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CommonServicePartyAngularModel
                {
                    Alert = alert
                };
            }

            var commonServiceParty = _mediator.GetCommonServiceParty(request.CommonServicePartyId); // checked

            return Edit(commonServiceParty);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CommonServicePartyAngularModel>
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