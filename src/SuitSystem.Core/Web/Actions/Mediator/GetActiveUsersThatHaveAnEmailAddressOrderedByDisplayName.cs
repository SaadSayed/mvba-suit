using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetActiveUsersThatHaveAnEmailAddressOrderedByDisplayName : RequestHandler<GetActiveUsersThatHaveAnEmailAddressOrderedByDisplayName.Request, IOrderedEnumerable<RavenUser>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetActiveUsersThatHaveAnEmailAddressOrderedByDisplayName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IOrderedEnumerable<RavenUser> Get()
        {
            return _mediator.Send(new GetAllActiveUsersForList.Request(x => x.DisplayName)).Result
                .Where(x => !string.IsNullOrEmpty(x.Email))
                .Where(x => !x.LoginName.StartsWith("mvba", StringComparison.CurrentCultureIgnoreCase))
                .GroupBy(x => x.Email) // because Aeridy has 2 logins
                .Select(x => x.First())
                .OrderBy(x => x.DisplayName);
        }

        protected override IOrderedEnumerable<RavenUser> Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IOrderedEnumerable<RavenUser>>
        {
        }
    }
}