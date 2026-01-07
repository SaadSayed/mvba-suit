using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;

namespace SuitSystem.Core.Service.CaseIndexWindowsService.Converters
{
    [UsedImplicitly]
    public sealed class ConvertDomainTractPropertyAccountToRavenSuitTractPropertyAccount : RequestHandler<ConvertDomainTractPropertyAccountToRavenSuitTractPropertyAccount.Request, RavenSuitTractPropertyAccount>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertDomainTractPropertyAccountToRavenSuitTractPropertyAccount(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public RavenSuitTractPropertyAccount Convert(TractPropertyAccount source)
        {
            var taxRecords = source.TractTaxRecords
                .OrderBy(x => x.TaxYear)
                .ThenBy(x => x.Subjurisdiction.DisplayOrderNumber)
                .Select(x => _mediator.Send(new ConvertDomainTractTaxRecordToRavenSuitTractTaxRecord.Request(x)).Result).ToArray();

            var judgmentTaxRecords = source.JudgmentTaxRecords
                .OrderBy(x => x.DisplayOrderNumber)
                .ThenBy(x => x.TaxYear)
                .Select(x => _mediator.Send(new ConvertDomainJudgmentTaxRecordToRavenSuitJudgmentTaxRecord.Request(x)).Result).ToArray();

            var ravenSuitTractPropertyAccount = new RavenSuitTractPropertyAccount();
            ravenSuitTractPropertyAccount.PropertyAccountId = source.Id;
            ravenSuitTractPropertyAccount.JurisdictionKey = source.Jurisdiction.Key;
            ravenSuitTractPropertyAccount.AccountNumber = source.AccountNumber;
            ravenSuitTractPropertyAccount.AssessedName = source.AssessedName;
            ravenSuitTractPropertyAccount.AccountType = source.AccountType;
            ravenSuitTractPropertyAccount.DeedReference = source.DeedReference;
            ravenSuitTractPropertyAccount.LegalDescription = source.LegalDescription;
            ravenSuitTractPropertyAccount.GeoNumber = source.GeoNumber;
            ravenSuitTractPropertyAccount.Inactive = source.Inactive;
            ravenSuitTractPropertyAccount.SitusAddress = _mediator.Send(new TryConvertDomainAddressToRavenAddress.Request(source.SitusAddress)).Result;
            ravenSuitTractPropertyAccount.TaxRecords = taxRecords;
            ravenSuitTractPropertyAccount.BaseTax = taxRecords.Sum(x => x.BaseTax);
            ravenSuitTractPropertyAccount.JudgmentTotalDue = judgmentTaxRecords.Sum(x => x.TotalDue);
            ravenSuitTractPropertyAccount.JudgmentTaxRecords = judgmentTaxRecords;
            ravenSuitTractPropertyAccount.EnterprisePropertyAccountId = source.EnterprisePropertyAccountId;

            return ravenSuitTractPropertyAccount;
        }

        protected override RavenSuitTractPropertyAccount Handle(Request request)
        {
            return Convert(request.TractPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<RavenSuitTractPropertyAccount>
        {
            public Request(TractPropertyAccount tractPropertyAccount)
            {
                TractPropertyAccount = tractPropertyAccount;
            }

            public TractPropertyAccount TractPropertyAccount { get; }
        }
    }
}