using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.IndexUpdaters
{
    [UsedImplicitly]
    public sealed class DeleteSuitCaseTractFromRavenDb : RequestHandler<DeleteSuitCaseTractFromRavenDb.Request>
    {
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSuitCaseTractFromRavenDb(
            IRavenDbSaveService ravenDbSaveService)
        {
            _ravenDbSaveService = ravenDbSaveService;
        }

        private void Delete(int tractId)
        {
            if (tractId == 0)
            {
                return;
            }

            _ravenDbSaveService.Delete<RavenSuitCaseTract>(RavenSuitCaseTract.GetRavenId(tractId));
        }

        protected override void Handle(Request request)
        {
            Delete(request.TractId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest
        {
            // ReSharper disable once SuggestBaseTypeForParameterInConstructor
            public Request(Tract tract)
                : this(tract.Id)
            {
            }

            private Request(int tractId)
            {
                TractId = tractId;
            }

            public int TractId { get; }
        }
    }
}