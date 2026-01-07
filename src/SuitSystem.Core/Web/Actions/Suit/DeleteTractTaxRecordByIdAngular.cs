using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteTractTaxRecordByIdAngular : RequestHandler<DeleteTractTaxRecordByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteTractTaxRecordByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(TractTaxRecord tractTaxRecord)
        {
            var propertyAccount = tractTaxRecord.TractPropertyAccount;
            var tract = propertyAccount.Tract;
            if (tract.Inactive || tract.Case.Inactive)
            {
                return Alert.Failure("Cannot save a tract tax record that has been dismissed.");
            }

            var notification = _saveService.Delete<TractTaxRecord>(tractTaxRecord.Id);
            if (notification.IsSuccess())
            {
                propertyAccount.TractTaxRecords.Remove(tractTaxRecord);
                _mediator.SaveToSqlServer(propertyAccount);
            }
            return notification.BuildAlert<TractTaxRecord>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tractTaxRecord = _mediator.GetTractTaxRecord(request.TaxRecordId); // checked

            return Delete(tractTaxRecord);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(TractTaxRecord))]
            public string TaxRecordId { get; set; } = "";
        }
    }
}