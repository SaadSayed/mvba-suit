using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateCommonServicePartyReact : RequestHandler<CreateCommonServicePartyReact.Request, ReactResponseModel<CommonServicePartyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCommonServicePartyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonServicePartyReactModel> Save(IHavePopulateCommonServicePartyFieldsReact request)
        {
            var commonServiceParty = new CommonServiceParty();

            var populateAlert = _mediator.Send(new PopulateCommonServicePartyReact.Request(request, commonServiceParty)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<CommonServicePartyReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(commonServiceParty);
            var alert = notification.BuildAlert<CommonServiceParty>(Operation.Save);
            var model = _mediator.Send(new ConvertToCommonServicePartyReactModel.Request(commonServiceParty)).Result;
            return new ReactResponseModel<CommonServicePartyReactModel>(model, alert);
        }

        protected override ReactResponseModel<CommonServicePartyReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonServicePartyReactModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonServicePartyReactModel>>, IHavePopulateCommonServicePartyFieldsReact
        {
            [TsNotNull]
            public string Description { get; set; } = "";
            [TsNull]
            public string ServiceParty { get; set; }
            [TsNotNull]
            public RequestGlobalAddressModelWithCounty ServiceAddress { get; set; } = new RequestGlobalAddressModelWithCounty();
            [TsNotNull]
            public string ServicePartyTypeKey { get; set; } = "";
        }
    }
}