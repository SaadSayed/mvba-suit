using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class DeleteAllBankruptcyPropertyAccountTaxRecordsReact : RequestHandler<DeleteAllBankruptcyPropertyAccountTaxRecordsReact.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteAllBankruptcyPropertyAccountTaxRecordsReact(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert DeleteAll(BankruptcyPropertyAccount bankruptcyPropertyAccount)
        {
            if (!bankruptcyPropertyAccount.BankruptcyTaxRecords.Any())
            {
                return Alert.Failure("Tax Records may have been deleted by another user.");
            }

            var bankruptcyTaxRecordsToRemove = bankruptcyPropertyAccount.BankruptcyTaxRecords.ToList();
            foreach (var bankruptcyTaxRecord in bankruptcyTaxRecordsToRemove)
            {
                _saveService.Delete<BankruptcyTaxRecord>(bankruptcyTaxRecord.Id);
                bankruptcyPropertyAccount.BankruptcyTaxRecords.Remove(bankruptcyTaxRecord);
            }

            var notification = _mediator.SaveToSqlServer(bankruptcyPropertyAccount);
            return notification.ToAlert("Bankruptcy Tax Records successfully deleted.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyPropertyAccount = _mediator.GetBankruptcyPropertyAccount(request.PropertyAccountId); // checked

            return DeleteAll(bankruptcyPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<Alert>
        {
            public Request([NotNull] string propertyAccountId)
            {
                PropertyAccountId = propertyAccountId;
            }

            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyPropertyAccount))]
            public string PropertyAccountId { get; set; } = "";
        }
    }
}