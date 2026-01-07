using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class TryConvertDomainBankruptcyAttorneyToRavenBankruptcyAttorney : RequestHandler<TryConvertDomainBankruptcyAttorneyToRavenBankruptcyAttorney.Request, RavenBankruptcyAttorney>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public TryConvertDomainBankruptcyAttorneyToRavenBankruptcyAttorney(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [CanBeNull]
        private RavenBankruptcyAttorney Convert(BankruptcyAttorney source)
        {
            if (source is null)
            {
                return null;
            }

            // ReSharper disable UseObjectOrCollectionInitializer
            var ravenBankruptcyAttorney = new RavenBankruptcyAttorney();
            ravenBankruptcyAttorney.BankruptcyAttorneyId = source.Id;
            ravenBankruptcyAttorney.Name = source.Name;
            ravenBankruptcyAttorney.FirmName = source.FirmName;
            ravenBankruptcyAttorney.Email = source.Email;
            ravenBankruptcyAttorney.ParticipantTypeIsUncertain = source.ParticipantTypeIsUncertain;
            ravenBankruptcyAttorney.Fax = _mediator.Send(new ConvertDomainPhoneToRavenPhone.Request(source.Fax)).Result;
            ravenBankruptcyAttorney.Phone = _mediator.Send(new ConvertDomainPhoneToRavenPhone.Request(source.Phone)).Result;
            ravenBankruptcyAttorney.Address = _mediator.Send(new TryConvertDomainAddressToRavenAddress.Request(source.Address)).Result;
            ravenBankruptcyAttorney.RepresentedPartyIds = source.RepresentedParties.OrderBy(x => x.Id).Select(x => x.Id).ToArray();
            ravenBankruptcyAttorney.DisplayOrderNumber = source.DisplayOrderNumber;
            ravenBankruptcyAttorney.ServiceType = source.ServiceType?.Key;
            ravenBankruptcyAttorney.Status = source.Inactive ? "inactive": "active";
            ravenBankruptcyAttorney.IsProSe = source.IsProSe;
            ravenBankruptcyAttorney.Inactive = source.Inactive;
            // ReSharper restore UseObjectOrCollectionInitializer

            return ravenBankruptcyAttorney;
        }

        protected override RavenBankruptcyAttorney Handle(Request request)
        {
            return Convert(request.BankruptcyAttorney);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyAttorney>
        {
            public Request(BankruptcyAttorney bankruptcyAttorney)
            {
                BankruptcyAttorney = bankruptcyAttorney;
            }

            public BankruptcyAttorney BankruptcyAttorney { get; }
        }
    }
}