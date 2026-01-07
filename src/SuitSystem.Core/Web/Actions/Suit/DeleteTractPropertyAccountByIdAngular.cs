using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Web.Actions.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class DeleteTractPropertyAccountByIdAngular : RequestHandler<DeleteTractPropertyAccountByIdAngular.Request, Alert>
    {
        private const string CannotDeletePropertyAccountBecauseStatisticsHaveBeenGeneratedForThisCaseMessage = "Cannot delete this property account because Statistics have been generated for this case.";
        public const string CannotDeletePropertyAccountBecauseTheCaseHasBeenFiledMessage = "Cannot delete this property account because the case has been filed.";
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteTractPropertyAccountByIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(TractPropertyAccount tractPropertyAccount)
        {
            var tract = tractPropertyAccount.Tract;

            if (!_mediator.CurrentUserPermissions().IsAdmin)
            {
                if (tract.Inactive || tract.Case.Inactive)
                {
                    return Alert.Failure("Cannot delete a tract property account that has been dismissed.");
                }

                if (!_mediator.Send(new GetSuitCaseCanBeDeleted.Request(tract.Case)).Result)
                {
                    if (tract.Case.FileDate.HasValue)
                    {
                        return Alert.Failure(CannotDeletePropertyAccountBecauseTheCaseHasBeenFiledMessage);
                    }

                    return Alert.Failure(CannotDeletePropertyAccountBecauseStatisticsHaveBeenGeneratedForThisCaseMessage);
                }
            }

            var notification = _saveService.Delete<TractPropertyAccount>(tractPropertyAccount.Id);
            if (notification.IsSuccess())
            {
                tract.TractPropertyAccounts.Remove(tractPropertyAccount);
                _mediator.SaveToSqlServer(tract);
            }

            return notification.BuildAlert<TractPropertyAccount>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tractPropertyAccount = _mediator.GetTractPropertyAccount(request.Id); // checked

            return Delete(tractPropertyAccount);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(TractPropertyAccount))]
            public string Id { get; set; } = "";
        }
    }
}