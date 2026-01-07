using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetCountiesThatHaveCourtsListModel : RequestHandler<GetCountiesThatHaveCourtsListModel.Request, ListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetCountiesThatHaveCourtsListModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static ListItem GetItem(County x)
        {
            if (x is null)
            {
                return new ListItem();
            }

            return new ListItem(x.Key, x.Name);
        }

        protected override ListModel Handle(Request request)
        {
            var listModel = new ListModel(_mediator.GetAllStateCourts()
                .SelectMany(x => x.Counties)
                .Distinct()
                .OrderBy(county => county.Name)
                .Select(GetItem));
            return listModel;
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel>
        {
        }
    }
}