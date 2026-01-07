using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyAttorneyContactModel : RequestHandler<ConvertToBankruptcyAttorneyContactModel.Request, BankruptcyAttorneyContactAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyAttorneyContactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyAttorneyContactAngularModel Convert(CommonBankruptcyAttorney source)
        {
            return new BankruptcyAttorneyContactAngularModel
            {
                Name = source.Name,
                FirmName = source.FirmName,
                Address = _mediator.Send(new ConvertToAngularUsAddressModel.Request(source.Address)).Result,
                Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.Phone)).Result,
                Fax = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.Fax)).Result,
                Email = source.Email
            };
        }

        protected override BankruptcyAttorneyContactAngularModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyAttorneyContactAngularModel>
        {
            public Request(CommonBankruptcyAttorney source)
            {
                Source = source;
            }

            public CommonBankruptcyAttorney Source { get; }
        }
    }
}