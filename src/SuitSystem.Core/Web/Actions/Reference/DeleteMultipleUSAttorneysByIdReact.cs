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
    public sealed class DeleteMultipleUSAttorneysByIdReact : RequestHandler<DeleteMultipleUSAttorneysByIdReact.Request, Alert>
    {
        public const string USAttorneysDeletedMessage = "U.S. attorneys were successfully deleted.";

        private readonly ISaveService _saveService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleUSAttorneysByIdReact(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert DeleteMultiple(IReadOnlyList<int> ids)
        {
            var notification = Notification.Empty;
            foreach (var id in ids)
            {
                var result = _saveService.Delete<USAttorney>(id);
                if (result.IsSuccess())
                {
                    continue;
                }

                return result;
            }

            var alert = notification.ToAlert(USAttorneysDeletedMessage);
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
                var federalAttorney = _mediator.GetUsAttorney(id); // checked
                ids.Add(federalAttorney.Id);
            }

            return DeleteMultiple(ids);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(USAttorney)), ValidationFieldLabel("US Attorney")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}