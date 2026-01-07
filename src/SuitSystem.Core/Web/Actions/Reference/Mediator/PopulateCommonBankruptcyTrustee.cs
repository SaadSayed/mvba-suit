using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateCommonBankruptcyTrustee : RequestHandler<PopulateCommonBankruptcyTrustee.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateCommonBankruptcyTrustee(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Populate(IHavePopulateCommonBankruptcyTrusteeFields source, CommonBankruptcyTrustee commonBankruptcyTrustee)
        {
            if (!source.IsValid<CommonBankruptcyTrustee>(out var alert))
            {
                return alert;
            }

            commonBankruptcyTrustee.MapFrom(source, x=>x.Id);
            commonBankruptcyTrustee.Address = _mediator.Send(new ConvertToAddress.Request(source.Address)).Result;
            commonBankruptcyTrustee.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
            commonBankruptcyTrustee.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
            commonBankruptcyTrustee.Email = source.Email;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.CommonBankruptcyTrustee);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public IHavePopulateCommonBankruptcyTrusteeFields Source { get; }
            public CommonBankruptcyTrustee CommonBankruptcyTrustee { get; }

            public Request(IHavePopulateCommonBankruptcyTrusteeFields source, CommonBankruptcyTrustee commonBankruptcyTrustee)
            {
                Source = source;
                CommonBankruptcyTrustee = commonBankruptcyTrustee;
            }
        }
    }
}