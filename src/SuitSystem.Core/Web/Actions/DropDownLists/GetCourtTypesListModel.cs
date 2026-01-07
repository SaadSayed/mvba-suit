using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.DropDownLists.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.DropDownLists
{
    [UsedImplicitly]
    public sealed class GetCourtTypesListModel : RequestHandler<GetCourtTypesListModel.Request, ListModel>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetCourtTypesListModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ReSharper disable once MemberCanBePrivate.Global
        public static ListItem GetItem(CourtType x)
        {
            if (x is null)
            {
                return new ListItem();
            }

            return new ListItem(x.Key, x.Description);
        }

        protected override ListModel Handle(Request request)
        {
            return new ListModel(_mediator.Send(new GetCourtTypesOrderedByDescription.Request()).Result.Select(GetItem));
        }

        [ExportTsInterface, TsIgnoreBase]
        [DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel>
        {
        }
    }
}