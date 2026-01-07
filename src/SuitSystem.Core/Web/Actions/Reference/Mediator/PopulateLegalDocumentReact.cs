using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateLegalDocumentReact : RequestHandler<PopulateLegalDocumentReact.Request, Alert>
    {
        private static Alert Populate(IHavePopulateLegalDocumentFieldsReact source, LegalDocument legalDocument)
        {
            if (!source.IsValid<LegalDocument>(out var alert))
            {
                return alert;
            }

            legalDocument.DocumentType = DocumentType.GetFor(source.DocumentTypeKey);
            legalDocument.BaseFileName = source.BaseFileName;
            legalDocument.Name = source.Name;

            legalDocument.FilingType = GetFilingType(source);

            legalDocument.IsSuitCaseType = source.IsSuitCaseType;
            legalDocument.IsTaxWarrantCaseType = source.IsTaxWarrantCaseType;
            legalDocument.IsBankruptcyCaseType = source.IsBankruptcyCaseType;

            return Alert.Empty();
        }

        private static EFileTexasFilingType GetFilingType(IHavePopulateLegalDocumentFieldsReact source)
        {
            var result = EFileTexasFilingType.None;
            if (source.IsInitialFiling)
            {
                result = EFileTexasFilingType.Initial;
            }
            if (source.IsSubsequentFiling)
            {
                if (source.IsInitialFiling)
                {
                    result = EFileTexasFilingType.Both;
                }
                else
                {
                    result = EFileTexasFilingType.Subsequent;
                }
            }

            return result;
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.LegalDocument);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public IHavePopulateLegalDocumentFieldsReact Source { get; }
            public LegalDocument LegalDocument { get; }

            public Request(IHavePopulateLegalDocumentFieldsReact source, LegalDocument legalDocument)
            {
                Source = source;
                LegalDocument = legalDocument;
            }
        }
    }
}