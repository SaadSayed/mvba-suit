using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;
using MvbaCore.Services;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateDataloadSummaries : RequestHandler<PopulateDataloadSummaries.Request, Notification>
    {
        private readonly IFileSystemService _fileSystemService;
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;
        private readonly IRavenDbRepository _ravenDbRepository;

        [DebuggerStepThrough]
        public PopulateDataloadSummaries(
            IMediator mediator,
            IFileSystemService fileSystemService,
            IRavenDbRepository ravenDbRepository,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _fileSystemService = fileSystemService;
            _ravenDbRepository = ravenDbRepository;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        private Notification Start()
        {
            var mapoutArchiveDir = _mediator.Send(new GetDataloadArchivePath.Request()).Result;
            var jurisdictions = _mediator.GetAllJurisdictions();
            var jurisdictionsDataloadArchiveDirectories = jurisdictions
                .Select(x => Path.Combine(mapoutArchiveDir, x.Key))
                .Where(x => _fileSystemService.DirectoryExists(x))
                .ToList();
            foreach (var toLoad in jurisdictionsDataloadArchiveDirectories.Select(GetFilesToLoad).Where(toLoad => toLoad.Any()))
            {
                foreach (var file in toLoad)
                {
                    _ravenDbMessageRepository.Save(new PopulateDataloadSummaryAsync.Request(file), _mediator.CurrentUser().LoginName, optionalFileName:nameof(PopulateDataloadSummaryAsync) + "_" + Path.GetFileNameWithoutExtension(file));
                }
            }

            return Notification.Empty;
        }

        private List<string> GetFilesToLoad(string jurisdictionArchiveDir)
        {
            var mapoutFiles = _fileSystemService.GetFiles(jurisdictionArchiveDir, "mapout_*").Where(x => x.Contains("_Primary"));
            var toLoad = new List<string>();
            foreach (var mapoutFile in mapoutFiles)
            {
                var dataloadKey = PopulateDataloadSummaryAsync.GetDataloadKeyFromFileName(mapoutFile);
                if (!_ravenDbRepository.Exists<Core.Service.EnterpriseData.Dataload>(dataloadKey.ToFullyQualifiedRavenDbId<Core.Service.EnterpriseData.Dataload>()))
                {
                    continue;
                }

                if (_ravenDbRepository.Exists<DataloadSummary>(dataloadKey.ToFullyQualifiedRavenDbId<DataloadSummary>()))
                {
                    continue;
                }

                toLoad.Add(mapoutFile);
            }

            return toLoad;
        }

        protected override Notification Handle(Request request)
        {
            return Start();
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
        }
    }
}