using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class ListDataloadFilesAngular : RequestHandler<ListDataloadFilesAngular.Request, DataloadFileListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListDataloadFilesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DataloadFileListModel GetFileList(bool showAllFiles)
        {
            var files = _mediator.Send(new GetDataloadDirectoryFileList.Request()).Result
                .Select(x => new DataloadFileListItemModel(x))
                .Where(x => showAllFiles || x.FileType.ShowOnListPage)
                .ToList();
            var model = new DataloadFileListModel
            {
                Items = files.OrderBy(x => x.Name.ToLower()).ThenByDescending(x => x.FileDate).ToList(),
                Directory = _mediator.GetApplicationConfigurationSetting("SuitSystem.ClientDataloadDirectory")
            };
            return model;
        }

        protected override DataloadFileListModel Handle(Request request)
        {
            return GetFileList(request.ShowAllFiles);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DataloadFileListModel>
        {
            public Request(bool showAllFiles = false)
            {
                ShowAllFiles = showAllFiles;
            }

            public bool ShowAllFiles { get; }
        }
    }
}