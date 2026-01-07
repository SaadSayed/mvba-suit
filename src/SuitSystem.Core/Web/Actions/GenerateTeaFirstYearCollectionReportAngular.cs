using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class GenerateTeaFirstYearCollectionReportAngular : RequestHandler<GenerateTeaFirstYearCollectionReportAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateTeaFirstYearCollectionReportAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Generate(Request request)
        {
            int? taxYear = null;
            if (!string.IsNullOrEmpty(request.Year))
            {
                var (ty, _) = request.Year.TryGetYearOrAlert("year"); // checked
                taxYear = ty;
            }
            var teaReportRequest = _mediator.Send(new ConvertToTeaReportRequest.Request(request.County, request.SchoolDistrict, taxYear)).Result;
            var teaTemplateData = new TeaCumulativeCollectionReportTemplateData
            {
                Year = taxYear ?? _mediator.CurrentDateTime().Year
            };
            foreach (var year in Enumerable.Range(teaTemplateData.Year - 4, 5).Reverse())
            {
                teaReportRequest.Year = year;
                var teaSummaryReportTemplateData = _mediator.Send(new GetTeaData.Request(teaReportRequest)).Result;

                var schoolDistrictEntries = teaSummaryReportTemplateData.SchoolDistrictReports
                    .Select(x =>
                    {
                        var cumulativeStatistic = x.CumulativeDelinquentCollectionEntries.First();
                        return new TeaDelinquentCollectionStatistic
                        {
                            Name = x.Name,
                            County = x.County,
                            BeginningDelinquentBalance = cumulativeStatistic.BeginningDelinquentBalance,
                            TotalDelinquentCollection = cumulativeStatistic.TotalCollections,
                            PercentCollected = cumulativeStatistic.CumulativePercentCollected,
                            FiscalYearEnding = x.FiscalYearEndingDate
                        };
                    })
                    .OrderBy(x => x.County)
                    .ThenBy(x => x.Name)
                    .ToList();
                teaTemplateData.YearEntries.Add(schoolDistrictEntries);
            }

            return _mediator.Send(new GenerateTeaReportDocument.Request(teaTemplateData, teaReportRequest, "TeaFirstYearCollectionReport", "TEA First Year Collection")).Result;
        }

        protected override Alert Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return alert;
            }
            return Generate(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)]
            public MultiSelectRequestModelHavingSelectedValuesWithKey County { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull, NotNull]
            public MultiSelectRequestModelHavingSelectedValuesWithId SchoolDistrict { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string Year { get; set; }
        }
    }
}