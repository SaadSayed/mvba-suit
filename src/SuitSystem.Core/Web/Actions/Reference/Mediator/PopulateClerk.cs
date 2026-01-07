using System.Diagnostics;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateClerk : RequestHandler<PopulateClerk.Request, Alert>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public PopulateClerk(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateClerkFields source, Clerk clerk)
        {
            if (!source.IsValid<Clerk>(out var alert))
            {
                return alert;
            }

            clerk.Name = source.Name;
            clerk.Inactive = false;
            clerk.Address = _mediator.Send(new ConvertToAddress.Request(source.Address)).Result;
            clerk.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
            clerk.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
            clerk.CourtesyTitle = CourtesyTitleType.GetFor(source.CourtesyTitleTypeKey);
            clerk.DateLastUpdated = _mediator.CurrentDateTime();
            clerk.LastUpdatedBy = _mediator.CurrentUser();

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.Clerk);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateClerkFields source, Clerk clerk)
            {
                Source = source;
                Clerk = clerk;
            }

            public IHavePopulateClerkFields Source { get; }
            public Clerk Clerk { get; }
        }
    }
}