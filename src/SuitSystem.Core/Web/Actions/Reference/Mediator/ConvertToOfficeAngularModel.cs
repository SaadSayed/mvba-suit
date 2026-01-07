using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToOfficeAngularModel : RequestHandler<ConvertToOfficeAngularModel.Request, OfficeAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToOfficeAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private OfficeAngularModel Convert(Office office)
        {
            var model = office.MapTo<OfficeAngularModel>();
            model.Id = office.Id.ToString();
            model.PhoneNumber = _mediator.Send(new ConvertToAngularPhoneModel.Request(office.PhoneNumber)).Result;
            model.FaxNumber = _mediator.Send(new ConvertToAngularPhoneModel.Request(office.FaxPhoneNumber)).Result;
            model.AlternatePhoneNumber = _mediator.Send(new ConvertToAngularPhoneModel.Request(office.AlternatePhoneNumber)).Result;
            model.ShippingAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(office.ShippingAddress)).Result;
            model.MailingAddress = _mediator.Send(new ConvertToAngularUsAddressModel.Request(office.MailingAddress)).Result;
            model.OfficeType = _mediator.Send(new GetOfficeTypesDropDownList.Request(office.OfficeType)).Result;
            model.Comment = office.OfficeComment;
            return model;
        }

        protected override OfficeAngularModel Handle(Request request)
        {
            return Convert(request.Office);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<OfficeAngularModel>
        {
            public Request([NotNull] Office office)
            {
                Office = office;
            }

            public Office Office { get; }
        }
    }
}