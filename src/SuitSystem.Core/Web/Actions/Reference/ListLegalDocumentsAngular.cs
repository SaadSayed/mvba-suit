using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference
{
    [UsedImplicitly]
    public sealed class ListLegalDocumentsAngular : RequestHandler<ListLegalDocumentsAngular.Request, ListModel<LegalDocumentListItemModel>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListLegalDocumentsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private static IEnumerable<LegalDocumentListItemModel> GetLegalDocuments(IEnumerable<LegalDocument> legalDocuments)
        {
            return legalDocuments
                .Where(x => !x.Inactive)
                .OrderBy(x => x.DisplayOrderNumber)
                .Select(GetLegalDocumentListItemModel)
                .ToList();
        }

        private static LegalDocumentListItemModel GetLegalDocumentListItemModel(LegalDocument x)
        {
            return new LegalDocumentListItemModel
            {
                Id = x.Id.ToString(),
                Name = x.Name,
                FilingType = x.FilingType.Description,
                CaseTypes = GetCaseTypes(x),
                FileName = x.BaseFileName
            };
        }

        private static string GetCaseTypes(LegalDocument legalDocument)
        {
            var caseTypes = new List<string>();
            if (legalDocument.IsSuitCaseType)
            {
                caseTypes.Add("Suit");
            }

            if (legalDocument.IsTaxWarrantCaseType)
            {
                caseTypes.Add("Tax Warrant");
            }

            if (legalDocument.IsBankruptcyCaseType)
            {
                caseTypes.Add("Bankruptcy");
            }

            return !caseTypes.Any() ? "" : $"Case Types: {caseTypes.CombineAsEnglishSentence()}";
        }

        protected override ListModel<LegalDocumentListItemModel> Handle(Request request)
        {
            var legalDocuments = GetLegalDocuments(_mediator.GetAllLegalDocuments()).ToList();
            return new ListModel<LegalDocumentListItemModel>(legalDocuments);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<LegalDocumentListItemModel>>
        {
        }
    }
}