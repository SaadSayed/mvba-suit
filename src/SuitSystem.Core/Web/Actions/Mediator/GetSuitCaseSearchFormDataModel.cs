using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Xpertdoc.TemplateData;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitCaseSearchFormDataModel : RequestHandler<GetSuitCaseSearchFormDataModel.Request, CaseSearchFormData>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public GetSuitCaseSearchFormDataModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        private CaseSearchFormData Get(IHaveAdvancedSuitCaseSearchFields searchModel)
        {
            var jurisdictionLookup = _mediator.GetJurisdictionCache().ToList().ToDictionary(x => x.Id);
            var countyLookup = _mediator.GetCountyCache().ToList().ToDictionary(x => x.Id);
            var courtLookup = _mediator.GetAllStateCourts().ToDictionary(x => x.Id);

            var formData = new CaseSearchFormData
            {
                SuitTypes = searchModel.SuitTypes?.Where(x => x.Selected).Select(x => SuitType.GetFor(x.Key).Description).ToList().CombineAsEnglishSentence(),
                Jurisdictions = searchModel.Jurisdictions?.SelectedValues.Select(x => jurisdictionLookup[x.Id].ContractSortName).ToList().CombineAsEnglishSentence(),
                Counties = searchModel.Counties?.SelectedValues.Select(x => countyLookup[x.Id].Name).ToList().CombineAsEnglishSentence(),
                Courts = searchModel.Courts?.SelectedValues.Select(x => courtLookup[x.Id].CourtNumber).ToList().CombineAsEnglishSentence(),
                CaseStatus = searchModel.CaseStatus?.SelectedValues.Select(x => x.Key).ToList().CombineAsEnglishSentence(),
                JudgmentTypes = searchModel.JudgmentTypes?.Where(x => x.Selected).Select(x => x.Key).ToList().CombineAsEnglishSentence(),
                IsCaseListReport = AdvancedCaseSearchReportType.GetFor(searchModel.ReportType).OrDefault() == AdvancedCaseSearchReportType.CaseList,
                ShouldBeDeleted = searchModel.ShouldBeDeleted,
                ServiceTypes = searchModel.ServiceTypes?.SelectedValues.Select(x => x.Key).ToList().CombineAsEnglishSentence(),
                Outcomes = searchModel.OutcomeTypes?.SelectedValues.Select(x => x.Key).ToList().CombineAsEnglishSentence(),
                SortBy = searchModel.SortBy1?.Key is null ? "" : SuitCaseSearchSortBy.GetFor(searchModel.SortBy1.Key).Description,
                IncludeAccountNumbers = searchModel.IncludeAccountNumbers,
                CitationDateRange = GetDateRange(searchModel.CitationDateRangeFrom, searchModel.CitationDateRangeTo),
                CreateDateRange = GetDateRange(searchModel.CreateDateRangeFrom, searchModel.CreateDateRangeTo),
                FilingDateRange = GetDateRange(searchModel.FilingDateRangeFrom, searchModel.FilingDateRangeTo),
                JudgmentDate = GetDateRange(searchModel.JudgmentDateRangeFrom, searchModel.JudgmentDateRangeTo)
            };
            formData.HasJudgmentDate = !string.IsNullOrEmpty(formData.JudgmentDate);
            return formData;
        }

        private static string GetDateRange(string fromStr, string toStr)
        {
            string result = null;
            var from = fromStr.TryGetDate();
            if (from.HasValue)
            {
                result = from.DisplayAs_9_23_1976();
            }

            var to = toStr.TryGetDate();
            if (to.HasValue)
            {
                if (result is null)
                {
                    result = "";
                }
                else
                {
                    result += " ";
                }
                result += $" to {to.DisplayAs_9_23_1976()}";
            }

            return result;
        }

        protected override CaseSearchFormData Handle(Request request)
        {
            return Get(request.Model);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<CaseSearchFormData>
        {
            public Request(IHaveAdvancedSuitCaseSearchFields model)
            {
                Model = model;
            }

            public IHaveAdvancedSuitCaseSearchFields Model { get; }
        }
    }
}