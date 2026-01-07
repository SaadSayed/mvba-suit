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
    public sealed class DeleteSuitCaseTractCoPlaintiffAmountForYearAngular : RequestHandler<DeleteSuitCaseTractCoPlaintiffAmountForYearAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSuitCaseTractCoPlaintiffAmountForYearAngular(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert Delete(TractCoPlaintiff tractCoPlaintiff, int requestTaxYear)
        {
            if (!tractCoPlaintiff.TractCoPlaintiffAmounts.Any())
            {
                return Alert.Failure($"Co-plaintiff amounts for year {requestTaxYear} doesn't exist in the system. They may have been deleted by another user.");
            }

            var tractCoPlaintiffAmounts = tractCoPlaintiff.TractCoPlaintiffAmounts.Where(x => x.Year == requestTaxYear).ToList();
            foreach (var tractCoPlaintiffAmount in tractCoPlaintiffAmounts)
            {
                _saveService.Delete<TractCoPlaintiffAmount>(tractCoPlaintiffAmount.Id);
                tractCoPlaintiff.TractCoPlaintiffAmounts.Remove(tractCoPlaintiffAmount);
            }

            var notification = _mediator.SaveToSqlServer(tractCoPlaintiff);
            return notification.ToAlert($"Tract co-plaintiff amounts for year {requestTaxYear} were successfully deleted.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tractCoPlaintiff = _mediator.GetTractCoPlaintiff(request.TractCoPlaintiffId); // checked
            var taxYear = request.Year.GetYear(); // checked

            return Delete(tractCoPlaintiff, taxYear);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
            public string Year { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(TractCoPlaintiff))]
            public string TractCoPlaintiffId { get; set; } = "";
        }
    }
}