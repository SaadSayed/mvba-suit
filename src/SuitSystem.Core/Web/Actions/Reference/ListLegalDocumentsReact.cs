using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListLegalDocumentsReact : RequestHandler<ListLegalDocumentsReact.Request, ReactResponseListModel<LegalDocumentReactModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListLegalDocumentsReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<LegalDocumentReactModel> GetLegalDocuments(IEnumerable<LegalDocument> legalDocuments)
        {
            return legalDocuments
                .Where(x => !x.Inactive)
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(GetLegalDocumentModel)
                .ToList();
        }

        private LegalDocumentReactModel GetLegalDocumentModel(LegalDocument x)
        {
            return _mediator.Send(new ConvertToLegalDocumentReactModel.Request(x)).Result;
        }

        protected override ReactResponseListModel<LegalDocumentReactModel> Handle(Request request)
        {
            var legalDocuments = GetLegalDocuments(_mediator.GetAllLegalDocuments()).ToList();
            return new ReactResponseListModel<LegalDocumentReactModel>(legalDocuments, Alert.Empty());
        }

        [ExportTsInterface, TsIgnoreBase]
        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ReactResponseListModel<LegalDocumentReactModel>>
        {
        }
    }
}