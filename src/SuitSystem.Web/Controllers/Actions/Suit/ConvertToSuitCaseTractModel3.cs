using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

namespace SuitSystem.Web.Controllers.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCaseTractModel3 : RequestHandler<ConvertToSuitCaseTractModel3.Request, SuitCaseTractModel3>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCaseTractModel3(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private SuitCaseTractModel3 Convert(Tract tract)
        {
            var result = _mediator.Send(new ConvertToSuitCaseTractModel.Request(tract)).Result;
            var model = result.MapTo<SuitCaseTractModel3>();
            model.Id = tract.Id.ToString();
            return model;
        }

        protected override SuitCaseTractModel3 Handle(Request request)
        {
            return Convert(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<SuitCaseTractModel3>
        {
            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
        }
    }
}