using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class ListBankruptcyFilesReact : RequestHandler<ListBankruptcyFilesReact.Request, ReactResponseListModel<FileReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListBankruptcyFilesReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseListModel<FileReactModel> List(BankruptcyCase bankruptcyCase, [CanBeNull] FilesSortByOptions sortBy, bool requestOrderByDescending)
        {
            var files = _mediator.Send(new ListBankruptcyFiles.Request(bankruptcyCase)).Result
                // .OrderByDescending(x => x.createDateTime).ThenByDescending(x=>x.updateDateTime)
                // .GroupBy(x => x.fileHash).Select(x => x.First()) // no 2 files displayed to the user will have the same file hash
                .ToList();

            var fileModels = ShowSuitCaseFilesAngular.Sort(files, sortBy, requestOrderByDescending)
                .Select(x=>_mediator.Send(new ConvertToFileReactModel.Request(x)).Result)
                .ToList();

            return new ReactResponseListModel<FileReactModel>(fileModels, Alert.Empty());
        }

        protected override ReactResponseListModel<FileReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseListModel<FileReactModel>
                {
                    Alert = alert
                };
            }
            var bankruptcyCase = _mediator.GetBankruptcyCase(request.Id); // checked

            var sortBy = FilesSortByOptions.GetFor(request.SortBy); // checked
            return List(bankruptcyCase, sortBy, request.OrderByDescending);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseListModel<FileReactModel>>
        {
            public Request([NotNull] string id)
            {
                Id = id;
                SortBy = FilesSortByOptions.LastUpdatedAt.Key;
                OrderByDescending = OrderByDescending = true;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyCase))]
            public string Id { get; }
            [TsNull, CanBeNull, ValidationType(typeof(FilesSortByOptions))]
            public string SortBy { get; }
            public bool OrderByDescending { get; }
        }
    }
}