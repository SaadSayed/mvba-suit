using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class MarkNewspaperInactive : RequestHandler<MarkNewspaperInactive.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkNewspaperInactive(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert MarkInactive(int newspaperId)
        {
            var newspaper = newspaperId > 0 ? _mediator.GetNewspaper(newspaperId) : null;
            if (newspaper is null)
            {
                return Alert.Empty();
            }

            newspaper.Inactive = true;
            return _mediator.SaveToSqlServer(newspaper);
        }

        protected override Alert Handle(Request request)
        {
            return MarkInactive(request.NewspaperId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(int newspaperId)
            {
                NewspaperId = newspaperId;
            }

            public int NewspaperId { get; }
        }
    }
}