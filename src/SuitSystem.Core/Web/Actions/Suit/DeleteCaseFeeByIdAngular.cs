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
    public sealed class DeleteCaseFeeByIdAngular : RequestHandler<DeleteCaseFeeByIdAngular.Request, Alert>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteCaseFeeByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(CaseFee caseFee)
        {
            var @case = caseFee.Case;
            var notification = _saveService.Delete<CaseFee>(caseFee.Id);
            @case.CaseFees.Remove(caseFee);
            if (notification.IsSuccess())
            {
                _mediator.SaveToSqlServer(@case);
            }
            return notification.BuildAlert<CaseFee>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var caseFee = _mediator.GetCaseFee(request.Id); // checked

            return Delete(caseFee);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(CaseFee))]
            public string Id { get; set; } = "";
        }
    }
}