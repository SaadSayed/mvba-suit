using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateUserPreference : RequestHandler<CreateUserPreference.Request, ReactResponseModel<UserPreferenceReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateUserPreference(
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<UserPreferenceReactModel> Save(Request request)
        {
            var ravenUserPreference = new RavenUserPreference();

            var populateAlert = _mediator.Send(new PopulateRavenUserPreference.Request(request, ravenUserPreference)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<UserPreferenceReactModel>(null, populateAlert);
            }

            ravenUserPreference.User = _mediator.CurrentUser().Key;
            ravenUserPreference.ControlNumber = GetNewId();
            ravenUserPreference.DomainId = request.DomainId;

            _ravenDbSaveService.Save(ravenUserPreference);

            var model = _mediator.Send(new ConvertToUserPreferenceReactModel.Request(ravenUserPreference)).Result;
            var response = new ReactResponseModel<UserPreferenceReactModel>(model, Alert.Empty());
            return response;
        }

        private string GetNewId()
        {
            var controlNumber = GetNewControlNumber.CreateRandomControlNumber();
            while (!(_ravenDbRepository.Get<RavenUserPreference>(controlNumber) is null))
            {
                controlNumber = GetNewControlNumber.CreateRandomControlNumber();
            }
            return controlNumber;
        }

        protected override ReactResponseModel<UserPreferenceReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<UserPreferenceReactModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<UserPreferenceReactModel>>, IHavePopulateUserPreferenceFields
        {
            [TsNotNull]
            public string DomainId { get; set; } = "";
            [TsNotNull]
            public IList<string> SettingIds { get; set; } = new List<string>();
            [TsNotNull]
            public string Type { get; set; } = "";
            [TsNotNull]
            public string Version { get; set; } = "";
        }
    }
}