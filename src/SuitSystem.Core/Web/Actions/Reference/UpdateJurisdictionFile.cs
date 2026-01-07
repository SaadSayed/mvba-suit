using JetBrains.Annotations;

using MediatR;

using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class UpdateJurisdictionFile : RequestHandler<UpdateJurisdictionFile.Request, Alert>
    {
        private const string FileNotExistsErrorMessage = "One of more file(s) you are looking for doesn't exist in the system";
        private readonly IMediator _mediator;
        private readonly IRavenDbRepository _repository;
        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly ISystemService _systemService;

        [System.Diagnostics.DebuggerStepThrough]
        public UpdateJurisdictionFile(
            IRavenDbRepository repository,
            IRavenDbSaveService ravenDbSaveService,
            ISystemService systemService,
            IMediator mediator)
        {
            _repository = repository;
            _ravenDbSaveService = ravenDbSaveService;
            _systemService = systemService;
            _mediator = mediator;
        }

        private Alert Update(Request request)
        {
            if (!request.Url.Contains("."))
            {
                return Alert.Failure(FileNotExistsErrorMessage);
            }
            var jurisdictionFile = _repository.Get<RavenJurisdictionFile>(request.Key);
            if (jurisdictionFile is null)
            {
                return Alert.Failure("Cannot find "+nameof(RavenJurisdictionFile)+" "+request.Key);
            }
            jurisdictionFile.Description = request.Description;
            jurisdictionFile.IsPublic = request.IsPublic;
            jurisdictionFile.UpdateDate = _systemService.CurrentDateTime;
            jurisdictionFile.UpdatedBy = _mediator.CurrentUser().LoginName;
            _ravenDbSaveService.Save(jurisdictionFile);
            return Alert.Success($"{request.FileName} was successfully saved");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Update(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationFieldLabel("Jurisdiction File")]
            public string Key { get; set; } = "";
            public string FileName { get; set; }
            public bool IsPublic { get; set; }
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationFieldLabel("File Description")]
            public string Description { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty]
            public string Url { get; set; } = "";
        }
    }
}