using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateLawOfficerReact : RequestHandler<PopulateLawOfficerReact.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateLawOfficerReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateLawOfficerFieldsReact source, LawOfficer lawOfficer)
        {
            if (!source.IsValid<LawOfficer>(out var alert))
            {
                return alert;
            }

            lawOfficer.Comment = source.Comment;
            lawOfficer.ContactName = source.ContactName;
            lawOfficer.DeputyName = source.DeputyName;
            lawOfficer.IsServiceOfficer = source.IsServiceOfficer;
            lawOfficer.Name = source.Name;
            lawOfficer.Address = _mediator.Send(new ConvertToAddress.Request(source.Address)).Result;
            lawOfficer.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
            lawOfficer.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
            lawOfficer.DateLastUpdated = _mediator.CurrentDateTime();
            lawOfficer.Comment = source.Comment;
            lawOfficer.LastUpdatedBy = _mediator.CurrentUser();

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.LawOfficer);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(LawOfficer lawOfficer, IHavePopulateLawOfficerFieldsReact source)
            {
                LawOfficer = lawOfficer;
                Source = source;
            }

            public LawOfficer LawOfficer { get; }
            public IHavePopulateLawOfficerFieldsReact Source { get; }
        }
    }
}