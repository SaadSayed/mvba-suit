using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteMultipleCommonCoPlaintiffsById : RequestHandler<DeleteMultipleCommonCoPlaintiffsById.Request, Alert>
    {
        private const string CoPlaintiffsDeletedMessage = "Co-Plaintiffs were successfully deleted.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleCommonCoPlaintiffsById(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert DeleteMultiple(IList<int> commonCoPlaintiffIds)
        {
            var notification = Notification.Empty;
            foreach (var coPlaintiffId in commonCoPlaintiffIds)
            {
                var result = _mediator.Send(new DeleteCommonCoPlaintiffById.Request(coPlaintiffId.ToString())).Result;
                if (!result.IsSuccess())
                {
                    notification.Add(Notification.ErrorFor(result.Text));
                    break;
                }
            }

            var alert = notification.ToAlert(CoPlaintiffsDeletedMessage);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var ids = new List<int>();
            foreach (var coPlaintiffId in request.ItemIds)
            {
                var commonCoPlaintiff = _mediator.GetCommonCoPlaintiff(coPlaintiffId); // checked
                ids.Add(commonCoPlaintiff.Id);
            }
            return DeleteMultiple(ids);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CommonCoPlaintiff)), ValidationFieldLabel("Common Co-Plaintiff")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}