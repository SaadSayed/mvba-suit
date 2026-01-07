using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Xpertdoc.Extensions.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainDefendantToRavenSuitCaseDefendant : RequestHandler<ConvertDomainDefendantToRavenSuitCaseDefendant.Request, RavenSuitCaseDefendant>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainDefendantToRavenSuitCaseDefendant(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public RavenSuitCaseDefendant Convert(Defendant source)
        {
            var defendant = new RavenSuitCaseDefendant
            {
                DefendantId = source.Id,
                Inactive = source.Inactive,
                DefendantDescriptionWithCapacity = source.GetDescriptionWithCapacity().ToString(),
                CitationHistory = source.CitationHistory.OrderBy(x => x.CitationDate).ThenBy(x => x.Id).Select(x => _mediator.Send(new ConvertDomainCitationToRavenSuitDefendantCitation.Request(x)).Result).ToArray(),
                Alias = source.Alias,
                DisplayOrderNumber = source.DisplayOrderNumber,
                BusinessState = source.BusinessState,
                BusinessStatus = source.BusinessStatus,
                Capacity = source.Capacity,
                DefendantType = source.DefendantType,
                GivenName = source.GivenName,
                Information = source.Information,
                LienReference = source.LienReference,
                MailingAddress = _mediator.Send(new TryConvertDomainAddressWithCountryToRavenAddressWithCountry.Request(source.MailingAddress)).Result,
                MiddleName = source.MiddleName,
                Name = source.Name,
                NameSuffix = source.NameSuffix,
                Phone = _mediator.Send(new ConvertDomainPhoneToRavenPhone.Request(source.Phone)).Result,
                SecretaryOfStateType = source.SecretaryOfStateType,
                ServiceAddress = _mediator.Send(new TryConvertDomainAddressWithCountryAndCountyToRavenAddressWithCountryAndCounty.Request(source.ServiceAddress)).Result,
                ServiceParty = source.ServiceParty,
                ServicePartyType = source.ServicePartyType,
                ServiceType = source.ServiceType,
                SpecialInstructions = source.SpecialInstructions,
                Surname = source.Surname,
                ServiceEmail = source.ServiceEmail
            };
            if (!(source.Case is null))  // could be null when defendant is being deleted
            {
                defendant.SuitCaseId = source.Case.Id;
            }
            return defendant;
        }

        protected override RavenSuitCaseDefendant Handle(Request request)
        {
            return Convert(request.Defendant);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitCaseDefendant>
        {
            public Request(Defendant defendant)
            {
                Defendant = defendant;
            }

            public Defendant Defendant { get; }
        }
    }
}