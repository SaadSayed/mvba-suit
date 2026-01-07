using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToLegalDocumentReactModel : RequestHandler<ConvertToLegalDocumentReactModel.Request, LegalDocumentReactModel>
    {
        private static LegalDocumentReactModel Convert([NotNull] LegalDocument source)
        {
            var destination = new LegalDocumentReactModel
            {
                DocumentType = new KeyAndDescriptionReactModel(source.DocumentType),
                Id = source.Id.ToString(),
                Inactive = source.Inactive,
                IsInitialFiling = (!source.Inactive && source.FilingType == EFileTexasFilingType.Initial) || source.FilingType == EFileTexasFilingType.Both,
                IsSubsequentFiling = (!source.Inactive && source.FilingType == EFileTexasFilingType.Subsequent) || source.FilingType == EFileTexasFilingType.Both,
                IsSuitCaseType = source.IsSuitCaseType,
                IsBankruptcyCaseType = source.IsBankruptcyCaseType,
                IsTaxWarrantCaseType = source.IsTaxWarrantCaseType,
                Name = source.Name,
                BaseFileName = source.BaseFileName
            };

            return destination;
        }

        protected override LegalDocumentReactModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalDocumentReactModel>
        {
            public Request([NotNull] LegalDocument source)
            {
                Source = source;
            }

            [NotNull]
            public LegalDocument Source { get; }
        }
    }
}