using System.Linq;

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
    public sealed class DeleteSuitCaseTractCoPlaintiffIdAngular : RequestHandler<DeleteSuitCaseTractCoPlaintiffIdAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        private readonly ISaveService _saveService;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteSuitCaseTractCoPlaintiffIdAngular(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert Delete(TractCoPlaintiff tractCoPlaintiff)
        {
            var tract = tractCoPlaintiff.Tract;

            if (!_mediator.CurrentUserPermissions().IsAdmin)
            {
                if (tract.Inactive || tract.Case.Inactive)
                {
                    return Alert.Failure("Cannot delete a tract co-plaintiff that has been dismissed.");
                }
            }

            if (tractCoPlaintiff.TractCoPlaintiffAmounts.Any())
            {
                return Alert.Failure("Cannot delete a tract co-plaintiff that has amounts.");
            }

            var notification = _saveService.Delete<TractCoPlaintiff>(tractCoPlaintiff.Id);
            if (notification.IsSuccess())
            {
                tract.TractCoPlaintiffs.Remove(tractCoPlaintiff);
                _mediator.SaveToSqlServer(tract);
            }

            return notification.BuildAlert<TractCoPlaintiff>(Operation.Delete);
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var tractCoPlaintiff = _mediator.GetTractCoPlaintiff(request.Id); // checked

            return Delete(tractCoPlaintiff);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(TractCoPlaintiff))]
            public string Id { get; set; } = "";
        }
    }
}