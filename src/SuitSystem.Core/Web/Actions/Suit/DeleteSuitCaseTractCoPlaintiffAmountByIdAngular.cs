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
    public sealed class DeleteSuitCaseTractCoPlaintiffAmountByIdAngular : RequestHandler<DeleteSuitCaseTractCoPlaintiffAmountByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSuitCaseTractCoPlaintiffAmountByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(TractCoPlaintiffAmount tractCoPlaintiffAmount)
        {
            var tractCoPlaintiff = tractCoPlaintiffAmount.TractCoPlaintiff;
            var tract = tractCoPlaintiff.Tract;
            if (tract.Inactive || tract.Case.Inactive)
            {
                return Alert.Failure("Cannot save a tract co-plaintiff amount that has been dismissed.");
            }

            var notification = _saveService.Delete<TractCoPlaintiffAmount>(tractCoPlaintiffAmount.Id);
            if (notification.IsSuccess())
            {
                tractCoPlaintiff.TractCoPlaintiffAmounts.Remove(tractCoPlaintiffAmount);
                _mediator.SaveToSqlServer(tract);
            }
            return notification.BuildAlert<TractCoPlaintiffAmount>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tractCoPlaintiffAmount = _mediator.GetTractCoPlaintiffAmount(request.Id); // checked

            return Delete(tractCoPlaintiffAmount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(TractCoPlaintiffAmount))]
            public string Id { get; set; } = "";
        }
    }
}