using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateCommonBankruptcyAttorney : RequestHandler<PopulateCommonBankruptcyAttorney.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateCommonBankruptcyAttorney(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Convert(IHavePopulateCommonBankruptcyAttorneyFields source, CommonBankruptcyAttorney commonBankruptcyAttorney)
        {
            if (!source.IsValid<CommonBankruptcyAttorney>(out var alert))
            {
                return alert;
            }

            commonBankruptcyAttorney.Name = source.Name;
            commonBankruptcyAttorney.FirmName = source.FirmName;
            commonBankruptcyAttorney.Address = _mediator.Send(new ConvertToAddress.Request(source.Address)).Result;
            commonBankruptcyAttorney.Fax = _mediator.Send(new ConvertToPhone.Request(source.Fax)).Result;
            commonBankruptcyAttorney.Phone = _mediator.Send(new ConvertToPhone.Request(source.Phone)).Result;
            commonBankruptcyAttorney.Email = source.Email;

            return Alert.Success("");
        }

        protected override Alert Handle(Request request)
        {
            return Convert(request.Source, request.Dest);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public IHavePopulateCommonBankruptcyAttorneyFields Source { get; }
            public CommonBankruptcyAttorney Dest { get; }

            public Request(IHavePopulateCommonBankruptcyAttorneyFields source, [NotNull] CommonBankruptcyAttorney dest)
            {
                Source = source;
                Dest = dest;
            }

        }
    }
}