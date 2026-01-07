using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainTractToRavenSuitCaseTract : RequestHandler<ConvertDomainTractToRavenSuitCaseTract.Request, RavenSuitCaseTract>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainTractToRavenSuitCaseTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RavenSuitCaseTract Convert(Tract source)
        {
            var propertyAccounts = TractPropertyAccountFilter.All.GetFrom(source)
                .Select(x => _mediator.Send(new ConvertDomainTractPropertyAccountToRavenSuitTractPropertyAccount.Request(x)).Result)
                .ToArray();
            var coPlaintiffs = source.TractCoPlaintiffs.Select(x => _mediator.Send(new ConvertDomainTractCoPlaintiffToRavenSuitTractCoPlaintiff.Request(x)).Result).ToArray();
            var result = new RavenSuitCaseTract
            {
                TractId = source.Id,
                SuitCaseId = source.Case.Id,
                NonMvbaClients = source.NonMvbaClients.OrderBy(x => x.Id).Select(x => _mediator.Send(new ConvertDomainNonMvbaClientToMessageNonMvbaClient.Request(x)).Result).ToArray(),
                DefendantIds = !source.Inactive ? source.Defendants.OrderBy(x => x.Id).Select(x => x.Id).ToArray() : Array.Empty<int>(),
                AccountNumber = source.AccountNumber,
                AssessedName = source.AssessedName,
                LegalDescription = source.LegalDescription,
                SitusAddress = source.SitusAddress,
                AccountType = source.AccountType,
                DeedReference = source.DeedReference,
                DisplayOrderNumber = source.DisplayOrderNumber,
                Inactive = source.Inactive,
                MarketValue = source.MarketValue,
                MobileHomeLienType = source.MobileHomeLienType,
                MobileHomeNumber = source.MobileHomeNumber,
                BaseTax = propertyAccounts.Sum(x => x.BaseTax),
                JudgmentTotalDue = propertyAccounts.Sum(x => x.JudgmentTotalDue),
                PropertyAccounts = propertyAccounts,
                CoPlaintiffs = coPlaintiffs
            };
            return result;
        }

        protected override RavenSuitCaseTract Handle(Request request)
        {
            return Convert(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitCaseTract>
        {
            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
        }
    }
}