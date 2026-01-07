using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateOfficeAngular : RequestHandler<PopulateOfficeAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateOfficeAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Convert(IHavePopulateOfficeFieldsAngular source, Office office)
        {
            if (!source.IsValid<Office>(out var alert))
            {
                return alert;
            }

            office.OfficeType = OfficeType.GetFor(source.OfficeTypeKey);
            office.Name = source.Name;
            office.PhoneNumber = _mediator.Send(new ConvertToPhone.Request(source.PhoneNumber)).Result;
            office.FaxPhoneNumber = _mediator.Send(new ConvertToPhone.Request(source.FaxNumber)).Result;
            office.AlternatePhoneNumber = _mediator.Send(new ConvertToPhone.Request(source.AlternatePhoneNumber)).Result;
            office.MailingAddress = _mediator.Send(new ConvertToAddress.Request(source.MailingAddress)).Result;
            office.ShippingAddress = _mediator.Send(new ConvertToAddress.Request(source.ShippingAddress)).Result;
            office.OfficeComment = source.Comment;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Convert(request.Source, request.Office);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateOfficeFieldsAngular source, Office office)
            {
                Source = source;
                Office = office;
            }

            public IHavePopulateOfficeFieldsAngular Source { get; }
            public Office Office { get; }
        }
    }
}