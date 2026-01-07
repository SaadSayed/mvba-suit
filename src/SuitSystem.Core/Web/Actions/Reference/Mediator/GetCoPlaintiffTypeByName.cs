using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class GetCoPlaintiffTypeByName : RequestHandler<GetCoPlaintiffTypeByName.Request, CoPlaintiffType>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCoPlaintiffTypeByName(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CoPlaintiffType Get(string name)
        {
            var coPlaintiffType = _mediator.GetAllCoPlaintiffTypes()
                .SingleOrDefault(x => string.Compare(x.Name, name, StringComparison.CurrentCultureIgnoreCase) == 0);
            return coPlaintiffType;
        }

        protected override CoPlaintiffType Handle(Request request)
        {
            return Get(request.Name);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CoPlaintiffType>
        {
            public Request(string name)
            {
                Name = name;
            }

            public string Name { get; }
        }
    }
}