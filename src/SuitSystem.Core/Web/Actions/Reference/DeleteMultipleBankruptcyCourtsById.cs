using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteMultipleBankruptcyCourtsById : RequestHandler<DeleteMultipleBankruptcyCourtsById.Request, Alert>
    {
        private const string BankruptcyCourtsDeletedMessage = "Bankruptcy Court(s) were successfully deleted.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleBankruptcyCourtsById(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert DeleteMultiple(IList<BankruptcyCourt> bankruptcyCourts)
        {

            var notification = Notification.Empty;
            foreach (var bankruptcyCourt in bankruptcyCourts)
            {
                bankruptcyCourt.Inactive = true;
                var result = _mediator.SaveToSqlServer(bankruptcyCourt);
                if (!result.IsSuccess())
                {
                    notification.Add(result.ToNotification());
                    break;
                }
            }

            var alert = notification.ToAlert(BankruptcyCourtsDeletedMessage);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var bankruptcyCourts = new List<BankruptcyCourt>();
            foreach (var id in request.ItemIds)
            {
                var bankruptcyCourt = _mediator.GetBankruptcyCourt(id); // checked
                bankruptcyCourts.Add(bankruptcyCourt);
            }

            return DeleteMultiple(bankruptcyCourts);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(BankruptcyCourt)), ValidationFieldLabel("Bankruptcy Court")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}