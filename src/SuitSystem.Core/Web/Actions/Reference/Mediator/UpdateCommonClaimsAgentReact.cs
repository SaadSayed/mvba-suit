using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class UpdateCommonClaimsAgentReact : RequestHandler<UpdateCommonClaimsAgentReact.Request, ReactResponseModel<CommonClaimsAgentReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [DebuggerStepThrough]
        public UpdateCommonClaimsAgentReact(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        [NotNull]
        private ReactResponseModel<CommonClaimsAgentReactModel> Update([NotNull] RavenCommonClaimsAgent agent, [NotNull] IHavePopulateCommonClaimsAgentFields request)
        {
            var populateAlert = _mediator.Send(new PopulateRavenCommonClaimsAgent.Request(agent, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<CommonClaimsAgentReactModel>(null, populateAlert);
            }
            _ravenDbSaveService.Save(agent);
            var model = _mediator.Send(new ConvertToCommonClaimsAgentReactModel.Request(agent)).Result;
            return new ReactResponseModel<CommonClaimsAgentReactModel>(model, Alert.Success("Claims Agent was updated."));
        }

        [NotNull]
        protected override ReactResponseModel<CommonClaimsAgentReactModel> Handle([NotNull] Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonClaimsAgentReactModel>(null, alert);
            }

            var agent = _mediator.GetCommonClaimsAgent(request.Id); // checked
            agent.Inactive = request.Inactive;

            return Update(agent, request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonClaimsAgentReactModel>>, IHavePopulateCommonClaimsAgentFields
        {
            [TsNotNull]
            public string AgentName { get; set; } = "";
            [TsNull]
            public RequestUsAddressModel MailingAddress { get; set; }
            [TsNull]
            public RequestUsAddressModel ShippingAddress { get; set; }
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNull]
            public string Website { get; set; }
            public bool Inactive { get; set; }
            [TsNotNull, NotNull, ValidationType(FieldValidationType.CommonClaimsAgent)]
            public string Id { get; set; } = "";
        }
    }
}