using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateCommonServicePartyReact : RequestHandler<UpdateCommonServicePartyReact.Request, ReactResponseModel<CommonServicePartyReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateCommonServicePartyReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonServicePartyReactModel> Update(CommonServiceParty commonServiceParty, IHavePopulateCommonServicePartyFieldsReact request)
        {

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

            var commonServiceParty = _mediator.GetCommonServiceParty(request.Id); // checked

            return Update(commonServiceParty, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonServicePartyReactModel>>, IHavePopulateCommonServicePartyFieldsReact
        {
            [TsNotNull, NotNull, ValidationType(typeof(CommonServiceParty))]
            public string Id { get; set; } = "";
            [TsNull]
            public string ServiceParty { get; set; }
            [TsNotNull]
            public RequestGlobalAddressModelWithCounty ServiceAddress { get; set; } = new RequestGlobalAddressModelWithCounty();
            [TsNotNull]
            public string ServicePartyTypeKey { get; set; } = "";
            [TsNotNull]
            public string Description { get; set; } = "";
        }
    }
}