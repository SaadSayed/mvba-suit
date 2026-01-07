using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteMultipleCommonDefendantsByIdReact : RequestHandler<DeleteMultipleCommonDefendantsByIdReact.Request, Alert>
    {
        // ReSharper disable once MemberCanBePrivate.Global
        public const string CommonDefendantsDeletedMessage = "Common Bankruptcy Defendant(s) were successfully deleted.";

        private readonly ISaveService _saveService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleCommonDefendantsByIdReact(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert DeleteCommonDefendants(List<int> commonDefendantIds)
        {
            var notification = Notification.Empty;
            foreach (var commonDefendantId in commonDefendantIds)
            {
                var result = _saveService.Delete<CommonDefendant>(commonDefendantId);
                if (!result.IsSuccess())
                {
                    return result;
                }
            }

            var alert = notification.ToAlert(CommonDefendantsDeletedMessage);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var ids = new List<int>();
            foreach (var id in request.ItemIds)
            {
                var commonDefendant = _mediator.GetCommonDefendant(id); // checked
                ids.Add(commonDefendant.Id);
            }

            return DeleteCommonDefendants(ids);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CommonDefendant)), ValidationFieldLabel("Common Defendant")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}