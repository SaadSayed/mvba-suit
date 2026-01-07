using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using MvbaMapper;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainBankruptcyPropertyAccountToRavenBankruptcyTractPropertyAccount : RequestHandler<ConvertDomainBankruptcyPropertyAccountToRavenBankruptcyTractPropertyAccount.Request, RavenBankruptcyTractPropertyAccount>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainBankruptcyPropertyAccountToRavenBankruptcyTractPropertyAccount(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private RavenBankruptcyTractPropertyAccount Convert(BankruptcyPropertyAccount source)
        {
            var result = source.MapTo<RavenBankruptcyTractPropertyAccount>();
            result.PropertyAccountId = source.Id;
            result.AccountNumber = source.AccountNumber;
            result.Inactive = source.Inactive;
            result.AssessedName = source.AssessedName;
            result.LegalDescription = source.LegalDescription;
            result.EnterprisePropertyAccountId = source.EnterprisePropertyAccountId;
            result.AccountType = source.AccountType.OrDefault().Key;
            result.SitusAddress = _mediator.Send(new TryConvertDomainAddressToRavenAddress.Request(source.SitusAddress)).Result;
            result.BankruptcyTaxRecords = source.BankruptcyTaxRecords
                .OrderBy(x => x.Subjurisdiction.Key).ThenBy(x => x.TaxYear).ThenBy(x => x.Id)
                .Select(x => _mediator.Send(new ConvertDomainBankruptcyTaxRecordToRavenBankruptcyTaxRecord.Request(x)).Result)
                .ToArray();
            result.BankruptcyClaimTaxRecords = source.BankruptcyClaimTaxRecords
                .OrderBy(x => x.Subjurisdiction.Key).ThenBy(x => x.TaxYear).ThenBy(x => x.Id)
                .Select(x => _mediator.Send(new ConvertDomainBankruptcyClaimTaxRecordToRavenBankruptcyTaxRecord.Request(x)).Result)
                .ToArray();
            result.BaseTax = result.BankruptcyTaxRecords.Sum(x => x.BaseTax);
            result.LinkedClaimIds = source.BankruptcyClaims.Select(x => x.Id).ToArray();
            result.JurisdictionKey = source.Jurisdiction.Key;
            return result;
        }

        protected override RavenBankruptcyTractPropertyAccount Handle(Request request)
        {
            return Convert(request.PropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenBankruptcyTractPropertyAccount>
        {
            public Request(BankruptcyPropertyAccount propertyAccount)
            {
                PropertyAccount = propertyAccount;
            }

            public BankruptcyPropertyAccount PropertyAccount { get; }
        }
    }
}