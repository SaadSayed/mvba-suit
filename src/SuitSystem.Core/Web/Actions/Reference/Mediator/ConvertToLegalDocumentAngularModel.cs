using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToLegalDocumentAngularModel : RequestHandler<ConvertToLegalDocumentAngularModel.Request, LegalDocumentAngularModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToLegalDocumentAngularModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        private LegalDocumentAngularModel Convert(LegalDocument source = null)
        {
            var destination = new LegalDocumentAngularModel
            {
                DocumentType = _mediator.Send(new GetDocumentTypesDropDownList.Request(source?.DocumentType)).Result,
                FilingTypes = _mediator.Send(new GetEFileTexasFilingTypesDropDownList.Request(source?.FilingType ?? EFileTexasFilingType.Both)).Result.Values.ToKeyValue().ToList()
            };
            if (source is null)
            {
                destination.FilingTypes.ForEach(x => x.Selected = x.Key == EFileTexasFilingType.Both.Key);
            }
            else
            {
                destination.Id = source.Id.ToString();
                destination.Inactive2 = source.Inactive;
                destination.FilingTypes.ForEach(x => x.Selected = x.Key == source.FilingType.Key);
                destination.IsInitialFiling = (!source.Inactive && source.FilingType == EFileTexasFilingType.Initial) || source.FilingType == EFileTexasFilingType.Both;
                destination.IsSubsequentFiling = (!source.Inactive && source.FilingType == EFileTexasFilingType.Subsequent) || source.FilingType == EFileTexasFilingType.Both;
                destination.IsSuitCaseType = source.IsSuitCaseType;
                destination.IsBankruptcyCaseType = source.IsBankruptcyCaseType;
                destination.IsTaxWarrantCaseType = source.IsTaxWarrantCaseType;
                destination.Name = source.Name;
                destination.BaseFileName = source.BaseFileName;
            }

            return destination;
        }

        protected override LegalDocumentAngularModel Handle(Request request)
        {
            return Convert(request.Source);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<LegalDocumentAngularModel>
        {
            public Request([CanBeNull] LegalDocument source = null)
            {
                Source = source;
            }

            [CanBeNull]
            public LegalDocument Source { get; }
        }
    }
}