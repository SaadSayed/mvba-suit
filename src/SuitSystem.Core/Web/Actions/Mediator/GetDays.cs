using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetDays : RequestHandler<GetDays.Request, IEnumerable<int?>>
    {
        public static IEnumerable<int?> Get()
        {
            return Enumerable.Range(1, 31).Cast<int?>();
        }

        protected override IEnumerable<int?> Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<int?>>
        {
        }
    }
}