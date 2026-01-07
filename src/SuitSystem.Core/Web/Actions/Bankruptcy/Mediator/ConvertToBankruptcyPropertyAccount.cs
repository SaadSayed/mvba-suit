using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToBankruptcyPropertyAccount : RequestHandler<ConvertToBankruptcyPropertyAccount.Request, BankruptcyPropertyAccount>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToBankruptcyPropertyAccount(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private BankruptcyPropertyAccount Convert(EnterprisePropertyAccount source)
        {
            var bankruptcyPropertyAccount = source.MapTo<BankruptcyPropertyAccount>(p => p.Id);
            bankruptcyPropertyAccount.EnterprisePropertyAccountId = source.EnterprisePropertyAccountId;
            bankruptcyPropertyAccount.Jurisdiction = _mediator.GetJurisdiction(source.JurisdictionKey);
            bankruptcyPropertyAccount.AssessedName = source.OwnerName;
            bankruptcyPropertyAccount.LegalDescription = source.LegalDescription;
            var situsAddress = source.GetSitusAddress();
            if (!(situsAddress is null))
            {
                bankruptcyPropertyAccount.SitusAddress = situsAddress.MapTo<Address>(p => p.State);
                // ReSharper disable once PossibleNullReferenceException
                bankruptcyPropertyAccount.SitusAddress.State = State.GetFor(situsAddress.State);
            }

            bankruptcyPropertyAccount.AccountType = PropertyAccountType.GetFor(source.PropertyType).OrDefault();
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            source.TaxRecords
                .Where(x => !(x.BaseTax == 0 && x.MaintenanceOperationsTax == 0 && x.InterestSinkingTax == 0) || PaidIndicatorType.GetFor(x.PaidIndicator) != PaidIndicatorType.Yes)
                .Select(x => _mediator.Send(new ConvertToBankruptcyTaxRecord.Request(x, subjurisdictionCache)).Result)
                .ForEach(bankruptcyPropertyAccount.BankruptcyTaxRecords.Add);
            return bankruptcyPropertyAccount;
        }

        protected override BankruptcyPropertyAccount Handle(Request request)
        {
            return Convert(request.EnterprisePropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<BankruptcyPropertyAccount>
        {
            public Request([NotNull] EnterprisePropertyAccount enterprisePropertyAccount)
            {
                EnterprisePropertyAccount = enterprisePropertyAccount;
            }

            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
        }
    }
}