using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainParticipantToRavenBankruptcyParticipant : RequestHandler<ConvertDomainParticipantToRavenBankruptcyParticipant.Request, RavenBankruptcyParticipant>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainParticipantToRavenBankruptcyParticipant(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RavenBankruptcyParticipant Convert(Participant source)
        {
            var result = source.MapTo<RavenBankruptcyParticipant>();
            result.Name = source.Name;
            result.CorporateTaxId = source.CorporateTaxId;
            result.ParticipantId = source.Id;
            result.SSN = source.SSN;
            result.Email = source.Email;
            if (!(source.Fax is null))
            {
                result.Fax = _mediator.Send(new ConvertDomainPhoneToRavenPhone.Request(source.Fax)).Result;
            }

            if (!(source.Phone is null))
            {
                result.Phone = _mediator.Send(new ConvertDomainPhoneToRavenPhone.Request(source.Phone)).Result;
            }

            result.ParticipantType = source.ParticipantType == BankruptcyParticipantType.Custom ? source.CustomParticipantType ?? source.ParticipantType.Description : source.ParticipantType.Description;
            result.Address = _mediator.Send(new TryConvertDomainAddressToRavenAddress.Request(source.Address)).Result;
            result.AttorneyIds = source.Attorneys.OrderBy(x => x.Id).Select(x => x.Id).ToArray();

            result.OtherNames = source.OtherNames
                .OrderBy(x => x.Name).ThenBy(x => x.Id)
                .Select(x => _mediator.Send(new ConvertDomainAlternateNameToRavenBankruptcyParticipantAKA.Request(x)).Result)
                .Where(x => !string.IsNullOrEmpty(x.Name))
                .ToArray();
            result.DisplayOrderNumber = source.DisplayOrderNumber;
            if (!(source.ServiceType is null))
            {
                result.ServiceType = source.ServiceType.Key;
            }

            result.Inactive = source.Inactive;

            return result;
        }

        protected override RavenBankruptcyParticipant Handle(Request request)
        {
            return Convert(request.Participant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyParticipant>
        {
            public Request(Participant participant)
            {
                Participant = participant;
            }

            public Participant Participant { get; }
        }
    }
}