using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToOfficeReactModel : RequestHandler<ConvertToOfficeReactModel.Request, OfficeReactModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToOfficeReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private OfficeReactModel Convert(Office office)
        {
            var model = new OfficeReactModel
            {
                Id = office.Id.ToString(),
                Key = office.Key,
                Name = office.Name,
                PhoneNumber = _mediator.Send(new ConvertToReactPhoneModel.Request(office.PhoneNumber)).Result,
                FaxNumber = _mediator.Send(new ConvertToReactPhoneModel.Request(office.FaxPhoneNumber)).Result,
                AlternatePhoneNumber = _mediator.Send(new ConvertToReactPhoneModel.Request(office.AlternatePhoneNumber)).Result,
                ShippingAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(office.ShippingAddress)).Result,
                MailingAddress = _mediator.Send(new ConvertToReactUsAddressModel.Request(office.MailingAddress)).Result,
                OfficeType = new KeyAndDescriptionReactModel(office.OfficeType),
                Comment = office.OfficeComment ?? ""
            };
            return model;
        }

        protected override OfficeReactModel Handle(Request request)
        {
            return Convert(request.Office);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<OfficeReactModel>
        {
            public Request([NotNull] Office office)
            {
                Office = office;
            }

            public Office Office { get; }
        }
    }
}