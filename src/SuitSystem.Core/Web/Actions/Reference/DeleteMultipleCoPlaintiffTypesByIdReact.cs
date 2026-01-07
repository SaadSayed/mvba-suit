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
    public sealed class DeleteMultipleCoPlaintiffTypesByIdReact : RequestHandler<DeleteMultipleCoPlaintiffTypesByIdReact.Request, Alert>
    {
        public const string CoPlaintiffTypesDeletedMessage = "Co-Plaintiff Types were successfully deleted.";

        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DeleteMultipleCoPlaintiffTypesByIdReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert DeleteMultiple(IList<CoPlaintiffType> coPlaintiffTypes)
        {

            var alert = Alert.Empty();
            foreach (var coPlaintiffType in coPlaintiffTypes)
            {
                var result = _mediator.Send(new MarkCoPlaintiffTypeInactiveAction.Request(coPlaintiffType)).Result;
                if (!result.IsSuccess())
                {
                    alert = result;
                    break;
                }
            }

            alert = alert.ToAlert(CoPlaintiffTypesDeletedMessage);
            return alert;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var coPlaintiffTypes = new List<CoPlaintiffType>();
            foreach (var id in request.ItemIds)
            {
                var coPlaintiffType = _mediator.GetCoPlaintiffType(id); // checked
                coPlaintiffTypes.Add(coPlaintiffType);
            }

            return DeleteMultiple(coPlaintiffTypes);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(CoPlaintiffType)), ValidationFieldLabel("Co-Plaintiff Type")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> ItemIds { get; set; } = new List<string>();
        }
    }
}