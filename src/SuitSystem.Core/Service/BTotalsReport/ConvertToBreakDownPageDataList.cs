using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Extensions;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Service.BTotalsReport
{
    [UsedImplicitly]
    public sealed class ConvertToBreakDownPageDataList : RequestHandler<ConvertToBreakDownPageDataList.Request, IEnumerable<BreakDownPageData>>
    {
        private static IEnumerable<BreakDownPageData> Convert(IEnumerable<BreakDownTotal> source)
        {
            var groupedByBreakDownTypeName = source
                .GroupBy(x => x.BreakdownTypeName)
                .Where(x => !string.IsNullOrEmpty(x.Key))
                .OrderBy(x => x.First().Priority)
                .Select(x => x.ToList());

            return groupedByBreakDownTypeName
                .InSetsOf(BreakDownPageData.NumberOfColumns)
                .Select(Convert);
        }

        private static BreakDownPageData Convert(IList<List<BreakDownTotal>> source)
        {
            var names = source
                .Select(x => x.First().BreakdownTypeName)
                .Concat(Enumerable.Repeat("", BreakDownPageData.NumberOfColumns))
                .ToList();

            var withoutTotals = source.Select(x => x.Where(y => !y.IsTotal).ToList());
            var totals = source.Select(x => x.Where(y => y.IsTotal).ToList());

            var breakDownPageData = new BreakDownPageData
            {
                Column1Name = names[0],
                Column2Name = names[1],
                Column3Name = names[2],
                Column4Name = names[3],
                Column5Name = names[4],
                BreakDownTotals = ConvertToBreakDownTotalList(withoutTotals).ToList(),
                Summary = ConvertToBreakDownTotalList(totals).First()
            };
            return breakDownPageData;
        }

        private static IEnumerable<Xpertdoc.TemplateData.BreakDownTotal> ConvertToBreakDownTotalList(IEnumerable<List<BreakDownTotal>> source)
        {
            var inputs = source
                .Concat(Enumerable.Repeat(new List<BreakDownTotal>(), BreakDownPageData.NumberOfColumns))
                .ToList();

            var taxYears = inputs
                .SelectMany(x => x)
                .Select(x => x.TaxYear)
                .Distinct()
                .OrderBy(x => x);

            return from taxYear in taxYears
                let col0 = inputs[0].FirstOrDefault(x => x.TaxYear == taxYear)
                let col1 = inputs[1].FirstOrDefault(x => x.TaxYear == taxYear)
                let col2 = inputs[2].FirstOrDefault(x => x.TaxYear == taxYear)
                let col3 = inputs[3].FirstOrDefault(x => x.TaxYear == taxYear)
                let col4 = inputs[4].FirstOrDefault(x => x.TaxYear == taxYear)
                let cols = new[] { col0, col1, col2, col3, col4 }
                where !cols.All(x => x is null || (!x.IsTotal && x.BaseTax == 0m && x.ItemCount == 0))
                select new Xpertdoc.TemplateData.BreakDownTotal
                {
                    TaxYear = taxYear.ToString(),
                    BreakDown1 = col0.ConvertIfNotNull(ConvertToTaxStatistics, new TaxStatistics()),
                    BreakDown2 = col1.ConvertIfNotNull(ConvertToTaxStatistics, new TaxStatistics()),
                    BreakDown3 = col2.ConvertIfNotNull(ConvertToTaxStatistics, new TaxStatistics()),
                    BreakDown4 = col3.ConvertIfNotNull(ConvertToTaxStatistics, new TaxStatistics()),
                    BreakDown5 = col4.ConvertIfNotNull(ConvertToTaxStatistics, new TaxStatistics())
                };
        }

        private static TaxStatistics ConvertToTaxStatistics(BreakDownTotal source)
        {
            var taxStatistics = new TaxStatistics
            {
                BaseTax = source.BaseTax,
                ItemCount = source.ItemCount,
                PropertyCount = source.PropertyCount
            };
            return taxStatistics;
        }

        protected override IEnumerable<BreakDownPageData> Handle(Request request)
        {
            return Convert(request.Source);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<BreakDownPageData>>
        {
            public Request([NotNull] IEnumerable<BreakDownTotal> source)
            {
                Source = source;
            }

            [NotNull]
            public IEnumerable<BreakDownTotal> Source { get; }
        }
    }
}