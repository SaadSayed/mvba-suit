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
    public sealed class DeleteMultipleCommonBankruptcyTrusteesById : RequestHandler<DeleteMultipleCommonBankruptcyTrusteesById.Request, Alert>
    {
        private const string CommonBankruptcyTrusteesDeletedMessage = "Common Bankruptcy Trustees were successfully deleted.";
        private const string CommonBankruptcyTrusteeDeletedMessage = "Common Bankruptcy Trustee was successfully deleted.";

        private readonly ISaveService _saveService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleCommonBankruptcyTrusteesById(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert DeleteMultiple(ICollection<int> commonBankruptcyTrusteeIds)
        {
            var notification = Notification.Empty;
            foreach (var id in commonBankruptcyTrusteeIds)
            {
                var result = _saveService.Delete<CommonBankruptcyTrustee>(id);
                if (!result.IsSuccess())
                {
                    return result;
                }
            }

            var alert = notification.ToAlert(commonBankruptcyTrusteeIds.Count == 1 ? CommonBankruptcyTrusteeDeletedMessage : CommonBankruptcyTrusteesDeletedMessage);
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
                var commonBankruptcyTrustee = _mediator.GetCommonBankruptcyTrustee(id); // checked
                ids.Add(commonBankruptcyTrustee.Id);
            }
            return DeleteMultiple(ids);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CommonBankruptcyTrustee)), ValidationFieldLabel("Common Bankruptcy Trustee")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}