using System;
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
using SuitSystem.Core.Web.Actions.Suit;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateSuitTractPropertyAccount : RequestHandler<PopulateSuitTractPropertyAccount.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public PopulateSuitTractPropertyAccount(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public Alert Populate(EnterprisePropertyAccount source, TractPropertyAccount tractPropertyAccount)
        {
            tractPropertyAccount.AccountNumber = source.AccountNumber;
            tractPropertyAccount.GeoNumber = source.GeoNumber;

            tractPropertyAccount.EnterprisePropertyAccountId = source.EnterprisePropertyAccountId;
            var (jurisdiction,jurisdictionAlert) = _mediator.TryGetJurisdictionOrAlert(source.JurisdictionKey);
            if (jurisdiction is null)
            {
                return jurisdictionAlert;
            }
            tractPropertyAccount.Jurisdiction = jurisdiction;
            tractPropertyAccount.AssessedName = source.OwnerName;
            tractPropertyAccount.LegalDescription = source.LegalDescription;
            tractPropertyAccount.AccountType = PropertyAccountType.GetFor(source.PropertyType).OrDefault();

            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            source.TaxRecords
                .Where(x => !(x.BaseTax == 0 && x.MaintenanceOperationsTax == 0 && x.InterestSinkingTax == 0) || PaidIndicatorType.GetFor(x.PaidIndicator) != PaidIndicatorType.Yes)
                .Select(x => _mediator.Send(new ConvertToSuitCaseTractTaxRecord.Request(x, subjurisdictionCache)).Result)
                .ForEach(tractPropertyAccount.TractTaxRecords.Add);

            var situsAddress = source.GetSitusAddress();
            if (!(situsAddress is null))
            {
                tractPropertyAccount.SitusAddress = situsAddress.MapTo<Address>(p => p.State);
                if (situsAddress.State.IsValidNamedConstantKey<State>("Situs state", out _))
                {
                    tractPropertyAccount.SitusAddress.State = State.GetFor(situsAddress.State);
                }
            }

            return Alert.Empty();
        }

        public Alert Populate(IHavePopulateSuitPropertyAccountFields source, TractPropertyAccount tractPropertyAccount)
        {
            if (!source.IsValid<TractPropertyAccount>(out var alert))
            {
                return alert;
            }
            var (jurisdiction, jurisdictionAlert) = _mediator.TryGetJurisdictionOrAlert(source.Jurisdiction.SelectedValue?.Key);
            if (jurisdiction is null)
            {
                return jurisdictionAlert;
            }
            tractPropertyAccount.AccountNumber = source.AccountNumber.Trim().EmptyToNull();
            tractPropertyAccount.GeoNumber = source.GeoNumber?.Trim().EmptyToNull();
            tractPropertyAccount.Jurisdiction = jurisdiction;
            tractPropertyAccount.AccountType = PropertyAccountType.GetFor(source.PropertyType.SelectedValue?.Key).OrDefault();

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            if (!(request.EnterprisePropertyAccount is null))
            {
                return Populate(request.EnterprisePropertyAccount, request.TractPropertyAccount);
            }

            return Populate(request.PropertyAccountModel, request.TractPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] EnterprisePropertyAccount enterprisePropertyAccount, [NotNull] TractPropertyAccount tractPropertyAccount)
            {
                EnterprisePropertyAccount = enterprisePropertyAccount;
                TractPropertyAccount = tractPropertyAccount;
            }

            public Request([NotNull] IHavePopulateSuitPropertyAccountFields propertyAccountModel, [NotNull] TractPropertyAccount tractPropertyAccount)
            {
                PropertyAccountModel = propertyAccountModel;
                TractPropertyAccount = tractPropertyAccount;
            }

            public IHavePopulateSuitPropertyAccountFields PropertyAccountModel { get; }
            public TractPropertyAccount TractPropertyAccount { get; }
            public EnterprisePropertyAccount EnterprisePropertyAccount { get; }
        }
    }
}