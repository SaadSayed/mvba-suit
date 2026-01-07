using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearReact : RequestHandler<DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearReact.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyPropertyAccountTaxRecordsForTaxYearReact(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert DeleteForTaxYear(BankruptcyPropertyAccount bankruptcyPropertyAccount, int taxYear)
        {
            if (!bankruptcyPropertyAccount.BankruptcyTaxRecords.Any())
            {
                return Alert.Failure($"Tax Records for year {taxYear} may have been deleted by another user.");
            }
            
            var bankruptcyTaxRecordsToRemove = bankruptcyPropertyAccount.BankruptcyTaxRecords.Where(x => x.TaxYear == taxYear).ToList();
            foreach (var bankruptcyTaxRecord in bankruptcyTaxRecordsToRemove)
            {
                _saveService.Delete<BankruptcyTaxRecord>(bankruptcyTaxRecord.Id);
                bankruptcyPropertyAccount.BankruptcyTaxRecords.Remove(bankruptcyTaxRecord);
            }

            var notification = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
            return notification.ToAlert($"Bankruptcy Tax Records for Tax Year {taxYear} successfully deleted.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(request.PropertyAccountId); // checked
            var taxYear = request.TaxYear.GetYear(); // checked

            return DeleteForTaxYear(bankruptcyPropertyAccount, taxYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string PropertyAccountId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string TaxYear { get; set; } = "";
        }
    }
}