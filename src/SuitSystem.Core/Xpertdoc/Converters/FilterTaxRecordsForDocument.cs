using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.TaxCalculation;

namespace SuitSystem.Core.Xpertdoc.Converters
{
    [UsedImplicitly]
    public sealed class FilterTaxRecordsForDocument : RequestHandler<FilterTaxRecordsForDocument.Request, IList<IConvertibleToTaxRecordDto>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public FilterTaxRecordsForDocument(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IList<IConvertibleToTaxRecordDto> Filter(IList<IConvertibleToTaxRecordDto> taxRecords, int? taxYearToBeExcluded, MvbaCore.Collections.IReadOnlyList<Party> intervenors, DocumentType documentType)
        {
            if (documentType == DocumentType.PleaOfIntervention && taxRecords.Any())
            {
                taxRecords = taxRecords.Where(taxRecord => intervenors.Any(party => _mediator.Send(new GetCollectingForDescriptionIsMatch.Request(party, taxRecord)).Result)).ToList();
            }

            var result = taxRecords.Where(y => y.TaxYear != (taxYearToBeExcluded ?? 0)).ToList();
            return result;
        }

        protected override IList<IConvertibleToTaxRecordDto> Handle(Request request)
        {
            return Filter(request.TaxRecords, request.TaxYearToBeExcluded, request.Intervenors, request.DocumentType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IList<IConvertibleToTaxRecordDto>>
        {
            public Request(IList<IConvertibleToTaxRecordDto> taxRecords, int? taxYearToBeExcluded, MvbaCore.Collections.IReadOnlyList<Party> intervenors, DocumentType documentType)
            {
                TaxRecords = taxRecords;
                TaxYearToBeExcluded = taxYearToBeExcluded;
                Intervenors = intervenors;
                DocumentType = documentType;
            }

            public IList<IConvertibleToTaxRecordDto> TaxRecords { get; }
            public int? TaxYearToBeExcluded { get; }
            public MvbaCore.Collections.IReadOnlyList<Party> Intervenors { get; }
            public DocumentType DocumentType { get; }
        }
    }
}