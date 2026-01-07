using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Service.eFileTexas;
using SuitSystem.Core.Web.Actions.Suit.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class GetEFileTexasFilingEnvelopeAttachmentDocumentTypesAngular : RequestHandler<GetEFileTexasFilingEnvelopeAttachmentDocumentTypesAngular.Request, DocumentTypeModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetEFileTexasFilingEnvelopeAttachmentDocumentTypesAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private DocumentTypeModel Get(Case @case, EFileTexasDocumentFiling filing)
        {
            var courtCode = _mediator.Send(new GetEFileTexasFilingCourt.Request(@case)).Result.Item1.Code;
            var filingCode = ConvertCaseToCivilCaseFiling.GetDocumentFilingCode(@case, filing.LeadDocument.LegalDocument);
            var notification = _mediator.Send(new GetEFileTexasDocumentTypes.Request(courtCode, filingCode)).Result;

            var model = new DocumentTypeModel
            {
                CaseId = @case.Id.ToString(),
                FilingId = filing.Id
            };
            if (notification.Item2.IsValid)
            {
                model.DocumentType = new DropDownListModel
                {
                    Values = notification.Item1.OrderBy(x => x.Name).Select(x => new KeyValue(x.Code, x.Name)).ToList()
                };
                model.Alert = Alert.Success("");
            }

            return model;
        }

        protected override DocumentTypeModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DocumentTypeModel
                {
                    Alert = alert
                };
            }
            var @case = _mediator.GetSuitCase(request.CaseId); // checked
            var eFileTexasDocumentFiling = _mediator.GetEFileTexasDocumentFiling(request.FilingId); // checked

            return Get(@case, eFileTexasDocumentFiling);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DocumentTypeModel>
        {
            [TsNotNull, NotNull, ValidationType(typeof(Case))]
            public string CaseId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(EFileTexasDocumentFiling))]
            public string FilingId { get; set; } = "";
        }
    }
}