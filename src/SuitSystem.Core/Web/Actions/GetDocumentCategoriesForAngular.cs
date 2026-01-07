using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.Mediator;
using SuitSystem.Core.Web.TemplateGeneration.DocumentSelection;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GetDocumentCategoriesForAngular : RequestHandler<GetDocumentCategoriesForAngular.Request, DocumentCategoriesModel>
    {
        private static DocumentCategoriesModel Get(DocumentSelectionType selectionType)
        {
            var documentCategories = selectionType.DisplayDocumentCategories;

            var model = new DocumentCategoriesModel
            {
                EntityType = selectionType.Key,
                DocumentCategory = new SemanticDropDownListModel
                {
                    Values = documentCategories.Select(DocumentCategoriesDropDownList.GetItem).ToList(),
                    SelectedValue = DocumentCategoriesDropDownList.GetItem(selectionType.DefaultDocumentCategory)
                }
            };

            foreach (var category in documentCategories)
            {
                model.DocumentCategories.Add(new DocumentCategoryModel
                {
                    Category = new KeyValue(category.Key, category.Description),
                    Documents = category.GetDocumentTypes(selectionType)
                        .Select(x => GetDocumentSelectionModel(x, category.Key))
                        .ToList(),
                    EnableConditionalSelection = category.EnableConditionalSelection,
                    DisplaySelection = DocumentCategoryControllerAction.GetFor(category.Key).DisplaySelection,
                    GenerateSelection = DocumentCategoryControllerAction.GetFor(category.Key).GenerateSelection
                });
            }

            return model;
        }

        private static DocumentSelectionModel GetDocumentSelectionModel(DocumentType x, string categoryKey)
        {
            return new DocumentSelectionModel(x.Key, x.Description)
            {
                DocumentCategory = categoryKey
            };
        }

        protected override DocumentCategoriesModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new DocumentCategoriesModel
                {
                    Alert = alert
                };
            }

            var selectionType = DocumentSelectionType.GetFor(request.DocumentSelectionType).OrDefault();
            return Get(selectionType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<DocumentCategoriesModel>
        {
            public Request(string documentSelectionType)
            {
                DocumentSelectionType = documentSelectionType;
            }

            [TsNull, CanBeNull, ValidationType(typeof(DocumentSelectionType))]
            public string DocumentSelectionType { get; }
        }
    }
}