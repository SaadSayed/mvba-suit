using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteAllTractPropertyAccountForTaxYearAngular : RequestHandler<DeleteAllTractPropertyAccountForTaxYearAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteAllTractPropertyAccountForTaxYearAngular(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert Delete(TractPropertyAccount tractPropertyAccount, int taxYear)
        {
            if (!tractPropertyAccount.TractTaxRecords.Any())
            {
                return Alert.Failure($"Tax Records for year {taxYear} do not exist in the system. They may have been deleted by another user.");
            }

            var tractTaxRecordsToRemove = tractPropertyAccount.TractTaxRecords.Where(x => x.TaxYear == taxYear).ToList();
            foreach (var tractTaxRecord in tractTaxRecordsToRemove)
            {
                _saveService.Delete<TractTaxRecord>(tractTaxRecord.Id);
                tractPropertyAccount.TractTaxRecords.Remove(tractTaxRecord);
            }

            var notification = _mediator.SaveToSqlServer(tractPropertyAccount);
            return notification.ToAlert($"Tract Tax Records for Tax Year {taxYear} successfully deleted.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tractPropertyAccount = _mediator.GetTractPropertyAccount(request.PropertyAccountId); // checked
            var taxYear = request.TaxYear.GetYear(); // checked

            return Delete(tractPropertyAccount, taxYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string TaxYear { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(TractPropertyAccount))]
            public string PropertyAccountId { get; set; } = "";
        }
    }
}