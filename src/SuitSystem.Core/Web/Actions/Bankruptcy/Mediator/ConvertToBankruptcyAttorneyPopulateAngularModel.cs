using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyAttorneyPopulateAngularModel : RequestHandler<ConvertToBankruptcyAttorneyPopulateAngularModel.Request, BankruptcyAttorneyPopulateAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyAttorneyPopulateAngularModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyAttorneyPopulateAngularModel Convert(CommonBankruptcyAttorney source)
        {
            return new BankruptcyAttorneyPopulateAngularModel
            {
                Name = source.Name,
                FirmName = source.FirmName,
                Address = _mediator.Send(new ConvertToAddressModel.Request(source.Address)).Result,
                Phone = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.Phone)).Result,
                Fax = _mediator.Send(new ConvertToAngularPhoneModel.Request(source.Fax)).Result,
                Email = source.Email
            };
        }

        protected override BankruptcyAttorneyPopulateAngularModel Handle(Request request)
        {
            return Convert(request.CommonBankruptcyAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyAttorneyPopulateAngularModel>
        {
            public Request(CommonBankruptcyAttorney commonBankruptcyAttorney)
            {
                CommonBankruptcyAttorney = commonBankruptcyAttorney;
            }

            public CommonBankruptcyAttorney CommonBankruptcyAttorney { get; }
        }
    }
}