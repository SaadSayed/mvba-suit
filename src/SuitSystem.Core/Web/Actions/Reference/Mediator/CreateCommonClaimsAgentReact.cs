using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.Raven;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class CreateCommonClaimsAgentReact : RequestHandler<CreateCommonClaimsAgentReact.Request, ReactResponseModel<CommonClaimsAgentReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _repository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [DebuggerStepThrough]
        public CreateCommonClaimsAgentReact(
            IMediator mediator,
            IRavenDbRepository repository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _repository = repository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        [NotNull]
        private ReactResponseModel<CommonClaimsAgentReactModel> Create([NotNull] IHavePopulateCommonClaimsAgentFields request)
        {
            var agent = new RavenCommonClaimsAgent
            {
                ControlNumber = GetNewControlNumber(),
                Inactive = false
            };

            var populateAlert = _mediator.Send(new PopulateRavenCommonClaimsAgent.Request(agent, request)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<CommonClaimsAgentReactModel>(null, populateAlert);
            }
            _ravenDbSaveService.Save(agent);
            var model = _mediator.Send(new ConvertToCommonClaimsAgentReactModel.Request(agent)).Result;
            return new ReactResponseModel<CommonClaimsAgentReactModel>(model, Alert.Success("Agent was created."));
        }

        [NotNull]
        private string GetNewControlNumber()
        {
            string controlNumber;
            do
            {
                controlNumber = "BCA-"+Actions.Mediator.GetNewControlNumber.CreateRandomControlNumber();
            } while (ControlNumberIsInUse(controlNumber));

            return controlNumber;
        }

        private bool ControlNumberIsInUse([NotNull] string controlNumber)
        {
            var ravenControlNumber = new RavenControlNumber(controlNumber);
            var isInUse = !(_repository.Get<RavenCommonClaimsAgent>(ravenControlNumber) is null);
            return isInUse;
        }

        [NotNull]
        protected override ReactResponseModel<CommonClaimsAgentReactModel> Handle([NotNull] Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<CommonClaimsAgentReactModel>(null, alert);
            }
            return Create(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<CommonClaimsAgentReactModel>>, IHavePopulateCommonClaimsAgentFields
        {
            [TsNotNull]
            // ReSharper disable once AssignNullToNotNullAttribute
            public string AgentName { get; set; } = null;
            [TsNull]
            public RequestUsAddressModel MailingAddress { get; set; }
            [TsNull]
            public RequestUsAddressModel ShippingAddress { get; set; }
            [TsNull]
            public RequestPhoneModel Phone { get; set; }
            [TsNull]
            public string Website { get; set; }
        }
    }

    public interface IHavePopulateCommonClaimsAgentFields : IAmValidatable
    {
        [NotNull, ValidationRequireNonEmpty]
        string AgentName { get; set; }
        [CanBeNull]
        RequestUsAddressModel MailingAddress { get; set; }
        [CanBeNull]
        RequestUsAddressModel ShippingAddress { get; set; }
        [CanBeNull]
        RequestPhoneModel Phone { get; set; }
        [CanBeNull]
        string Website { get; set; }
    }
}