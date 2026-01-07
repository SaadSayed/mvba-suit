using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteJurisdictionLetterDefault : RequestHandler<DeleteJurisdictionLetterDefault.Request, Alert>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;
        private readonly IRavenDbRepository _ravenDbRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteJurisdictionLetterDefault(
            IRavenDbSaveService ravenDbSaveService,
            IRavenDbRepository ravenDbRepository)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _ravenDbRepository = ravenDbRepository;
        }

        private Alert Delete(string id)
        {
            _ravenDbSaveService.Delete<RavenJurisdictionLetterDefault>(id);
            return Alert.Success("Jurisdiction letter default was deleted."); // apparently
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            var @default = _ravenDbRepository.Get<RavenJurisdictionLetterDefault>(request.Id);
            if (@default is null)
            {
                return Alert.GetIdInvalidForTypeAlert<RavenJurisdictionLetterDefault>(request.Id);
            }
            return Delete(request.Id);
        }

        [ExportTsInterface, TsIgnoreBase, System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(string id)
            {
                Id = id;
            }

            [TsNotNull, NotNull]
            public string Id { get; }
        }
    }
}