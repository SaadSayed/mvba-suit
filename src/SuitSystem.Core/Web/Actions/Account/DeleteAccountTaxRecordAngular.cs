using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class DeleteAccountTaxRecordAngular : RequestHandler<DeleteAccountTaxRecordAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteAccountTaxRecordAngular(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert DeleteTaxRecord(string enterprisePropertyAccountId, string subjurisdictionKey, string taxYearStr)
        {
            var taxYear = taxYearStr.GetYear(); // checked in Handle()
            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(enterprisePropertyAccountId); // checked in Handle()

            // ReSharper disable once PossibleNullReferenceException
            var taxRecord = enterprisePropertyAccount.TaxRecords.SingleOrDefault(x => x.TaxYear == taxYear && x.SubjurisdictionKey == subjurisdictionKey);
            if (taxRecord is null)
            {
                return Alert.Failure("Matching taxes were not found. It may have already been deleted.");
            }

            enterprisePropertyAccount.TaxRecords.Remove(taxRecord);

            var currentDateTime = _mediator.CurrentDateTime();
            var currentUser = _mediator.CurrentUser();
            var jurisdiction = _mediator.GetJurisdiction(enterprisePropertyAccount.JurisdictionKey);
            var subjurisdictionMatchesJurisdiction = jurisdiction.Subjurisdictions.Any(x => x.Key == taxRecord.SubjurisdictionKey);
            if (!subjurisdictionMatchesJurisdiction)
            {
                return Alert.Failure("Subjurisdiction "+subjurisdictionKey+" does not belong to jurisdiction "+jurisdiction.Key+" associated with account "+enterprisePropertyAccountId);
            }

            var subjurisdiction = _mediator.GetSubjurisdiction(subjurisdictionKey);
            enterprisePropertyAccount.History.Add(new PropertyAccountHistory
            {
                CreateDate = currentDateTime,
                EventDate = currentDateTime,
                TypeCode = PropertyAccountHistoryType.GeneralHistory.Description,
                User = currentUser.LoginName,
                Description = "Deleted " + taxRecord.TaxYear + " " + subjurisdiction.ContractLongName + " tax record."
            });
            _ravenDbSaveService.Save(enterprisePropertyAccount);
            return Alert.Success("Deleted the tax record successfully.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return DeleteTaxRecord(request.EnterprisePropertyAccountId, request.SubjurisdictionKey, request.TaxYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(Subjurisdiction), FieldValidationType.DomainTypeKey)]
            public string SubjurisdictionKey { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string TaxYear { get; set; } = "";
        }
    }
}