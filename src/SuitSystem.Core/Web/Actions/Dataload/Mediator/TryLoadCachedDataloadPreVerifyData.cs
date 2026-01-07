using System.IO;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Utilities.Json;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Dataload.Mediator
{
    [UsedImplicitly]
    public sealed class TryLoadCachedDataloadPreVerifyData : RequestHandler<TryLoadCachedDataloadPreVerifyData.Request, DataloadPreVerifyModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryLoadCachedDataloadPreVerifyData(IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        private DataloadPreVerifyModel PreVerify(string fileName)
        {
            var dataloadDirectory = _mediator.Send(new GetDataloadDirectory.Request()).Result;
            var filePath = Path.Combine(dataloadDirectory, fileName);
            var newFileHash = filePath.GetFileHash();
            var existingFileHash = Path.Combine(_mediator.Send(new GetDataloadExistingFilesArchiveFilePath.Request()).Result, fileName).GetFileHash();

            var jsonResultFilePath = Path.Combine(_mediator.Send(new GetTempPath.Request()).Result, fileName + "." + newFileHash + ".ex" + existingFileHash + ".json");
            if (_mediator.FileExists(jsonResultFilePath))
            {
                return JsonReaderWriter.DeserializeFromJsonFile<DataloadPreVerifyModel>(jsonResultFilePath);
            }

            return null;
        }

        protected override DataloadPreVerifyModel Handle(Request request)
        {
            return PreVerify(request.FileName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadPreVerifyModel>
        {
            public Request(string fileName)
            {
                FileName = fileName;
            }

            public string FileName { get; }
        }
    }
}