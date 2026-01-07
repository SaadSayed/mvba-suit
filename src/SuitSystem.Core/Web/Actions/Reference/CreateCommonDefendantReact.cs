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
    public sealed class CreateCommonDefendantReact : RequestHandler<CreateCommonDefendantReact.Request, ReactResponseModel<CommonDefendantReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateCommonDefendantReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<CommonDefendantReactModel> Save(IHavePopulateCommonDefendantFieldsReact request)
        {
            var commonDefendant = new CommonDefendant();

            var populateAlert = _mediator.Send(new PopulateCommonDefendantReact.Request(request, commonDefendant)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<CommonDefendantReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(commonDefendant);
            var alert = notification.BuildAlert<CommonDefendant>(Operation.Save);
            var model = _mediator.Send(new ConvertToCommonDefendantReactModel.Request(commonDefendant)).Result;
            return new ReactResponseModel<CommonDefendantReactModel>(model, alert);
        }

        protected override ReactResponseModel<CommonDefendantReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonDefendantReactModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonDefendantReactModel>>, IHavePopulateCommonDefendantFieldsReact
        {
            [TsNull]
            public string Alias { get; set; }
            [TsNull]
            public string BusinessIncorporationStateKey { get; set; }
            [TsNull]
            public string BusinessStatusKey { get; set; }
            [TsNotNull]
            public string CapacityKey { get; set; } = "";
            [TsNull]
            public string CommonServicePartyId { get; set; }
            [TsNotNull]
            public string DefendantTypeKey { get; set; } = "";
            [TsNull]
            public string Information { get; set; }
            [TsNull]
            public string LienReference { get; set; }
            [TsNull]
            public RequestGlobalAddressModel MailingAddress { get; set; }
            [TsNotNull]
            public string Name { get; set; } = "";
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNull]
            public string SecretaryOfStateTypeKey { get; set; }
            [TsNull]
            public string ServiceParty { get; set; }
            [TsNull]
            public RequestGlobalAddressModelWithCounty ServiceAddress { get; set; }
            [TsNotNull]
            public string ServicePartyTypeKey { get; set; } = "";
            [TsNotNull]
            public string ServiceTypeKey { get; set; } = "";
            [TsNotNull]
            public string Description { get; set; } = "";
            [TsNull]
            public string SpecialInstructions { get; set; }
        }
    }
}