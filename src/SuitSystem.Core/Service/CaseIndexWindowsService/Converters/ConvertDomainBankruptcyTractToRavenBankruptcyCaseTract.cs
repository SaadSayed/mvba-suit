using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainBankruptcyTractToRavenBankruptcyCaseTract : RequestHandler<ConvertDomainBankruptcyTractToRavenBankruptcyCaseTract.Request, RavenBankruptcyCaseTract>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainBankruptcyTractToRavenBankruptcyCaseTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RavenBankruptcyCaseTract Convert(BankruptcyTract source)
        {
            var result = source.MapTo<RavenBankruptcyCaseTract>();
            result.TractId = source.Id;
            result.BankruptcyCaseId = source.BankruptcyCase.Id;
            result.AccountNumber = source.AccountNumber;

            result.LegalDescription = source.LegalDescription;
            result.DisplayOrderNumber = source.DisplayOrderNumber;
            result.Inactive = source.Inactive;
            result.SitusAddress = source.SitusAddress;
            result.AssessedName = source.AssessedName;

            result.AccountType = source.AccountType;
            result.PropertyAccounts = source.BankruptcyPropertyAccounts
                .OrderBy(x => x.AccountNumber).ThenBy(x => x.Id)
                .Select(x => _mediator.Send(new ConvertDomainBankruptcyPropertyAccountToRavenBankruptcyTractPropertyAccount.Request(x)).Result)
                .ToArray();
            result.BaseTax = result.PropertyAccounts.Sum(x => x.BaseTax);
            result.YearsDue = result.PropertyAccounts
                .SelectMany(x => x.BankruptcyTaxRecords)
                .Select(x => x.TaxYear)
                .Distinct()
                .OrderBy(x => x)
                .ToArray();
            result.ClaimYearsDue = result.PropertyAccounts
                .SelectMany(x => x.BankruptcyClaimTaxRecords)
                .Select(x => x.TaxYear)
                .OrderBy(x => x)
                .Distinct()
                .ToArray();
            return result;
        }

        protected override RavenBankruptcyCaseTract Handle(Request request)
        {
            return Convert(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyCaseTract>
        {
            public Request(BankruptcyTract tract)
            {
                Tract = tract;
            }

            public BankruptcyTract Tract { get; }
        }
    }
}