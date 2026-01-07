using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Services;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service.eFileTexas
{
    [UsedImplicitly]
    public sealed class ClearCachedEFileTexasItemsForThisCase : RequestHandler<ClearCachedEFileTexasItemsForThisCase.Request, bool>
    {
        private readonly IMediator _mediator;
        private readonly CacheService _cacheService;

        [System.Diagnostics.DebuggerStepThrough]
        public ClearCachedEFileTexasItemsForThisCase(
            IMediator mediator)
        {
            _mediator = mediator;
            _cacheService = mediator.GetCacheService();
        }

        private bool Clear(Case @case, bool force = false)
        {
            var anyRemoved = false;
            var anyNonErrorFilesExist = false;
            var efilingApi = _mediator.GetEFilingApi();
            foreach (var fileType in NamedConstant<CachedEfiletexasCaseFileType>.GetAll())
            {
                var fileName = fileType.GetFileName(@case) + efilingApi.SourceSuffix;
                var errorFileName = fileName + CachedEfiletexasCaseFileType.ErrorFileSuffix;
                if (_cacheService.Exists(errorFileName))
                {
                    var removed = _cacheService.RemoveIfOlderThan(errorFileName, force ? -1 : 10);
                    anyRemoved |= removed;
                }

                if (_cacheService.Exists(fileName))
                {
                    var removed = _cacheService.RemoveIfOlderThan(fileName, force ? -1 : 10);
                    anyRemoved |= removed;
                    anyNonErrorFilesExist = true;
                }
            }

            return anyRemoved || !anyNonErrorFilesExist;
        }

        protected override bool Handle(Request request)
        {
            return Clear(request.Case, request.Force);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<bool>
        {
            public Request(Case @case, bool force = false)
            {
                Case = @case;
                Force = force;
            }

            public Case Case { get; }
            public bool Force { get; }
        }
    }
}