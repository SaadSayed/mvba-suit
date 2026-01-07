using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteAllSuitCaseTractCoPlaintiffAmountsAngular : RequestHandler<DeleteAllSuitCaseTractCoPlaintiffAmountsAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteAllSuitCaseTractCoPlaintiffAmountsAngular(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert Delete(TractCoPlaintiff tractCoPlaintiff)
        {
            if (!tractCoPlaintiff.TractCoPlaintiffAmounts.Any())
            {
                return Alert.Failure("Tract co-plaintiff amounts do not exist in the system. They may have been deleted by another user.");
            }

            var tractCoPlaintiffAmounts = tractCoPlaintiff.TractCoPlaintiffAmounts.ToList();
            foreach (var tractCoPlaintiffAmount in tractCoPlaintiffAmounts)
            {
                _saveService.Delete<TractCoPlaintiffAmount>(tractCoPlaintiffAmount.Id);
                tractCoPlaintiff.TractCoPlaintiffAmounts.Remove(tractCoPlaintiffAmount);
            }

            var notification = _mediator.SaveToSqlServer(tractCoPlaintiff);
            return notification.ToAlert("Tract co-plaintiff amounts were successfully deleted.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tractCoPlaintiff = _mediator.GetTractCoPlaintiff(request.TractCoPlaintiffId); // checked

            return Delete(tractCoPlaintiff);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(TractCoPlaintiff))]
            public string TractCoPlaintiffId { get; set; } = "";
        }
    }
}