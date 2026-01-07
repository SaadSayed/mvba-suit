using System.Linq;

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
    public sealed class DeleteBankruptcyTractByIdAngular : RequestHandler<DeleteBankruptcyTractByIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;
        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteBankruptcyTractByIdAngular(
            IMediator mediator,
            ISaveService saveService)
        {
            _mediator = mediator;
            _saveService = saveService;
        }

        private Alert Delete(BankruptcyTract bankruptcyTract)
        {
            if (bankruptcyTract.BankruptcyPropertyAccounts.SelectMany(x => x.BankruptcyClaims).Any())
            {
                return Alert.Failure("Cannot delete the tract as claims have been generated for this tract.");
            }

            var @case = bankruptcyTract.BankruptcyCase;

            var notification = _saveService.Delete<BankruptcyTract>(bankruptcyTract.Id);
            @case.BankruptcyTracts.Remove(bankruptcyTract);
            if (notification.IsSuccess())
            {
                _mediator.SaveToSqlServer(@case);
            }
            return notification.BuildAlert<BankruptcyTract>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyTract = _mediator.GetBankruptcyTract(request.Id); // checked

            return Delete(bankruptcyTract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTract))]
            public string Id { get; set; } = "";
        }
    }
}