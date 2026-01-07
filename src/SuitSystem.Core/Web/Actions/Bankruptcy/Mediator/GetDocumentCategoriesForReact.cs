using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Actions.Bankruptcy.Mediator
{
    [UsedImplicitly]
    public sealed class GetDocumentCategoriesForReact : RequestHandler<GetDocumentCategoriesForReact.Request, IList<KeyAndDescriptionReactModel>>
    {
        private static IList<KeyAndDescriptionReactModel> Get(DocumentSelectionType selectionType)
        {
            var documentCategories = selectionType.DisplayDocumentCategories;
            return documentCategories.Select(x => new KeyAndDescriptionReactModel(x)).ToList();
        }

        protected override IList<KeyAndDescriptionReactModel> Handle(Request request)
        {
            return Get(request.DocumentSelectionType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<KeyAndDescriptionReactModel>>
        {
            public Request([NotNull] DocumentSelectionType documentSelectionType)
            {
                DocumentSelectionType = documentSelectionType;
            }

            public DocumentSelectionType DocumentSelectionType { get; }
        }
    }
}