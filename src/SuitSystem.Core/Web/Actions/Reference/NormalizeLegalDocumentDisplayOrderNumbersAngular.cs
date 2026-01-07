using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class NormalizeLegalDocumentDisplayOrderNumbersAngular : RequestHandler<NormalizeLegalDocumentDisplayOrderNumbersAngular.Request, Alert>
    {
        private readonly IDisplayOrderService _displayOrderService;
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public NormalizeLegalDocumentDisplayOrderNumbersAngular(
            IDisplayOrderService displayOrderService,
            IMediator mediator)
        {
            _displayOrderService = displayOrderService;
            _mediator = mediator;
        }

        private Alert Normalize(List<int> ids)
        {
            var legalDocuments = _mediator
                .GetAllLegalDocuments()
                .ToList();
            _displayOrderService.ReAssignDisplayOrder(ids, legalDocuments);

            var alert = Alert.Empty();
            foreach (var legalDocument in legalDocuments)
            {
                alert = _mediator.SaveToSqlServer(legalDocument);
                if (!alert.IsSuccess())
                {
                    break;
                }
            }

            return alert.ToAlert("Legal Documents were successfully ordered.");
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }

            var ids = new List<int>();
            foreach (var legalDocumentId in request.SortOrder)
            {
                var legalDocument = _mediator.GetLegalDocument(legalDocumentId); // checked
                ids.Add(legalDocument.Id);
            }

            return Normalize(ids);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(LegalDocument)), ValidationFieldLabel("Legal Document")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SortOrder { get; set; } = new List<string>();
        }
    }
}