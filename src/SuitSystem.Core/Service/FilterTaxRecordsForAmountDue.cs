using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class FilterTaxRecordsForAmountDue : RequestHandler<FilterTaxRecordsForAmountDue.Request, IEnumerable<TaxRecord>>
    {
        private static IEnumerable<TaxRecord> Filter(IEnumerable<TaxRecord> taxRecords, [CanBeNull] IReadOnlyCollection<string> subjurisdictionKeys, int? taxYearFrom, int? taxYearTo)
        {
            var filterByTaxYear = !(taxYearFrom is null) || !(taxYearTo is null);
            if (filterByTaxYear)
            {
                if (!(taxYearFrom is null))
                {
                    taxRecords = taxRecords.Where(x => x.TaxYear >= taxYearFrom);
                }

                if (!(taxYearTo is null))
                {
                    taxRecords = taxRecords.Where(x => x.TaxYear <= taxYearTo);
                }
            }

            if (subjurisdictionKeys?.Any() == true)
            {
                taxRecords = taxRecords.Where(x => subjurisdictionKeys.Contains(x.SubjurisdictionKey));
            }

            return taxRecords;
        }

        protected override IEnumerable<TaxRecord> Handle(Request request)
        {
            return Filter(request.TaxRecords, request.SubjurisdictionKeys, request.TaxYearFrom, request.TaxYearTo);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<TaxRecord>>
        {
            public Request(IEnumerable<TaxRecord> taxRecords, [CanBeNull] IReadOnlyCollection<string> subjurisdictionKeys, int? taxYearFrom, int? taxYearTo)
            {
                TaxRecords = taxRecords;
                SubjurisdictionKeys = subjurisdictionKeys;
                TaxYearFrom = taxYearFrom;
                TaxYearTo = taxYearTo;
            }

            public IEnumerable<TaxRecord> TaxRecords { get; }
            public IReadOnlyCollection<string> SubjurisdictionKeys { get; }
            public int? TaxYearFrom { get; }
            public int? TaxYearTo { get; }
        }
    }
}