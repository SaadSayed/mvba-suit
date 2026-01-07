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
    public sealed class DeleteMultipleCommonBankruptcyAttorneysById : RequestHandler<DeleteMultipleCommonBankruptcyAttorneysById.Request, Alert>
    {
        private const string CommonBankruptcyAttorneysDeletedMessage = "Common Bankruptcy Attorney(s) were successfully deleted.";

        private readonly ISaveService _saveService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleCommonBankruptcyAttorneysById(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert DeleteMultiple(List<int> ids)
        {
            var notification = Notification.Empty;
            foreach (var commonBankruptcyAttorneyId in ids)
            {
                var result = _saveService.Delete<CommonBankruptcyAttorney>(commonBankruptcyAttorneyId);
                if (!result.IsSuccess())
                {
                    return result;
                }
            }

            var alert = notification.ToAlert(CommonBankruptcyAttorneysDeletedMessage);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var attorneyIds = new List<int>();
            foreach (var id in request.ItemIds)
            {
                var attorney = _mediator.GetCommonBankruptcyAttorney(id); // checked
                attorneyIds.Add(attorney.Id);
            }

            return DeleteMultiple(attorneyIds);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CommonBankruptcyAttorney)), ValidationFieldLabel("Common Bankruptcy Attorney")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}