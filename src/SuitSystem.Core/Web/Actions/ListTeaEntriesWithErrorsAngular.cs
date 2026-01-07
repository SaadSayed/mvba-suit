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

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class ListTeaEntriesWithErrorsAngular : RequestHandler<ListTeaEntriesWithErrorsAngular.Request, ListModel<TeaDistrictFiscalYearDataListItem>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ListTeaEntriesWithErrorsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel<TeaDistrictFiscalYearDataListItem> List(Request request)
        {
            int? taxYear = null;
            if (!string.IsNullOrEmpty(request.Year))
            {
                var (ty, _) = request.Year.TryGetYearOrAlert("year"); // checked
                taxYear = ty;
            }
            var teaReportRequest = _mediator.Send(new ConvertToTeaReportRequest.Request(request.County, request.SchoolDistrict, taxYear)).Result;

            var teaDistrictFiscalYearDataList = _mediator.Send(new GetTeaDistrictFiscalYearData.Request(teaReportRequest)).Result
                .Where(x => !_mediator.GetSchoolDistrict(x.SchoolDistrict_Id).Inactive)
                .OrderBy(x => x.Name)
                .Select(GetTeaDistrictFiscalYearDataListItem)
                .ToList();
            var listModel = new ListModel<TeaDistrictFiscalYearDataListItem>(teaDistrictFiscalYearDataList);
            if (teaDistrictFiscalYearDataList.Count == 0)
            {
                listModel.Alert = Alert.Success("No entries with errors found.");
            }

            return listModel;
        }

        private static TeaDistrictFiscalYearDataListItem GetTeaDistrictFiscalYearDataListItem(TeaDistrictFiscalYearData x)
        {
            return new TeaDistrictFiscalYearDataListItem
            {
                Key = x.CombinedIdentifier,
                CountyName = x.CountyName,
                SchoolDistrictName = x.Name,
                SchoolDistrictNumber = x.Number,
                Year = x.FiscalYearEndingDate.Year
            };
        }

        protected override ListModel<TeaDistrictFiscalYearDataListItem> Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel<TeaDistrictFiscalYearDataListItem>(null, alert);
            }
            return List(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<ListModel<TeaDistrictFiscalYearDataListItem>>
        {
            [TsNotNull, NotNull, ValidationType(typeof(County), FieldValidationType.DomainTypeKey)]
            public MultiSelectRequestModelHavingSelectedValuesWithKey County { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithKey();
            [TsNotNull, NotNull, ValidationType(typeof(SchoolDistrict))]
            public MultiSelectRequestModelHavingSelectedValuesWithId SchoolDistrict { get; set; } = new MultiSelectRequestModelHavingSelectedValuesWithId();
            [TsNull, CanBeNull, ValidationType(FieldValidationType.Year)]
            public string Year { get; set; }
        }
    }
}