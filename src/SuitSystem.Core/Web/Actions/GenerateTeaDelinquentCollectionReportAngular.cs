using System;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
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
    public sealed class GenerateTeaDelinquentCollectionReportAngular : RequestHandler<GenerateTeaDelinquentCollectionReportAngular.Request, Alert>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GenerateTeaDelinquentCollectionReportAngular(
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
            var teaSummaryReportTemplateData = _mediator.Send(new GetTeaData.Request(teaReportRequest)).Result;
            var teaTemplateData = new TeaDelinquentCollectionReportTemplateData
            {
                Year = taxYear ?? _mediator.CurrentDateTime().Year,
                SchoolDistrictEntries = teaSummaryReportTemplateData.SchoolDistrictReports
                    .Select(x =>
                    {
                        var levyStatistic = x.TotalDelinquentCollectionEntries.First();
                        return new TeaDelinquentCollectionStatistic
                        {
                            Name = x.Name,
                            County = x.County,
                            BeginningDelinquentBalance = levyStatistic.BeginningDelinquentBalance,
                            TotalDelinquentCollection = levyStatistic.TotalCollections,
                            PercentCollected = levyStatistic.CumulativePercentCollected,
                            AdjustedDelinquentBeginningBalance = levyStatistic.AdjBeginningBalance,
                            FiscalYearEnding = levyStatistic.FiscalYearEnding.DisplayAs_9_23_1976()
                        };
                    })
                    .OrderBy(x => x.County)
                    .ThenBy(x => x.Name)
                    .ToList()
            };

            return _mediator.Send(new GenerateTeaReportDocument.Request(teaTemplateData, teaReportRequest, "TeaDelinquentCollectionReport", "TEA Delinquent Collection")).Result;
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