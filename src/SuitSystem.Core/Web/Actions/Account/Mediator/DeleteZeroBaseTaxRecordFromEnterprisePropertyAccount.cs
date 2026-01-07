using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class DeleteZeroBaseTaxRecordFromEnterprisePropertyAccount : RequestHandler<DeleteZeroBaseTaxRecordFromEnterprisePropertyAccount.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteZeroBaseTaxRecordFromEnterprisePropertyAccount(
            IRavenDbSaveService ravenDbSaveService,
            IMediator mediator)
        {
            _ravenDbSaveService = ravenDbSaveService;
            _mediator = mediator;
        }

        private Alert DeleteZeroBaseTaxRecord(List<PropertyAccountTaxRecordCreateUpdateModel> taxRecordModels, EnterprisePropertyAccount propertyAccount)
        {
            var currentDateTime = _mediator.CurrentDateTime();
            var currentUser = _mediator.CurrentUser();

            var jurisdiction = _mediator.GetJurisdiction(propertyAccount.JurisdictionKey);
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionCache.AddRange(jurisdiction.Subjurisdictions);

            foreach (var taxRecordModel in taxRecordModels.Where(x => x.IsNotTotal))
            {
                var taxYear = taxRecordModel.TaxYear.GetYear();
                var taxRecord = propertyAccount.TaxRecords.FirstOrDefault(x => x.SubjurisdictionKey == taxRecordModel.SubjurisdictionKey && x.TaxYear == taxYear);
                if (taxRecord is null)
                {
                    continue;
                }

                var baseTax = taxRecordModel.BaseTax.GetDecimal();
                if (baseTax != 0)
                {
                    continue;
                }

                var subjurisdiction = subjurisdictionCache.Get(taxRecord.SubjurisdictionKey);
                propertyAccount.History.Add(new PropertyAccountHistory
                {
                    CreateDate = currentDateTime,
                    EventDate = currentDateTime,
                    TypeCode = PropertyAccountHistoryType.GeneralHistory.Description,
                    User = currentUser.LoginName,
                    Description = "Deleted " + taxRecord.TaxYear + " " + subjurisdiction.ContractLongName + " tax record by setting the base tax to zero."
                });
                propertyAccount.TaxRecords.Remove(taxRecord);
            }

            _ravenDbSaveService.Save(propertyAccount);
            return Alert.Success("Deleted all zero base tax records successfully.");
        }

        protected override Alert Handle(Request request)
        {
            return DeleteZeroBaseTaxRecord(request.TaxRecordModels, request.PropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(List<PropertyAccountTaxRecordCreateUpdateModel> taxRecordModels, EnterprisePropertyAccount propertyAccount)
            {
                TaxRecordModels = taxRecordModels;
                PropertyAccount = propertyAccount;
            }

            public List<PropertyAccountTaxRecordCreateUpdateModel> TaxRecordModels { get; }
            public EnterprisePropertyAccount PropertyAccount { get; }
        }
    }
}