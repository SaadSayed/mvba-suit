using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class GetUserPreference : RequestHandler<GetUserPreference.Request, ReactResponseModel<UserPreferenceReactModel>>
    {
        private readonly IMediator _mediator;

        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public GetUserPreference(
            IRavenDbRepository ravenDbRepository,
            IMediator mediator)
        {
            _ravenDbRepository = ravenDbRepository;
            _mediator = mediator;
        }

        private ReactResponseModel<UserPreferenceReactModel> Get(RavenUserPreference userPreference)
        {
            var letterTemplateModel = _mediator.Send(new ConvertToUserPreferenceReactModel.Request(userPreference)).Result;
            return new ReactResponseModel<UserPreferenceReactModel>
            {
                Item = letterTemplateModel
            };
        }

        protected override ReactResponseModel<UserPreferenceReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<UserPreferenceReactModel>(null, alert);
            }
            var userPreference = _ravenDbRepository.Get<RavenUserPreference>(request.UserPreferenceId);
            if (userPreference is null)
            {
                return new ReactResponseModel<UserPreferenceReactModel> { Alert = Alert.GetIdInvalidForTypeAlert<RavenUserPreference>(request.UserPreferenceId) };
            }
            return Get(userPreference);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<UserPreferenceReactModel>>
        {
            public Request(string userPreferenceId)
            {
                UserPreferenceId = userPreferenceId;
            }

            [TsNotNull, NotNull]
            public string UserPreferenceId { get; }
        }
    }
}