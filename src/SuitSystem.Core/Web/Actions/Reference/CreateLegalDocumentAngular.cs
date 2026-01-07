using System.Collections.Generic;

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
    public sealed class CreateLegalDocumentAngular : RequestHandler<CreateLegalDocumentAngular.Request, AngularResponseModel<LegalDocumentAngularModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CreateLegalDocumentAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private AngularResponseModel<LegalDocumentAngularModel> Save(IHavePopulateLegalDocumentFieldsAngular request)
        {
            var legalDocument = new LegalDocument();

            var populateAlert = _mediator.Send(new PopulateLegalDocumentAngular.Request(request, legalDocument)).Result;
            if (!populateAlert.IsSuccess())
            {
                return new AngularResponseModel<LegalDocumentAngularModel>(null, populateAlert);
            }

            var notification = _mediator.SaveToSqlServer(legalDocument);
            var alert = notification.BuildAlert<LegalDocument>(Operation.Save);
            var model = _mediator.Send(new ConvertToLegalDocumentAngularModel.Request(legalDocument)).Result;
            return new AngularResponseModel<LegalDocumentAngularModel>(model, alert);
        }

        protected override AngularResponseModel<LegalDocumentAngularModel> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new AngularResponseModel<LegalDocumentAngularModel>(null, alert);
            }
            return Save(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<AngularResponseModel<LegalDocumentAngularModel>>, IHavePopulateLegalDocumentFieldsAngular
        {
            [TsNotNull]
            public string DocumentTypeKey { get; set; } = "";
            [TsNotNull]
            public IList<string> SelectedFilingTypeKeys { get; set; } = new List<string>();
            [TsNotNull]
            public string BaseFileName { get; set; } = "";
            [TsNotNull]
            public string Name { get; set; } = "";
            public bool IsSuitCaseType { get; set; }
            public bool IsTaxWarrantCaseType { get; set; }
            public bool IsBankruptcyCaseType { get; set; }
        }
    }

    public interface IHavePopulateLegalDocumentFieldsAngular : IAmValidatable
    {
        [NotNull, ValidationType(typeof(DocumentType))]
        string DocumentTypeKey { get; set; }
        [NotNull, ValidationType(typeof(EFileTexasFilingType))]
        IList<string> SelectedFilingTypeKeys { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string BaseFileName { get; set; }
        [NotNull, ValidationRequireNonEmpty]
        string Name { get; set; }
        bool IsSuitCaseType { get; set; }
        bool IsTaxWarrantCaseType { get; set; }
        bool IsBankruptcyCaseType { get; set; }
    }
}