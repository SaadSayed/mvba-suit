using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteBankruptcyPropertyAccountTaxRecordReact : RequestHandler<DeleteBankruptcyPropertyAccountTaxRecordReact.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyPropertyAccountTaxRecordReact(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert DeleteTaxRecord(BankruptcyTaxRecord bankruptcyTaxRecord)
        {
            var bankruptcyPropertyAccount = bankruptcyTaxRecord.BankruptcyPropertyAccount;
            var notification = _saveService.Delete<BankruptcyTaxRecord>(bankruptcyTaxRecord.Id);
            if (notification.IsSuccess())
            {
                bankruptcyPropertyAccount.BankruptcyTaxRecords.Remove(bankruptcyTaxRecord);
                _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
            }
            return notification.BuildAlert<BankruptcyTaxRecord>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyTaxRecord = _mediator.GetBankruptcyTaxRecord(request.TaxRecordId); // checked

            return DeleteTaxRecord(bankruptcyTaxRecord);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string taxRecordId)
            {
                TaxRecordId = taxRecordId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTaxRecord))]
            public string TaxRecordId { get; set; }
        }
    }
}