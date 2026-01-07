using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.DropDownLists.Mediator
{
    [UsedImplicitly]
    public sealed class GetCourtTypesOrderedByDescription : RequestHandler<GetCourtTypesOrderedByDescription.Request, IOrderedEnumerable<CourtType>>
    {
        protected override IOrderedEnumerable<CourtType> Handle(Request request)
        {
            return CourtType.GetAll()
                .OrderBy(x => x.Description);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IOrderedEnumerable<CourtType>>
        {
        }
    }
}