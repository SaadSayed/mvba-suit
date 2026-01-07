using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteUserPreferenceReact : RequestHandler<DeleteUserPreferenceReact.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _ravenDbRepository;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteUserPreferenceReact(
            IMediator mediator,
            IRavenDbRepository ravenDbRepository,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert Delete(RavenUserPreference userPreference)
        {
            if (_mediator.CurrentUser().Key != userPreference.User)
            {
                return Alert.Failure("You cannot delete other users' preferences.");
            }

            _ravenDbSaveService.Delete(userPreference);

            return Alert.Success($"{typeof(RavenUserPreference).GetUiDescription()} was successfully deleted.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var userPreference = _ravenDbRepository.Get<RavenUserPreference>(request.Id);
            if (userPreference is null)
            {
                return Alert.GetIdInvalidForTypeAlert<RavenUserPreference>(request.Id);
            }

            return Delete(userPreference);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        [TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Id { get; }
        }
    }
}