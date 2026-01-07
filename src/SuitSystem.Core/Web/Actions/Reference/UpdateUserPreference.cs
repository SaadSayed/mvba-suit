using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateUserPreference : RequestHandler<UpdateUserPreference.Request, ReactResponseModel<UserPreferenceReactModel>>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateUserPreference(
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<UserPreferenceReactModel> Update(IHavePopulateUserPreferenceFields request, RavenUserPreference existingUserPreference)
        {
            var populateAlert = _mediator.Send(new PopulateRavenUserPreference.Request(request, existingUserPreference)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<UserPreferenceReactModel>(null, populateAlert);
            }
            _ravenDbSaveService.Save(existingUserPreference);

            var model = _mediator.Send(new ConvertToUserPreferenceReactModel.Request(existingUserPreference)).Result;
            var response = new ReactResponseModel<UserPreferenceReactModel>(model, Alert.Empty());

            return response;
        }

        protected override ReactResponseModel<UserPreferenceReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<UserPreferenceReactModel>(null, alert);
            }
            var userPreference = _ravenDbRepository.Get<RavenUserPreference>(request.Id);
            if (userPreference is null)
            {
                return new ReactResponseModel<UserPreferenceReactModel> { Alert = Alert.GetIdInvalidForTypeAlert<RavenUserPreference>(request.Id) };
            }

            return Update(request, userPreference);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<UserPreferenceReactModel>>, IHavePopulateUserPreferenceFields
        {
            [TsNotNull, ValidationRequireNonEmpty]
            public string Id { get; set; } = "";
            [TsNotNull]
            public IList<string> SettingIds { get; set; } = new List<string>();
            [TsNotNull]
            public string Type { get; set; } = "";
            [TsNotNull]
            public string Version { get; set; } = "";
        }
    }
}