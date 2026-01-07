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
    public sealed class DeleteMultipleCommonServicePartiesByIdReact : RequestHandler<DeleteMultipleCommonServicePartiesByIdReact.Request, Alert>
    {
        private const string CommonServicePartiesDeletedMessage = "Common Service Parties were successfully deleted.";

        private readonly ISaveService _saveService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleCommonServicePartiesByIdReact(
            ISaveService saveService,
            IMediator mediator)
        {
            _saveService = saveService;
            _mediator = mediator;
        }

        private Alert DeleteMultiple(List<int> commonServicePartyIds)
        {
            var notification = Notification.Empty;
            foreach (var id in commonServicePartyIds)
            {
                var result = _saveService.Delete<CommonServiceParty>(id);
                if (!result.IsSuccess())
                {
                    return result;
                }
            }

            var alert = notification.ToAlert(CommonServicePartiesDeletedMessage);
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
                var commonServiceParty = _mediator.GetCommonServiceParty(id); // checked
                ids.Add(commonServiceParty.Id);
            }

            return DeleteMultiple(ids);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CommonServiceParty)), ValidationFieldLabel("Common Service Party")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}