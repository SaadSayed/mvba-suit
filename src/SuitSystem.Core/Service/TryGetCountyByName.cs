using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class TryGetCountyByName : RequestHandler<TryGetCountyByName.Request, County>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryGetCountyByName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private County Get(string countyName)
        {
            var counties = _mediator.GetAllCounties();
            return counties.FirstOrDefault(x => string.Equals(x.Name, countyName, StringComparison.CurrentCultureIgnoreCase));
        }

        protected override County Handle(Request request)
        {
            return Get(request.Name);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<County>
        {
            public Request(string name)
            {
                Name = name;
            }

            public string Name { get; }
        }
    }
}