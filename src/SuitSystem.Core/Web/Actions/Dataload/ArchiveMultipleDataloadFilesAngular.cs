using System.Collections.Generic;
using System.IO;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Infrastructure.Messaging;
using SuitSystem.Core.Persistence.RavenDb;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class ArchiveMultipleDataloadFilesAngular : RequestHandler<ArchiveMultipleDataloadFilesAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbMessageRepository _ravenDbMessageRepository;

        [System.Diagnostics.DebuggerStepThrough]
        public ArchiveMultipleDataloadFilesAngular(
            IMediator mediator,
            IRavenDbMessageRepository ravenDbMessageRepository)
        {
            _mediator = mediator;
            _ravenDbMessageRepository = ravenDbMessageRepository;
        }

        protected override Alert Handle(Request request)
        {
            foreach (var fileName in request.Files)
            {
                var files = new List<FileAndType>();

                {
                    var dataloadDirFiles = _mediator.Send(new GetDataloadDirectoryFileList.Request()).Result;
                    var parentFileInfo = dataloadDirFiles.FirstOrDefault(x => x.FileName == fileName);
                    if (parentFileInfo is null)
                    {
                        continue;
                    }

                    files.Add(parentFileInfo);
                    var fileType = parentFileInfo.FileType;

                    var expectedFileExtension = Path.GetExtension(fileName);
                    var potentialTaxRecordFiles = dataloadDirFiles
                        .Where(x => x.FileType.ClientSoftwareType == fileType.ClientSoftwareType)
                        .Where(x => Path.GetExtension(x.FileName) == expectedFileExtension)
                        .ToList();
                    files.AddRange(potentialTaxRecordFiles);
                }

                _ravenDbMessageRepository.Save(new ArchiveDataloadFilesAsync.Request(files.Select(x=>x.FileName).ToList(), request.MoveFiles), _mediator.CurrentUser().LoginName);
            }

            return Alert.Success("Files archived");
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IList<string> files, bool moveFiles)
            {
                Files = files;
                MoveFiles = moveFiles;
            }

            public IList<string> Files { get; }
            public bool MoveFiles { get; }
        }
    }
}