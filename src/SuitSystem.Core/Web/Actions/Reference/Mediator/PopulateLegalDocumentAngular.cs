using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateLegalDocumentAngular : RequestHandler<PopulateLegalDocumentAngular.Request, Alert>
    {
        private static Alert Populate(IHavePopulateLegalDocumentFieldsAngular source, LegalDocument legalDocument)
        {
            if (!source.IsValid<LegalDocument>(out var alert))
            {
                return alert;
            }

            legalDocument.DocumentType = DocumentType.GetFor(source.DocumentTypeKey);
            legalDocument.BaseFileName = source.BaseFileName;
            legalDocument.Name = source.Name;

            legalDocument.FilingType = GetEFileTexasFilingTypeType(source.SelectedFilingTypeKeys);

            legalDocument.IsSuitCaseType = source.IsSuitCaseType;
            legalDocument.IsTaxWarrantCaseType = source.IsTaxWarrantCaseType;
            legalDocument.IsBankruptcyCaseType = source.IsBankruptcyCaseType;

            return Alert.Empty();
        }

        private static EFileTexasFilingType GetEFileTexasFilingTypeType(IList<string> source)
        {
            var matches = source.Select(EFileTexasFilingType.GetFor).Where(x => null != x).ToList();
            if (matches.Any(x => x == EFileTexasFilingType.None) || matches.Count == 0)
            {
                return EFileTexasFilingType.None;
            }

            if (matches.Any(x => x == EFileTexasFilingType.Both) ||
                (matches.Any(x => x == EFileTexasFilingType.Initial) && matches.Any(x => x == EFileTexasFilingType.Subsequent)))
            {
                return EFileTexasFilingType.Both;
            }

            return matches.First();
        }


        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.LegalDocument);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public IHavePopulateLegalDocumentFieldsAngular Source { get; }
            public LegalDocument LegalDocument { get; }

            public Request(IHavePopulateLegalDocumentFieldsAngular source, LegalDocument legalDocument)
            {
                Source = source;
                LegalDocument = legalDocument;
            }
        }
    }
}