using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class MarkLawOfficerInactive : RequestHandler<MarkLawOfficerInactive.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public MarkLawOfficerInactive(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert MarkInactive(int lawOfficerId)
        {
            var lawOfficer = lawOfficerId > 0 ? _mediator.GetLawOfficer(lawOfficerId) : null;
            if (lawOfficer is null)
            {
                return Alert.Empty();
            }

            lawOfficer.Inactive = true;
            return _mediator.SaveToSqlServer(lawOfficer);
        }

        protected override Alert Handle(Request request)
        {
            return MarkInactive(request.LawOfficerId);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(int lawOfficerId)
            {
                LawOfficerId = lawOfficerId;
            }

            public int LawOfficerId { get; }
        }
    }
}