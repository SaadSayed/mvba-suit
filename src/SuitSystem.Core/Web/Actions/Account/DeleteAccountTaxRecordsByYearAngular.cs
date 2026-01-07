using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Account
{
    [UsedImplicitly]
    public sealed class DeleteAccountTaxRecordsByYearAngular : RequestHandler<DeleteAccountTaxRecordsByYearAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly IRavenDbSaveService _ravenDbSaveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteAccountTaxRecordsByYearAngular(
            IMediator mediator,
            IRavenDbSaveService ravenDbSaveService)
        {
            _mediator = mediator;
            _ravenDbSaveService = ravenDbSaveService;
        }

        private Alert DeleteTaxesForYear(string enterprisePropertyAccountId, string taxYearStr)
        {
            var enterprisePropertyAccount = _mediator.TryGetEnterprisePropertyAccount(enterprisePropertyAccountId); // checked in Handle()
            var taxYear = taxYearStr.GetYear(); // checked in Handle()

            // ReSharper disable once PossibleNullReferenceException
            enterprisePropertyAccount.TaxRecords = enterprisePropertyAccount.TaxRecords.Where(x => x.TaxYear != taxYear).ToList(); // dropping them from the list here

            var currentDateTime = _mediator.CurrentDateTime();
            var currentUser = _mediator.CurrentUser();
            enterprisePropertyAccount.History.Add(new PropertyAccountHistory
            {
                CreateDate = currentDateTime,
                EventDate = currentDateTime,
                TypeCode = PropertyAccountHistoryType.GeneralHistory.Description,
                User = currentUser.LoginName,
                Description = "Deleted all " + taxYear + " tax records."
            });

            _ravenDbSaveService.Save(enterprisePropertyAccount);

            return Alert.Success("Deleted taxes for year " + taxYear);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return DeleteTaxesForYear(request.EnterprisePropertyAccountId, request.TaxYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.EnterprisePropertyAccount)]
            public string EnterprisePropertyAccountId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string TaxYear { get; set; } = "";
        }
    }
}