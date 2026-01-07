using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetCoPlaintiffTypesListModel : RequestHandler<GetCoPlaintiffTypesListModel.Request, ListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetCoPlaintiffTypesListModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static DropDownListItemModel GetItem(CoPlaintiffType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Id, x.Name);
        }

        protected override ListModel Handle(Request request)
        {
            var values = _mediator.GetAllCoPlaintiffTypes()
                .OrderBy(x => x.Name)
                .Select(GetItem)
                .ToList();
            return new ListModel(values);
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel>
        {
        }
    }
}