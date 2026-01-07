using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Dataload
{
    [UsedImplicitly]
    public sealed class GetTheSoftwareGroupSplitAccountsFileDropDownListAngular : RequestHandler<GetTheSoftwareGroupSplitAccountsFileDropDownListAngular.Request, DropDownListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetTheSoftwareGroupSplitAccountsFileDropDownListAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DropDownListModel GetSplitAccountsFilesList(string splitAccountsFileName)
        {
            var files = _mediator.Send(new GetDataloadDirectoryFileList.Request()).Result
                .Where(x => x.FileType == FileType.TheSoftwareGroupSplitAccountFile)
                .Select(x => new DataloadFileListItemModel(x))
                .ToList();
            var model = new DropDownListModel
            {
                Values = files
                    .OrderBy(x => x.Name.ToLower())
                    .Select(x => GetItem(x.Name))
                    .ToList(),
                SelectedValue = string.IsNullOrEmpty(splitAccountsFileName) ? null : GetItem(splitAccountsFileName)
            };
            return model;
        }

        private static KeyValue GetItem(string splitAccountsFileName)
        {
            return new KeyValue(splitAccountsFileName, splitAccountsFileName);
        }

        protected override DropDownListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DropDownListModel
                {
                    Alert = alert
                };
            }
            return GetSplitAccountsFilesList(request.SelectedSplitAccountsFileName);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DropDownListModel>
        {
            public Request(string selectedSplitAccountsFileName = null)
            {
                SelectedSplitAccountsFileName = selectedSplitAccountsFileName;
            }

            [TsNull, CanBeNull]
            public string SelectedSplitAccountsFileName { get; }
        }
    }
}