using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service;
using SuitSystem.Core.Xpertdoc.TemplateSteps;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetCauseListDocumentGenerationModel : RequestHandler<GetCauseListDocumentGenerationModel.Request, CauseListDocumentGenerationModel>
    {
        private readonly IMediator _mediator;
        private readonly IValidationService _validationService;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCauseListDocumentGenerationModel(
            IValidationService validationService,
            IMediator mediator)
        {
            _validationService = validationService;
            _mediator = mediator;
        }

        private CauseListDocumentGenerationModel Get(DocumentSelectionType documentSelectionType, int entityId, IList<int> selectedCaseIds, IList<DocumentType> documentTypes, string requestDocumentCategory)
        {
            var documentGenerationModel = _mediator.Send(new GetDocumentGenerationModel.Request(documentSelectionType, documentTypes, requestDocumentCategory, entityId)).Result;
            if (!documentGenerationModel.Alert.IsSuccess())
            {
                return new CauseListDocumentGenerationModel
                {
                    Alert = documentGenerationModel.Alert
                };
            }

            var orderedCases = documentSelectionType.GetOrderedCases(_mediator, entityId, selectedCaseIds).ToList();
            var model = new CauseListDocumentGenerationModel
            {
                DocumentGeneration = documentGenerationModel,
                HasOptionToIncludeAccountNumbers = GetOrderedCasesForDocumentGeneration.INeedForDocumentType<INeedIncludeAccountNumbers>(documentTypes),
                OrderedCases = orderedCases
                    .Select(GetCaseSetListModel)
                    .ToList(),
                HasOrderedCases = orderedCases.Any()
            };
            var validations = _validationService.For<CauseListDocumentGenerationModel>().GetValidations(model);
            model.Validation = new ValidationModel(validations);
            return model;
        }

        private static CaseSetListModel GetCaseSetListModel(Case x)
        {
            return new CaseSetListModel
            {
                Id = x.Id,
                CaseDetails = x.GetCaseDetails()
            };
        }

        protected override CauseListDocumentGenerationModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CauseListDocumentGenerationModel
                {
                    Alert = alert
                };
            }

            var documentTypes = request.DocumentTypes.Select(DocumentType.GetFor).ToList(); // checked
            if (!int.TryParse(request.EntityId, out var entityId))
            {
                return new CauseListDocumentGenerationModel
                {
                    Alert = Alert.GetInvalidIdAlert(request.EntityId)
                };
            }
            var selectedCaseIds = new List<int>();
            foreach (var id in request.SelectedItems)
            {
                var @case = _mediator.GetSuitCase(id); // checked
                selectedCaseIds.Add(@case.Id);
            }
            var documentSelectionType = DocumentSelectionType.GetFor(request.EntityType); // checked

            return Get(documentSelectionType, entityId, selectedCaseIds, documentTypes, request.DocumentCategory);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CauseListDocumentGenerationModel>
        {
            [TsNotNull, NotNull, ValidationType(FieldValidationType.Digits)] // this is not Entity but one of several different types
            public string EntityId { get; set; } = "";
            [TsNotNull, NotNull, ValidationType(typeof(DocumentSelectionType))]
            public string EntityType { get; set; } = "";
            [TsNotNull, NotNull, ValidationRequireNonEmpty, ValidationType(typeof(DocumentType)), ValidationFieldLabel("Document Type")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> DocumentTypes { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(Case)), ValidationFieldLabel("Selected Cases")]
            // ReSharper disable once CollectionNeverUpdated.Global
            public IList<string> SelectedItems { get; set; } = new List<string>();
            [TsNotNull, NotNull, ValidationType(typeof(DocumentCategory))]
            public string DocumentCategory { get; set; } = "";
        }
    }
}