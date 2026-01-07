using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ListUsersForBatchesAngular : RequestHandler<ListUsersForBatchesAngular.Request, AssignBatchesToUserModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListUsersForBatchesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AssignBatchesToUserModel List()
        {
            return new AssignBatchesToUserModel
            {
                User = new DropDownListModel
                {
                    Values = _mediator.Send(new GetActiveUsersThatHaveAnEmailAddressOrderedByDisplayName.Request()).Result.Select(x => new KeyValue(x.LoginName, x.DisplayName)).ToList()
                }
            };
        }

        protected override AssignBatchesToUserModel Handle(Request request)
        {
            return List();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AssignBatchesToUserModel>
        {
        }
    }
}