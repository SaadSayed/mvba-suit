using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetDocumentTypesDropDownList : RequestHandler<GetDocumentTypesDropDownList.Request, SemanticDropDownListModel>
    {
        public static DropDownListItemModel GetItem(DocumentType x)
        {
            if (x is null)
            {
                return new DropDownListItemModel();
            }

            return new DropDownListItemModel(x.Key, x.Description);
        }

        [CanBeNull]
        public static DocumentType TryGetSelectedDocument(SemanticDropDownListModel dropDownList)
        {
            var selectedValue = dropDownList?.SelectedValue;
            if (selectedValue?.Key is null)
            {
                return null;
            }

            var item = DocumentType.GetFor(selectedValue.Key);
            return item;
        }

        protected override SemanticDropDownListModel Handle(Request request)
        {
            var dropDownListModel = new SemanticDropDownListModel
            {
                SelectedValue = GetItem(request.Selected),
                Values = DocumentType.GetAll()
                    .Where(x => request.Category is null || x.Category == request.Category)
                    .OrderBy(x => x.Description)
                    .Select(GetItem)
                    .ToList()
            };
            return dropDownListModel;
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<SemanticDropDownListModel>
        {
            public Request(DocumentType selected = null, DocumentCategory category = null)
            {
                Selected = selected;
                Category = category;
            }

            public DocumentType Selected { get; }
            public DocumentCategory Category { get; }
        }
    }
}