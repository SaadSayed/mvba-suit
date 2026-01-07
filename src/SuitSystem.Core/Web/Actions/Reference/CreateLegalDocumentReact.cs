using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class CreateLegalDocumentReact : RequestHandler<CreateLegalDocumentReact.Request, ReactResponseModel<LegalDocumentReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateLegalDocumentReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<LegalDocumentReactModel> Save(IHavePopulateLegalDocumentFieldsReact request)
        {
            var legalDocument = new LegalDocument();

            var populateAlert = _mediator.Send(new PopulateLegalDocumentReact.Request(request, legalDocument)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new ReactResponseModel<LegalDocumentReactModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(legalDocument);
            var alert = notification.BuildAlert<LegalDocument>(Operation.Save);
            var model = _mediator.Send(new ConvertToLegalDocumentReactModel.Request(legalDocument)).Result;
            return new ReactResponseModel<LegalDocumentReactModel>(model, alert);
        }

        protected override ReactResponseModel<LegalDocumentReactModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ReactResponseModel<LegalDocumentReactModel>(null, alert);
            }
            return Save(request);
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseModel<LegalDocumentReactModel>>, IHavePopulateLegalDocumentFieldsReact
        {
            [TsNotNull]
            public string DocumentTypeKey { get; set; } = "";
            [TsNotNull]
            public string BaseFileName { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            public bool IsSuitCaseType { get; set; }
            public bool IsTaxWarrantCaseType { get; set; }
            public bool IsBankruptcyCaseType { get; set; }
            public bool IsInitialFiling { get; set; }
            public bool IsSubsequentFiling { get; set; }
        }
    }

    public interface IHavePopulateLegalDocumentFieldsReact : IAmValidatable
    {
        [NotNull, ValidationType(typeof(DocumentType))]
        string DocumentTypeKey { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string BaseFileName { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; set; }
        bool IsSuitCaseType { get; set; }
        bool IsTaxWarrantCaseType { get; set; }
        bool IsBankruptcyCaseType { get; set; }
        bool IsInitialFiling { get; set; }
        bool IsSubsequentFiling { get; set; }
    }

}