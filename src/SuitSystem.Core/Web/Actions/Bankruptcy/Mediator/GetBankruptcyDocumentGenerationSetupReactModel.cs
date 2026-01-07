using System.Collections.Generic;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Core.Web.TemplateGeneration.DocumentSelection;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetBankruptcyDocumentGenerationSetupReactModel : RequestHandler<GetBankruptcyDocumentGenerationSetupReactModel.Request, ReactResponseModel<BankruptcyDocumentGenerationSetupReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyDocumentGenerationSetupReactModel(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ReactResponseModel<BankruptcyDocumentGenerationSetupReactModel> Get()
        {
            var documentSelectionType = DocumentSelectionType.BankruptcyCase;

            var model = new BankruptcyDocumentGenerationSetupReactModel
            {
                DocumentCategories = _mediator.Send(new GetDocumentCategoriesForReact.Request(documentSelectionType)).Result,
                DocumentTypes = new List<DocumentTypeReactModel>()
            };

            var documentCategories = documentSelectionType.DisplayDocumentCategories;
            foreach (var category in documentCategories)
            {
                foreach (var documentType in category.GetDocumentTypes(documentSelectionType))
                {
                    model.DocumentTypes.Add(GetDocumentSelectionModel(documentType, category.Key));
                }
            }

            return new ReactResponseModel<BankruptcyDocumentGenerationSetupReactModel>(model, Alert.Empty());
        }

        private static DocumentTypeReactModel GetDocumentSelectionModel(DocumentType documentType, string categoryKey)
        {
            return new DocumentTypeReactModel
            {
                CategoryKey = categoryKey,
                DisplayOrder = documentType.DisplayOrderNumber,
                Key = documentType.Key,
                Name = documentType.Description
            };
        }

        protected override ReactResponseModel<BankruptcyDocumentGenerationSetupReactModel> Handle(Request request)
        {
            return Get();
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface, TsIgnoreBase]
        public sealed class Request : IRequest<ReactResponseModel<BankruptcyDocumentGenerationSetupReactModel>>
        {
        }
    }
}