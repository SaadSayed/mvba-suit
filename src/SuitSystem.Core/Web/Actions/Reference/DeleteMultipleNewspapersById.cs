using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class DeleteMultipleNewspapersById : RequestHandler<DeleteMultipleNewspapersById.Request, Alert>
    {
        private const string NewspapersDeletedMessage = "Newspapers were successfully deleted.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleNewspapersById(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert DeleteMultiple(IList<int> newspaperIds)
        {
            var alert = Alert.Empty();
            foreach (var newspaperId in newspaperIds)
            {
                var result = _mediator.Send(new MarkNewspaperInactive.Request(newspaperId)).Result;
                if (!result.IsSuccess())
                {
                    alert = result;
                    break;
                }
            }

            alert = alert.ToAlert(NewspapersDeletedMessage);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var newspaperIds = new List<int>();
            foreach (var newspaperId in request.ItemIds)
            {
                var newspaper = _mediator.GetNewspaper(newspaperId); // checked
                newspaperIds.Add(newspaper.Id);
            }
            return DeleteMultiple(newspaperIds);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>, IHaveListOfIds
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(Newspaper)), ValidationFieldLabel("Newspaper")]
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}