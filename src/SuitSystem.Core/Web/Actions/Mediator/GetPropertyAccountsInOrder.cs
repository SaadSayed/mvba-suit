using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetPropertyAccountsInOrder : RequestHandler<GetPropertyAccountsInOrder.Request, IEnumerable<PropertyAccount>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetPropertyAccountsInOrder(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<PropertyAccount> Get(IList<string> enterprisePropertyAccountIds)
        {
            return _mediator.GetEnterprisePropertyAccountsInOrder(enterprisePropertyAccountIds).Select(Convert);
        }

        private static PropertyAccount Convert(EnterprisePropertyAccount enterprisePropertyAccount)
        {
            var jurisdiction = IoCUtility.GetInstance<IMediator>().GetJurisdiction(enterprisePropertyAccount.JurisdictionKey);
            var propertyAccount = new PropertyAccount
            {
                AccountNumber = enterprisePropertyAccount.AccountNumber,
                MvbaBankruptcyCaseNumber = enterprisePropertyAccount.MvbaBankruptcyCaseNumber,
                ClientBankruptcyCaseNumber = enterprisePropertyAccount.ClientBankruptcyCaseNumber,
                PrimaryDataLoad = enterprisePropertyAccount.LastUpdatedByClient is null || !jurisdiction.HasDataloadKey
                    ? null
                    : new Common.Messaging.SuitSystem.Messages.DataLoad
                    {
                        FileDate = enterprisePropertyAccount.LastUpdatedByClient.Value,
                        DataLoadFileName = jurisdiction.DataLoadFileName,
                        DataloadKey = jurisdiction.DataLoadKey
                    },
                GeoNumber = enterprisePropertyAccount.GeoNumber,
                MvbaJudgmentDate = enterprisePropertyAccount.MvbaJudgmentDate,
                ClientJudgmentDate = enterprisePropertyAccount.ClientJudgmentDate,
                JurisdictionKey = enterprisePropertyAccount.JurisdictionKey,
                LegalDescription = enterprisePropertyAccount.LegalDescription,
                LegalInfo = enterprisePropertyAccount.LegalInfo,
                PropertyType = enterprisePropertyAccount.PropertyType,
                MvbaSuitCauseNumber = enterprisePropertyAccount.MvbaSuitCauseNumber,
                ClientSuitCauseNumber = enterprisePropertyAccount.ClientSuitCauseNumber,
                MvbaOwner = enterprisePropertyAccount.MvbaOwner,
                TaxRollOwner = enterprisePropertyAccount.TaxRollOwner,
                ClientSitusAddress = enterprisePropertyAccount.ClientSitusAddress,
                MvbaSitusAddress = enterprisePropertyAccount.MvbaSitusAddress,
                History = enterprisePropertyAccount.History,
                Holds = enterprisePropertyAccount.Holds,
                TaxRecords = enterprisePropertyAccount.TaxRecords
            };
            return propertyAccount;
        }

        protected override IEnumerable<PropertyAccount> Handle(Request request)
        {
            return Get(request.EnterprisePropertyAccountIds);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<PropertyAccount>>
        {
            public Request(IList<string> enterprisePropertyAccountIds)
            {
                EnterprisePropertyAccountIds = enterprisePropertyAccountIds;
            }

            public IList<string> EnterprisePropertyAccountIds { get; }
        }
    }
}